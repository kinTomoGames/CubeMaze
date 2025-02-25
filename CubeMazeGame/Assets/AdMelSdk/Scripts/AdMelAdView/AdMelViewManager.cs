using UnityEngine;
using UnityEngine.UI;

namespace AdMel
{
    public class AdMelViewManager : MonoBehaviour
    {
        [SerializeField] private Image adImage;

        public void SetAdImage(Sprite sprite)
        {
            if (adImage == null)
            {
                AdMelSdkLogger.Error("AdViewManager: AdImage is not assigned.");
                return;
            }

            adImage.sprite = sprite;
            adImage.preserveAspect = true;
        }
    }
}