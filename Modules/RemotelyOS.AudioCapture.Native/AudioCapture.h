#pragma once

#ifdef AUDIOCAPTURE_EXPORTS
#define AUDIOCAPTURE_API __declspec(dllexport)
#else
#define AUDIOCAPTURE_API __declspec(dllimport)
#endif

#ifdef __cplusplus
extern "C" {
#endif

// Audio format parameters structure
typedef struct {
    int sampleRate;      // Sample rate in Hz (e.g., 16000, 44100, 48000)
    int channels;        // Number of channels (1 = mono, 2 = stereo)
    int bitsPerSample;   // Bits per sample (16, 32)
} AudioFormatParams;

// Audio data callback function type
// Parameters:
//   data: PCM audio data buffer
//   dataSize: size of data in bytes
//   sampleRate: actual sample rate of the audio data
//   channels: actual number of channels
//   bitsPerSample: actual bits per sample
//   userContext: user-provided context pointer
typedef void(__stdcall* AudioDataCallback)(
    const unsigned char* data, 
    int dataSize,
    int sampleRate,
    int channels,
    int bitsPerSample,
    void* userContext);

// Create audio capturer
// Parameters:
//   format: desired audio format (NULL = use system default)
//   callback: callback function to receive audio data
//   userContext: user context pointer
// Returns: handle on success, NULL on failure
AUDIOCAPTURE_API void* __stdcall CreateAudioCapturer(
    const AudioFormatParams* format,
    AudioDataCallback callback, 
    void* userContext);

// Start capturing
// Returns: 1 on success, 0 on failure
AUDIOCAPTURE_API int __stdcall Start(void* handle);

// Stop capturing
// Returns: 1 on success, 0 on failure
AUDIOCAPTURE_API int __stdcall Stop(void* handle);

// Destroy and release all resources
AUDIOCAPTURE_API void __stdcall Destroy(void* handle);

// Get last error message
AUDIOCAPTURE_API const char* __stdcall GetLastErrorA();

#ifdef __cplusplus
}
#endif
