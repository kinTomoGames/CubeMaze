using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

namespace AdMel
{
    public class AdMelProgressTracker : MonoBehaviour
    {
        [SerializeField] private Image progressImage;

        private Dictionary<float, string> progressUrls = new Dictionary<float, string>();
        private readonly HashSet<float> triggeredProgresses = new HashSet<float>();

        public UnityAction<float, string> OnProgressReached;

        private void Update()
        {
            if (!IsPlaying())
            {
                return;
            }

            var progress = GetProgress();

            progressImage.fillAmount = progress;

            foreach (var target in progressUrls.Keys)
            {
                if (progress >= target && !triggeredProgresses.Contains(target))
                {
                    // 進行度に到達した場合にリクエストを送信
                    triggeredProgresses.Add(target);

                    OnProgressReached?.Invoke(target, progressUrls[target]);
                }
            }

        }

        private bool IsPlaying()
        {
            return AdMelNativeAudioManager.IsPlaying();
        }

        private float GetProgress()
        {
            return AdMelNativeAudioManager.GetProgress();
        }

        public void SetProgressData(Dictionary<float, string> urls)
        {
            progressUrls = urls;
            triggeredProgresses.Clear();
            progressImage.fillAmount = 0.0f;
        }
    }
}