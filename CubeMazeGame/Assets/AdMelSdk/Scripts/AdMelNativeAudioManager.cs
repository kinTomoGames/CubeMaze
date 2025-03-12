using System;
using System.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Runtime.InteropServices;

namespace AdMel
{

    public static class AdMelNativeAudioManager
    {
#if UNITY_EDITOR
        private static AudioSource _adAudioSource;
        private static AudioClip _adClip;
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
    private static AndroidJavaObject _pluginInstance;

    public static void Initialize()
    {
        if (_pluginInstance == null)
        {
            using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            {
                AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                _pluginInstance = new AndroidJavaObject("jp.admel.sdk.unity.AdMelUnityPlugin");
                _pluginInstance.Call("initialize", activity);
                
                AdMelSdkLogger.Debug("NativeAudioManager: Plugin initialized");
            }
        }
    }

    public static void PlayAudio(string audioPath)
    {
        if (!EnsureInstance())
        {
            return;
        }
        
        _pluginInstance.Call("playAudio", audioPath);
        
    }

    public static void StopAudio()
    {
        if (!EnsureInstance())
        {
            return;
        }
        
        _pluginInstance.Call("stopAudio");
    }
    
    
    public static bool IsPlaying()
    {
        if (!EnsureInstance())
        {
            return false;
        }

        return _pluginInstance.Call<bool>("isPlaying");
    }

    public static float GetDuration()
    {
        if (!EnsureInstance())
        {
            return 0.0f;
        }

        return _pluginInstance.Call<float>("getDuration");
    }
    
    public static float GetProgress()
    {
        if (!EnsureInstance())
        {
            return 0.0f;
        }

        return _pluginInstance.Call<float>("getProgress");
    }
    
    
    public static async Task LowerVolumeAsync()
    {
        if (!EnsureInstance())
        {
            return;
        }

        try
        {
            _pluginInstance.Call("lowerVolume", 1000L);
            await Task.Run(() =>
            { 
                _pluginInstance.Call("lowerVolume", 1000L);
            });
        }
        catch (Exception e)
        {
            AdMelSdkLogger.Error($"NativeAudioManager: Exception in LowerVolumeAsync: {e.Message}");
        }
    }

    public static async Task RestoreVolumeAsync()
    {
        if (!EnsureInstance())
        {
            return;
        }
        
        await Task.Run(() =>
        {
            _pluginInstance.Call("restoreVolume", 1000L);
        });
    }

    public static int GetCurrentVolume()
    {
        if (!EnsureInstance())
        {
            return -1;
        }
        
        return _pluginInstance.Call<int>("getCurrentVolume");
    }

    public static bool EnsureInstance()
    {
        if (_pluginInstance == null)
        {
            AdMelSdkLogger.Error("NativeAudioManager: Plugin not initialized");
            return false;
        }

        return true;
    }
#elif UNITY_IOS && !UNITY_EDITOR

        [DllImport("__Internal")] private static extern void initializePlugin();
        [DllImport("__Internal")] private static extern void playAudio(string audioPath);
        [DllImport("__Internal")] private static extern void stopAudio();
        [DllImport("__Internal")] private static extern bool isPlaying();
        [DllImport("__Internal")] private static extern float getCurrentPosition();
        [DllImport("__Internal")] private static extern float getDuration();
        [DllImport("__Internal")] private static extern float getProgress();
        [DllImport("__Internal")] private static extern float getCurrentVolume();
        [DllImport("__Internal")] private static extern void setVolume(float volume);
        [DllImport("__Internal")] private static extern void lowerVolume(float duration);
        [DllImport("__Internal")] private static extern void restoreVolume(float duration);
        [DllImport("__Internal")] private static extern float getMaxVolume();

        public static void Initialize()
        {
            initializePlugin();
        }

        public static void PlayAudio(string audioPath)
        {
            playAudio(audioPath);
        }

        public static void StopAudio()
        {
            stopAudio();
        }

        public static bool IsPlaying()
        {
            return isPlaying();
        }

        public static float GetProgress()
        {
            return getProgress();
        }
        
        public static float GetCurrentVolume()
        {
            return getCurrentVolume();
        }
#else
        public static void Initialize()
        {
        }

        public static void SetAdAudioSource(AudioSource audioSource)
        {
            _adAudioSource = audioSource;
        }

        public static void SetAdAudioClip(AudioClip clip)
        {
            _adClip = clip;
        }

        public static void PlayAudio(string audioPath)
        {
            _adAudioSource.clip = _adClip;
            _adAudioSource.Play();
        }

        public static void StopAudio()
        {
            if (_adAudioSource == null)
            {
                return;
            }
            
            _adAudioSource.Stop();
        }


        public static bool IsPlaying()
        {
            return _adAudioSource != null && _adAudioSource.isPlaying;
        }

        public static float GetProgress()
        {
            return _adAudioSource.time / _adAudioSource.clip.length;
        }

        public static void LowerVolume()
        {
        }

        public static void RestoreVolume()
        {
        }

        public static float GetCurrentVolume()
        {
            return 1.0f;
        }
#endif
    }
}