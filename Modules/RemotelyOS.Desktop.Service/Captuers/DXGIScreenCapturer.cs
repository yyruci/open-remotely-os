using SharpDX.Direct3D11;
using SharpDX.DXGI;
using SharpDX;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using RemotelyOS.Desktop.Core.Screen;

namespace RemotelyOS.Desktop.Service.Captuers
{
    public class DXGIScreenCapturer : ICapturer
    {
        private SharpDX.Direct3D11.Device _device;
        private SharpDX.Direct3D11.Texture2D _screenTexture;
        private SharpDX.DXGI.OutputDuplication _duplicatedOutput;
        private int _width;
        private int _height;
        private bool _initOK = false;
        private Factory1 _factory;
        private Adapter1 _adapter;
        private Output _output;
        private Output1 _output1;

        public ScreenUnitl.Screen CurrentScreen { get; set; }

        public DXGIScreenCapturer(int width, int height)
        {
            _width = width;
            _height = height;
        }

        public void Start()
        {
            try
            {
                _factory = new Factory1();
                
                // 根据CurrentScreen找到对应的适配器和输出
                if (!FindMatchingOutput(out _adapter, out _output, out _output1))
                {
                    throw new Exception("无法找到匹配的DXGI输出设备");
                }
                
                // 创建设备
                _device = new SharpDX.Direct3D11.Device(_adapter);
                
                // 获取实际输出分辨率
                // 注意：DesktopBounds是逻辑坐标（可能受DPI影响），但DXGI DuplicateOutput需要物理分辨率
                var outputDesc = _output.Description;
                
                // 使用DesktopBounds计算分辨率
                // 注意：DesktopBounds在Windows中通常是逻辑坐标，但在某些情况下可能与物理分辨率相同
                // DXGI DuplicateOutput返回的纹理尺寸应该与DesktopBounds匹配
                var actualWidth = outputDesc.DesktopBounds.Right - outputDesc.DesktopBounds.Left;
                var actualHeight = outputDesc.DesktopBounds.Bottom - outputDesc.DesktopBounds.Top;
                
                // 验证分辨率有效性
                if (actualWidth <= 0 || actualHeight <= 0)
                {
                    throw new Exception($"无效的输出分辨率: {actualWidth}x{actualHeight}");
                }
                
                // 检查分辨率是否过大（防止内存溢出）
                const int maxWidth = 16384;
                const int maxHeight = 16384;
                if (actualWidth > maxWidth || actualHeight > maxHeight)
                {
                    throw new Exception($"分辨率过大，不支持: {actualWidth}x{actualHeight} (最大支持: {maxWidth}x{maxHeight})");
                }

                // 根据DPI调整捕获区域（用于后续裁剪）
                AdjustCaptureAreaForDPI();

                // 创建纹理 - 必须使用实际输出分辨率
                var textureDesc = new Texture2DDescription
                {
                    CpuAccessFlags = CpuAccessFlags.Read,
                    BindFlags = BindFlags.None,
                    Format = SharpDX.DXGI.Format.B8G8R8A8_UNorm,
                    Width = actualWidth,  // 使用实际输出分辨率
                    Height = actualHeight, // 使用实际输出分辨率
                    OptionFlags = ResourceOptionFlags.None,
                    MipLevels = 1,
                    ArraySize = 1,
                    SampleDescription = { Count = 1, Quality = 0 },
                    Usage = ResourceUsage.Staging
                };
                _screenTexture = new Texture2D(_device, textureDesc);

                // 复制输出
                // 注意：DuplicateOutput可能在某些分辨率下失败
                // 例如：某些显卡驱动不支持某些分辨率，或者分辨率超出限制
                try
                {
                    _duplicatedOutput = _output1.DuplicateOutput(_device);
                }
                catch (SharpDXException ex)
                {
                    // 检查是否是分辨率不支持的错误
                    if (ex.ResultCode == SharpDX.DXGI.ResultCode.NotCurrentlyAvailable ||
                        ex.ResultCode == SharpDX.DXGI.ResultCode.Unsupported)
                    {
                        throw new Exception($"当前分辨率 {actualWidth}x{actualHeight} 不支持屏幕捕获。可能原因：1) 显卡驱动不支持该分辨率；2) 分辨率超出硬件限制；3) 其他应用程序正在使用该输出。建议使用GDI捕获方式。", ex);
                    }
                    throw;
                }
                
                _initOK = true;
            }
            catch (Exception ex)
            {
                _initOK = false;
                throw new Exception($"DXGI屏幕捕获器初始化失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 根据CurrentScreen找到匹配的DXGI输出
        /// </summary>
        private bool FindMatchingOutput(out Adapter1 adapter, out Output output, out Output1 output1)
        {
            adapter = null;
            output = null;
            output1 = null;

            if (CurrentScreen == null)
            {
                // 如果没有指定屏幕，使用第一个适配器的第一个输出
                adapter = _factory.GetAdapter1(0);
                if (adapter.GetOutputCount() > 0)
                {
                    output = adapter.GetOutput(0);
                    output1 = output.QueryInterface<Output1>();
                    return true;
                }
                return false;
            }

            // 遍历所有适配器查找匹配的输出
            for (int adapterIndex = 0; adapterIndex < _factory.GetAdapterCount1(); adapterIndex++)
            {
                try
                {
                    var currentAdapter = _factory.GetAdapter1(adapterIndex);
                    var outputCount = currentAdapter.GetOutputCount();

                    for (int outputIndex = 0; outputIndex < outputCount; outputIndex++)
                    {
                        try
                        {
                            var currentOutput = currentAdapter.GetOutput(outputIndex);
                            var outputDesc = currentOutput.Description;
                            
                            // 检查输出是否匹配CurrentScreen
                            // 通过比较桌面坐标和尺寸来匹配
                            var outputX = outputDesc.DesktopBounds.Left;
                            var outputY = outputDesc.DesktopBounds.Top;
                            var outputWidth = outputDesc.DesktopBounds.Right - outputDesc.DesktopBounds.Left;
                            var outputHeight = outputDesc.DesktopBounds.Bottom - outputDesc.DesktopBounds.Top;

                            // 精确匹配坐标和尺寸
                            // 注意：DesktopBounds是逻辑坐标，应该与CurrentScreen的X/Y/Width/Height完全匹配
                            if (outputX == CurrentScreen.X &&
                                outputY == CurrentScreen.Y &&
                                outputWidth == CurrentScreen.Width &&
                                outputHeight == CurrentScreen.Height)
                            {
                                adapter = currentAdapter;
                                output = currentOutput;
                                output1 = output.QueryInterface<Output1>();
                                return true;
                            }
                            
                            // 如果完全匹配失败，尝试容差匹配（用于处理DPI缩放导致的微小差异）
                            // 容差基于屏幕尺寸的百分比，而不是固定像素
                            var toleranceX = Math.Max(1, (int)(CurrentScreen.Width * 0.01)); // 1%容差
                            var toleranceY = Math.Max(1, (int)(CurrentScreen.Height * 0.01)); // 1%容差
                            
                            if (Math.Abs(outputX - CurrentScreen.X) <= toleranceX &&
                                Math.Abs(outputY - CurrentScreen.Y) <= toleranceY &&
                                Math.Abs(outputWidth - CurrentScreen.Width) <= toleranceX &&
                                Math.Abs(outputHeight - CurrentScreen.Height) <= toleranceY)
                            {
                                adapter = currentAdapter;
                                output = currentOutput;
                                output1 = output.QueryInterface<Output1>();
                                return true;
                            }

                            // 如果坐标不匹配，尝试通过设备名称匹配
                            if (!string.IsNullOrEmpty(CurrentScreen.DeviceName) &&
                                !string.IsNullOrEmpty(outputDesc.DeviceName) &&
                                CurrentScreen.DeviceName.Equals(outputDesc.DeviceName, StringComparison.OrdinalIgnoreCase))
                            {
                                adapter = currentAdapter;
                                output = currentOutput;
                                output1 = output.QueryInterface<Output1>();
                                return true;
                            }

                            currentOutput.Dispose();
                        }
                        catch
                        {
                            // 忽略单个输出的错误，继续查找
                        }
                    }

                    currentAdapter.Dispose();
                }
                catch
                {
                    // 忽略单个适配器的错误，继续查找
                }
            }

            // 如果找不到匹配的输出，不应该回退到第一个输出
            // 因为那会导致捕获错误的屏幕
            // 返回false，让调用者知道无法找到匹配的输出
            return false;
        }

        private void AdjustCaptureAreaForDPI()
        {
            if (CurrentScreen == null) return;

            // 根据DPI缩放调整捕获区域
            var scaledWidth = (int)(CurrentScreen.Width * CurrentScreen.XDpi);
            var scaledHeight = (int)(CurrentScreen.Height * CurrentScreen.YDpi);

            // 更新捕获尺寸
            _width = scaledWidth;
            _height = scaledHeight;
        }

        public Bitmap GetBitmap()
        {
            if (!_initOK)
                return null;

            SharpDX.DXGI.Resource screenResource = null;
            OutputDuplicateFrameInformation duplicateFrameInformation;

            // 获取下一帧
            var result = _duplicatedOutput.TryAcquireNextFrame(5, out duplicateFrameInformation, out screenResource);
            if (!result.Success)
            {
                // 如果获取帧失败，可能是分辨率变化或输出断开
                // 返回null，让调用者决定是否重新初始化
                return null;
            }

            try
            {
                // 复制资源到CPU可访问的内存
                using (var screenTexture2D = screenResource.QueryInterface<Texture2D>())
                {
                    // 检查源纹理和目标纹理尺寸是否匹配
                    var sourceDesc = screenTexture2D.Description;
                    var destDesc = _screenTexture.Description;
                    
                    if (sourceDesc.Width != destDesc.Width || sourceDesc.Height != destDesc.Height)
                    {
                        // 分辨率不匹配，需要重新初始化
                        return null;
                    }

                    _device.ImmediateContext.CopyResource(screenTexture2D, _screenTexture);
                }

                // 获取实际纹理尺寸（可能不同于DPI缩放后的尺寸）
                var textureDesc = _screenTexture.Description;
                var actualWidth = textureDesc.Width;
                var actualHeight = textureDesc.Height;

                // 映射纹理
                var mapSource = _device.ImmediateContext.MapSubresource(_screenTexture, 0, MapMode.Read, SharpDX.Direct3D11.MapFlags.None);

                // 创建Bitmap - 使用实际纹理尺寸
                var bitmap = new Bitmap(actualWidth, actualHeight, PixelFormat.Format32bppArgb);
                var boundsRect = new Rectangle(0, 0, actualWidth, actualHeight);

                // 复制像素
                var mapDest = bitmap.LockBits(boundsRect, ImageLockMode.WriteOnly, bitmap.PixelFormat);
                var sourcePtr = mapSource.DataPointer;
                var destPtr = mapDest.Scan0;
                
                // 计算每行的字节数
                var bytesPerPixel = 4; // B8G8R8A8_UNorm = 4 bytes per pixel
                var sourceRowBytes = mapSource.RowPitch;
                var destRowBytes = mapDest.Stride;
                var rowBytes = Math.Min(sourceRowBytes, destRowBytes);

                for (int y = 0; y < actualHeight; y++)
                {
                    // 复制一行像素数据
                    Utilities.CopyMemory(destPtr, sourcePtr, Math.Min(rowBytes, actualWidth * bytesPerPixel));
                    sourcePtr = IntPtr.Add(sourcePtr, sourceRowBytes);
                    destPtr = IntPtr.Add(destPtr, destRowBytes);
                }

                // 释放锁
                bitmap.UnlockBits(mapDest);
                _device.ImmediateContext.UnmapSubresource(_screenTexture, 0);

                // 如果指定了屏幕，根据其坐标和尺寸进行裁剪
                if (CurrentScreen != null)
                {
                    bitmap = CropBitmapToScreenArea(bitmap);
                }

                return bitmap;
            }
            catch (Exception ex)
            {
                // 捕获异常，返回null表示捕获失败
                return null;
            }
            finally
            {
                // 确保释放帧和资源
                try
                {
                    if (screenResource != null)
                    {
                        screenResource.Dispose();
                    }
                    _duplicatedOutput.ReleaseFrame();
                }
                catch
                {
                    // 忽略释放时的错误
                }
            }
        }

        private Bitmap CropBitmapToScreenArea(Bitmap fullBitmap)
        {
            if (CurrentScreen == null) return fullBitmap;

            // 获取输出描述以获取实际桌面坐标
            var outputDescV = _output?.Description;
            if (outputDescV is not { } outputDesc)
                return fullBitmap;

            // 计算裁剪区域 - 使用逻辑坐标（不应用DPI缩放）
            // 因为DXGI输出已经是物理分辨率
            var outputX = outputDesc.DesktopBounds.Left;
            var outputY = outputDesc.DesktopBounds.Top;
            var outputWidth = outputDesc.DesktopBounds.Right - outputDesc.DesktopBounds.Left;
            var outputHeight = outputDesc.DesktopBounds.Bottom - outputDesc.DesktopBounds.Top;

            // 如果输出尺寸与屏幕尺寸匹配，且坐标匹配，则不需要裁剪
            if (outputX == CurrentScreen.X && 
                outputY == CurrentScreen.Y &&
                outputWidth == CurrentScreen.Width &&
                outputHeight == CurrentScreen.Height)
            {
                // 如果尺寸完全匹配，但需要DPI缩放，则进行缩放
                if (CurrentScreen.XDpi != 1.0 || CurrentScreen.YDpi != 1.0)
                {
                    var scaledWidth = (int)(CurrentScreen.Width * CurrentScreen.XDpi);
                    var scaledHeight = (int)(CurrentScreen.Height * CurrentScreen.YDpi);
                    
                    if (scaledWidth != fullBitmap.Width || scaledHeight != fullBitmap.Height)
                    {
                        var scaledBitmap = new Bitmap(scaledWidth, scaledHeight, PixelFormat.Format32bppArgb);
                        using (var graphics = Graphics.FromImage(scaledBitmap))
                        {
                            graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                            graphics.DrawImage(fullBitmap, 0, 0, scaledWidth, scaledHeight);
                        }
                        fullBitmap.Dispose();
                        return scaledBitmap;
                    }
                }
                
                return fullBitmap;
            }

            // 需要裁剪的情况：计算相对于输出的偏移
            // 注意：如果CurrentScreen是输出的一部分，需要计算相对坐标
            // 如果CurrentScreen完全在输出范围内，直接裁剪
            // 如果CurrentScreen超出输出范围，只裁剪输出范围内的部分
            
            var cropX = CurrentScreen.X - outputX;
            var cropY = CurrentScreen.Y - outputY;
            var cropWidth = CurrentScreen.Width;
            var cropHeight = CurrentScreen.Height;

            // 确保裁剪区域在bitmap范围内
            // 如果裁剪起始位置为负，说明屏幕在输出左侧/上方，需要调整
            if (cropX < 0)
            {
                // 屏幕在输出左侧，调整裁剪区域
                cropWidth += cropX; // cropX是负数，所以是减少宽度
                cropX = 0;
            }
            if (cropY < 0)
            {
                // 屏幕在输出上方，调整裁剪区域
                cropHeight += cropY; // cropY是负数，所以是减少高度
                cropY = 0;
            }
            
            // 检查裁剪区域是否超出bitmap右边界和下边界
            if (cropX + cropWidth > fullBitmap.Width)
            {
                cropWidth = fullBitmap.Width - cropX;
            }
            if (cropY + cropHeight > fullBitmap.Height)
            {
                cropHeight = fullBitmap.Height - cropY;
            }

            // 验证裁剪区域有效性
            if (cropWidth <= 0 || cropHeight <= 0 || cropX < 0 || cropY < 0)
            {
                // 裁剪区域无效，返回原始bitmap
                return fullBitmap;
            }
            
            // 确保裁剪区域在bitmap范围内
            if (cropX >= fullBitmap.Width || cropY >= fullBitmap.Height)
            {
                return fullBitmap;
            }

            // 创建裁剪后的bitmap
            var croppedBitmap = new Bitmap(cropWidth, cropHeight, PixelFormat.Format32bppArgb);
            using (var graphics = Graphics.FromImage(croppedBitmap))
            {
                graphics.DrawImage(fullBitmap, 
                    new Rectangle(0, 0, cropWidth, cropHeight),
                    new Rectangle(cropX, cropY, cropWidth, cropHeight),
                    GraphicsUnit.Pixel);
            }

            fullBitmap.Dispose();
            return croppedBitmap;
        }

        public void Dispose()
        {
            _device?.Dispose();
            _screenTexture?.Dispose();
            _duplicatedOutput?.Dispose();
            _output1?.Dispose();
            _output?.Dispose();
            _adapter?.Dispose();
            _factory?.Dispose();
        }

        public void Stop()
        {
            try
            {
                Dispose();
            }
            catch (Exception)
            {
                //TODO 
            }
        }
    }
}

/*
使用说明：

1. 多屏幕支持功能：
   - 通过设置CurrentScreen属性来指定要捕获的屏幕
   - CurrentScreen包含X、Y坐标、宽度、高度和DPI信息
   - 系统会自动根据DPI缩放调整捕获区域

2. 使用方法：
   ```csharp
   // 获取所有屏幕信息
   var allScreens = ScreenUnitl.GetAllScreenInfo();
   
   // 选择要捕获的屏幕（例如第二个屏幕）
   var targetScreen = allScreens.FirstOrDefault(s => !s.IsPrimary);
   
   // 创建捕获器
   var capturer = new DXGIScreenCapturer(
       (int)(targetScreen.Width * targetScreen.XDpi), 
       (int)(targetScreen.Height * targetScreen.YDpi)
   );
   
   // 设置目标屏幕
   capturer.CurrentScreen = targetScreen;
   
   // 开始捕获
   capturer.Start();
   
   // 获取屏幕截图
   var bitmap = capturer.GetBitmap();
   
   // 停止捕获
   capturer.Stop();
   ```

3. 简化说明：
   - 使用第一个适配器和第一个输出
   - 对所有指定屏幕进行裁剪（包括主屏幕）
   - 保留DPI缩放支持
   - 移除了复杂的适配器查找逻辑
*/
