using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace AdMel
{
    public class AdMelAnimatorController : MonoBehaviour
    {
        public async Task ScaleAsync(RectTransform rectTransform, Vector3 startScale, Vector3 targetScale, float duration, CancellationToken token)
        {
            float elapsed = 0.0f;

            while (elapsed < duration)
            {
                if (token.IsCancellationRequested)
                {
                    throw new OperationCanceledException();
                }

                elapsed += Time.unscaledDeltaTime;
                float progress = Mathf.Clamp01(elapsed / duration);
                rectTransform.localScale = Vector3.Lerp(startScale, targetScale, progress);

                await Task.Yield();
            }

            rectTransform.localScale = targetScale;
        }

        public async Task MoveAsync(RectTransform rectTransform, Vector2 moveDistance, float duration, CancellationToken token)
        {
            Vector2 startPosition = rectTransform.anchoredPosition;
            Vector2 targetPosition = startPosition + moveDistance;
            float elapsed = 0.0f;

            while (elapsed < duration)
            {
                if (token.IsCancellationRequested)
                {
                    throw new OperationCanceledException();
                }

                elapsed += Time.unscaledDeltaTime;
                float progress = Mathf.Clamp01(elapsed / duration);
                rectTransform.anchoredPosition = Vector2.Lerp(startPosition, targetPosition, progress);

                await Task.Yield();
            }

            rectTransform.position = targetPosition;
        }
    }
}