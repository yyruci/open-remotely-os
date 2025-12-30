#define AUDIOCAPTURE_EXPORTS
#include "AudioCapture.h"
#include <windows.h>
#include <mmdeviceapi.h>
#include <audioclient.h>
#include <avrt.h>
#include <functiondiscoverykeys_devpkey.h>
#include <string>
#include <thread>
#include <atomic>
#include <mutex>
#include <memory>
#include <chrono>
#include <cstring>

#pragma comment(lib, "ole32.lib")
#pragma comment(lib, "avrt.lib")

// Thread-safe error message storage
static std::string g_lastError;
static std::mutex g_errorMutex;

static void SetLastErrorMessage(const std::string& error) {
    std::lock_guard<std::mutex> lock(g_errorMutex);
    g_lastError = error;
}

#define REFTIMES_PER_SEC  10000000
#define REFTIMES_PER_MILLISEC  10000

// RAII wrapper for COM interface pointers
template<typename T>
class ComPtr {
public:
    ComPtr() : ptr_(nullptr) {}
    ~ComPtr() { Release(); }
    
    ComPtr(const ComPtr&) = delete;
    ComPtr& operator=(const ComPtr&) = delete;
    
    void Release() {
        if (ptr_) {
            ptr_->Release();
            ptr_ = nullptr;
        }
    }
    
    T** GetAddressOf() {
        Release();
        return &ptr_;
    }
    
    T* Get() const { return ptr_; }
    T* operator->() const { return ptr_; }
    explicit operator bool() const { return ptr_ != nullptr; }
    
private:
    T* ptr_;
};

// Audio capturer implementation
class AudioCapturer {
public:
    AudioCapturer(const AudioFormatParams* format, AudioDataCallback callback, void* userContext)
        : callback_(callback)
        , userContext_(userContext)
        , isCapturing_(false)
        , initialized_(false)
        , requestedFormat_() {
        
        if (format) {
            requestedFormat_.sampleRate = format->sampleRate;
            requestedFormat_.channels = format->channels;
            requestedFormat_.bitsPerSample = format->bitsPerSample;
        } else {
            // Default format
            requestedFormat_.sampleRate = 48000;
            requestedFormat_.channels = 2;
            requestedFormat_.bitsPerSample = 16;
        }
        
        HRESULT hr = CoInitializeEx(nullptr, COINIT_MULTITHREADED);
        if (FAILED(hr) && hr != RPC_E_CHANGED_MODE) {
            SetLastErrorMessage("Failed to initialize COM");
            return;
        }
        comInitialized_ = true;
    }

    ~AudioCapturer() {
        Stop();
        Cleanup();
        if (comInitialized_) {
            CoUninitialize();
        }
    }

    bool Start() {
        if (isCapturing_) {
            return true;
        }

        if (!Initialize()) {
            Cleanup();
            return false;
        }

        isCapturing_ = true;
        captureThread_ = std::thread(&AudioCapturer::CaptureLoop, this);
        return true;
    }

    bool Stop() {
        if (!isCapturing_) {
            return true;
        }

        isCapturing_ = false;
        
        if (captureThread_.joinable()) {
            captureThread_.join();
        }

        if (audioClient_) {
            audioClient_->Stop();
        }

        return true;
    }

private:
    bool Initialize() {
        if (initialized_) {
            return true;
        }

        HRESULT hr;

        // Create device enumerator
        ComPtr<IMMDeviceEnumerator> deviceEnumerator;
        hr = CoCreateInstance(
            __uuidof(MMDeviceEnumerator),
            nullptr,
            CLSCTX_ALL,
            __uuidof(IMMDeviceEnumerator),
            (void**)deviceEnumerator.GetAddressOf());
        
        if (FAILED(hr)) {
            SetLastErrorMessage("Failed to create device enumerator");
            return false;
        }

        // Get default audio endpoint (speakers/headphones for loopback)
        hr = deviceEnumerator->GetDefaultAudioEndpoint(eRender, eConsole, device_.GetAddressOf());
        if (FAILED(hr)) {
            SetLastErrorMessage("Failed to get default audio endpoint");
            return false;
        }

        // Activate audio client
        hr = device_->Activate(
            __uuidof(IAudioClient),
            CLSCTX_ALL,
            nullptr,
            (void**)audioClient_.GetAddressOf());
        
        if (FAILED(hr)) {
            SetLastErrorMessage("Failed to activate audio client");
            return false;
        }

        // Get the mix format (the format used by the audio engine)
        // This is the same approach as NAudio's WasapiLoopbackCapture
        WAVEFORMATEX* pWaveFormat = nullptr;
        hr = audioClient_->GetMixFormat(&pWaveFormat);
        if (FAILED(hr)) {
            SetLastErrorMessage("Failed to get mix format");
            return false;
        }

        // Save format info for later use
        memcpy(&savedFormat_, pWaveFormat, sizeof(WAVEFORMATEX));
        actualFormat_.sampleRate = pWaveFormat->nSamplesPerSec;
        actualFormat_.channels = pWaveFormat->nChannels;
        actualFormat_.bitsPerSample = pWaveFormat->wBitsPerSample;
        
        // Log format info for debugging
        char formatInfo[256];
        sprintf_s(formatInfo, "[AudioCapture] Format: %dHz, %dch, %dbit, BlockAlign=%d",
            pWaveFormat->nSamplesPerSec,
            pWaveFormat->nChannels,
            pWaveFormat->wBitsPerSample,
            pWaveFormat->nBlockAlign);
        OutputDebugStringA(formatInfo);

        // Initialize the audio client for loopback capture
        // NAudio uses: AUDCLNT_SHAREMODE_SHARED + AUDCLNT_STREAMFLAGS_LOOPBACK + EVENTCALLBACK
        REFERENCE_TIME hnsRequestedDuration = REFTIMES_PER_SEC; // 1 second buffer
        
        hr = audioClient_->Initialize(
            AUDCLNT_SHAREMODE_SHARED,
            AUDCLNT_STREAMFLAGS_LOOPBACK | AUDCLNT_STREAMFLAGS_EVENTCALLBACK,
            hnsRequestedDuration,
            0,  // periodicity (0 for shared mode)
            pWaveFormat,
            nullptr);

        CoTaskMemFree(pWaveFormat);
        pWaveFormat = nullptr;

        if (FAILED(hr)) {
            char buf[256];
            sprintf_s(buf, "Failed to initialize audio client (HRESULT: 0x%08X)", hr);
            SetLastErrorMessage(buf);
            return false;
        }

        // Create event for callback
        captureEvent_ = CreateEventW(nullptr, FALSE, FALSE, nullptr);
        if (!captureEvent_) {
            SetLastErrorMessage("Failed to create event");
            return false;
        }

        hr = audioClient_->SetEventHandle(captureEvent_);
        if (FAILED(hr)) {
            SetLastErrorMessage("Failed to set event handle");
            return false;
        }

        // Get capture client
        hr = audioClient_->GetService(
            __uuidof(IAudioCaptureClient),
            (void**)captureClient_.GetAddressOf());
        
        if (FAILED(hr)) {
            SetLastErrorMessage("Failed to get capture client");
            return false;
        }

        // Start audio client
        hr = audioClient_->Start();
        if (FAILED(hr)) {
            SetLastErrorMessage("Failed to start audio client");
            return false;
        }

        initialized_ = true;
        return true;
    }

    void Cleanup() {
        captureClient_.Release();
        
        if (audioClient_) {
            audioClient_->Stop();
            audioClient_.Release();
        }
        
        device_.Release();
        
        if (captureEvent_) {
            CloseHandle(captureEvent_);
            captureEvent_ = nullptr;
        }
        
        initialized_ = false;
    }

    void CaptureLoop() {
        HRESULT hr;
        DWORD taskIndex = 0;
        HANDLE hTask = AvSetMmThreadCharacteristics(TEXT("Pro Audio"), &taskIndex);
        
        OutputDebugStringA("[AudioCapture] Capture loop started");
        
        while (isCapturing_) {
            // Wait for audio data (timeout after 1 second)
            DWORD waitResult = WaitForSingleObject(captureEvent_, 1000);
            
            if (waitResult != WAIT_OBJECT_0) {
                if (waitResult == WAIT_TIMEOUT) {
                    continue;
                }
                break;
            }

            if (!isCapturing_) {
                break;
            }

            // Process all available packets
            UINT32 packetLength = 0;
            hr = captureClient_->GetNextPacketSize(&packetLength);
            if (FAILED(hr)) {
                SetLastErrorMessage("GetNextPacketSize failed");
                break;
            }

            while (packetLength > 0 && isCapturing_) {
                BYTE* pData = nullptr;
                UINT32 numFramesAvailable = 0;
                DWORD flags = 0;
                UINT64 devicePosition = 0;
                UINT64 qpcPosition = 0;

                // Get the available data in the shared buffer
                hr = captureClient_->GetBuffer(
                    &pData,
                    &numFramesAvailable,
                    &flags,
                    &devicePosition,
                    &qpcPosition);
                
                if (FAILED(hr)) {
                    SetLastErrorMessage("GetBuffer failed");
                    break;
                }

                if (numFramesAvailable > 0) {
                    // Calculate actual data size
                    UINT32 framesToRead = numFramesAvailable;
                    UINT32 bytesToRead = framesToRead * savedFormat_.nBlockAlign;
                    
                    // Log first few packets for debugging
                    static int packetCount = 0;
                    packetCount++;
                    if (packetCount <= 3) {
                        char debugMsg[256];
                        sprintf_s(debugMsg, "[AudioCapture] Packet #%d: %d frames, %d bytes, flags=0x%X",
                            packetCount, framesToRead, bytesToRead, flags);
                        OutputDebugStringA(debugMsg);
                    }
                    
                    // Handle silent flag - skip silent packets like NAudio does for loopback
                    if (flags & AUDCLNT_BUFFERFLAGS_SILENT) {
                        pData = nullptr;
                        if (packetCount <= 3) {
                            OutputDebugStringA("[AudioCapture] Packet is silent, skipping");
                        }
                    }
                    
                    // Send raw audio data to callback - let C# handle format conversion
                    // This matches NAudio's approach where raw data is passed to DataAvailable event
                    if (callback_ && pData != nullptr) {
                        if (packetCount <= 3) {
                            OutputDebugStringA("[AudioCapture] Calling C# callback");
                        }
                        callback_(pData, bytesToRead, 
                            actualFormat_.sampleRate,
                            actualFormat_.channels,
                            actualFormat_.bitsPerSample,
                            userContext_);
                    }
                    else if (packetCount <= 3) {
                        char debugMsg[256];
                        sprintf_s(debugMsg, "[AudioCapture] NOT calling callback: callback_=%p, pData=%p",
                            callback_, pData);
                        OutputDebugStringA(debugMsg);
                    }
                }

                // Release the buffer
                hr = captureClient_->ReleaseBuffer(numFramesAvailable);
                if (FAILED(hr)) {
                    SetLastErrorMessage("ReleaseBuffer failed");
                    break;
                }

                // Get next packet size
                hr = captureClient_->GetNextPacketSize(&packetLength);
                if (FAILED(hr)) {
                    SetLastErrorMessage("GetNextPacketSize failed in loop");
                    break;
                }
            }
        }
        
        if (hTask) {
            AvRevertMmThreadCharacteristics(hTask);
        }
    }

    AudioDataCallback callback_;
    void* userContext_;
    std::atomic<bool> isCapturing_;
    bool initialized_;
    bool comInitialized_ = false;
    std::thread captureThread_;
    HANDLE captureEvent_ = nullptr;
    AudioFormatParams requestedFormat_;
    AudioFormatParams actualFormat_;
    WAVEFORMATEX savedFormat_;

    ComPtr<IMMDevice> device_;
    ComPtr<IAudioClient> audioClient_;
    ComPtr<IAudioCaptureClient> captureClient_;
};

// ===== Exported C API =====

AUDIOCAPTURE_API void* __stdcall CreateAudioCapturer(
    const AudioFormatParams* format,
    AudioDataCallback callback, 
    void* userContext) {
    try {
        if (!callback) {
            SetLastErrorMessage("Callback function cannot be null");
            return nullptr;
        }
        
        auto capturer = new AudioCapturer(format, callback, userContext);
        return capturer;
    }
    catch (const std::exception& e) {
        SetLastErrorMessage(std::string("Exception: ") + e.what());
        return nullptr;
    }
    catch (...) {
        SetLastErrorMessage("Unknown exception occurred");
        return nullptr;
    }
}

AUDIOCAPTURE_API int __stdcall Start(void* handle) {
    if (!handle) {
        SetLastErrorMessage("Invalid handle");
        return 0;
    }

    try {
        AudioCapturer* cap = static_cast<AudioCapturer*>(handle);
        return cap->Start() ? 1 : 0;
    }
    catch (const std::exception& e) {
        SetLastErrorMessage(std::string("Exception in Start: ") + e.what());
        return 0;
    }
    catch (...) {
        SetLastErrorMessage("Unknown exception in Start");
        return 0;
    }
}

AUDIOCAPTURE_API int __stdcall Stop(void* handle) {
    if (!handle) {
        SetLastErrorMessage("Invalid handle");
        return 0;
    }

    try {
        AudioCapturer* cap = static_cast<AudioCapturer*>(handle);
        return cap->Stop() ? 1 : 0;
    }
    catch (const std::exception& e) {
        SetLastErrorMessage(std::string("Exception in Stop: ") + e.what());
        return 0;
    }
    catch (...) {
        SetLastErrorMessage("Unknown exception in Stop");
        return 0;
    }
}

AUDIOCAPTURE_API void __stdcall Destroy(void* handle) {
    if (handle) {
        try {
            AudioCapturer* cap = static_cast<AudioCapturer*>(handle);
            delete cap;
        }
        catch (...) {
            // Suppress all exceptions in destructor
        }
    }
}

AUDIOCAPTURE_API const char* __stdcall GetLastErrorA() {
    std::lock_guard<std::mutex> lock(g_errorMutex);
    return g_lastError.c_str();
}
