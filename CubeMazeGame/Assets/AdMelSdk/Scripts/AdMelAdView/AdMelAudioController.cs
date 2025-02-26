using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

namespace AdMel
{
    public class AdMelAudioController : MonoBehaviour
    {
        public UnityAction OnAudioComplete;
        private float _originalVolume;
        
        private void Awake()
        {
#if UNITY_EDITOR
            var adAudioSource = GetComponentInChildren<AudioSource>();
            adAudioSource.loop = false;
            AdMelNativeAudioManager.SetAdAudioSource(adAudioSource);
#endif
            _originalVolume = AudioListener.volume;
        }

#if UNITY_EDITOR
        public void SetAdAudio(AudioClip clip)
        {
            AdMelNativeAudioManager.SetAdAudioClip(clip);            
        }
#endif

        public float GetCurrentVolume()
        {
            return AdMelNativeAudioManager.GetCurrentVolume();
        }

        public void StopAudio()
        {
            AdMelNativeAudioManager.StopAudio();
            AudioListener.volume = _originalVolume;
        }
        
        public async Task PlayAdAudioAsync(string audioPath, CancellationToken token)
        {
            _originalVolume = AudioListener.volume;
            float fadeDuration = 1.0f;
            await FadeAudioListenerVolumeAsync(_originalVolume, 0.1f, fadeDuration, token);
            
            AdMelNativeAudioManager.PlayAudio(audioPath);

            while (AdMelNativeAudioManager.IsPlaying())
            {
                if (token.IsCancellationRequested)
                {
                    throw new OperationCanceledException();
                }

                await Task.Yield();
            }

            await FadeAudioListenerVolumeAsync(AudioListener.volume, _originalVolume, fadeDuration, token);

            OnAudioComplete?.Invoke();
        }
        
        async Task FadeAudioListenerVolumeAsync(float startVolume, float targetVolume, float duration,
            CancellationToken token)
        {
            float elapsed = 0.0f;

            while (elapsed < duration)
            {
                if (token.IsCancellationRequested)
                {
                    throw new OperationCanceledException();
                }

                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                AudioListener.volume = Mathf.Lerp(startVolume, targetVolume, t);

                await Task.Yield();
            }

            AudioListener.volume = targetVolume;
        }
    }
}