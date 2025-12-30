using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace RemotelyOS.Client.RemoteAudio
{
    /// <summary>
    /// 音频波形可视化控件，显示音频信号的时域波形
    /// </summary>
    public class SpectrumAnalyzer : Control
    {
        private const int MaxSamples = 2048; // 最大显示样本数
        private List<float> waveformData = new List<float>();
        private readonly object lockObject = new object();
        private float maxAmplitude = 1.0f;

        // 可配置属性
        public Color WaveColor { get; set; } = Color.FromArgb(0, 120, 215);
        public Color BackgroundColor { get; set; } = Color.FromArgb(32, 32, 32);
        public Color GridColor { get; set; } = Color.FromArgb(64, 64, 64);
        public Color CenterLineColor { get; set; } = Color.FromArgb(100, 100, 100);
        public bool ShowGrid { get; set; } = true; // 是否显示网格
        public int LineWidth { get; set; } = 2; // 波形线宽度

        public SpectrumAnalyzer()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | 
                     ControlStyles.UserPaint | 
                     ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = BackgroundColor;
        }

        /// <summary>
        /// 添加音频样本数据用于波形显示
        /// </summary>
        /// <param name="audioData">16位PCM音频数据</param>
        public void AddSamples(byte[] audioData)
        {
            if (audioData == null || audioData.Length == 0)
                return;

            lock (lockObject)
            {
                // 将字节数组转换为16位样本并归一化
                for (int i = 0; i < audioData.Length / 2; i++)
                {
                    short sample = BitConverter.ToInt16(audioData, i * 2);
                    float normalizedSample = sample / 32768f; // 归一化到 -1.0 到 1.0
                    waveformData.Add(normalizedSample);
                    
                    // 更新最大幅度用于自动缩放
                    float absSample = Math.Abs(normalizedSample);
                    if (absSample > maxAmplitude)
                        maxAmplitude = absSample;
                }

                // 限制缓冲区大小，保持最新的样本
                while (waveformData.Count > MaxSamples)
                {
                    waveformData.RemoveAt(0);
                }
                
                // 幅度衰减以适应动态范围
                maxAmplitude *= 0.995f;
                if (maxAmplitude < 0.1f) maxAmplitude = 0.1f;
            }

            // 触发重绘
            if (InvokeRequired)
                BeginInvoke(new Action(() => Invalidate()));
            else
                Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(BackgroundColor);

            if (Width <= 0 || Height <= 0)
                return;

            lock (lockObject)
            {
                // 绘制网格
                if (ShowGrid)
                {
                    using (Pen gridPen = new Pen(GridColor, 1))
                    {
                        // 水平网格线（上、中、下三条）
                        g.DrawLine(gridPen, 0, 0, Width, 0); // 顶部
                        g.DrawLine(gridPen, 0, Height / 2, Width, Height / 2); // 中线
                        g.DrawLine(gridPen, 0, Height - 1, Width, Height - 1); // 底部
                    }
                }

                // 绘制中心线
                using (Pen centerPen = new Pen(CenterLineColor, 1))
                {
                    g.DrawLine(centerPen, 0, Height / 2, Width, Height / 2);
                }

                // 绘制波形
                if (waveformData.Count > 1)
                {
                    using (Pen wavePen = new Pen(WaveColor, LineWidth))
                    {
                        List<PointF> points = new List<PointF>();
                        
                        int sampleCount = waveformData.Count;
                        float scale = maxAmplitude > 0 ? 1.0f / maxAmplitude : 1.0f;
                        
                        // 将样本映射到控件宽度
                        for (int i = 0; i < sampleCount; i++)
                        {
                            float x = (float)i / sampleCount * Width;
                            // 将样本值映射到控件高度（中心为0）
                            float y = Height / 2 - (waveformData[i] * scale * (Height / 2 - 5));
                            points.Add(new PointF(x, y));
                        }

                        // 绘制波形线
                        if (points.Count > 1)
                        {
                            g.DrawLines(wavePen, points.ToArray());
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 清除波形数据
        /// </summary>
        public void Clear()
        {
            lock (lockObject)
            {
                waveformData.Clear();
                maxAmplitude = 1.0f;
            }
            Invalidate();
        }
    }
}
