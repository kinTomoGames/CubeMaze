using UnityEngine.Events;

namespace AdMel
{
    public class AdMelSdkCallbacks
    {
        // SDK Initialization Events
        public static UnityAction onSdkInitialized;
        public static UnityAction<int, string> onSdkInitializationFailed;
        
        // Ad Loading Events
        public static UnityAction onAudioAdLoaded;
        public static UnityAction<int, string> onAudioAdLoadFailed;
        
        // Ad Display Events
        public static UnityAction onAudioAdShowStarted;
        public static UnityAction onAudioAdShowCompleted;
        public static UnityAction onAudioAdClicked;
        public static UnityAction onAudioAdClosed;

        // Ad Progress Events
        public static UnityAction<float, string> onAudioProgressReached;
        
        // Methods to invoke the callbacks
        public static void InvokeSdkInitialized()
        {
            onSdkInitialized?.Invoke();
        }

        public static void InvokeSdkInitializationFailed(int errorCode)
        {
            var errorMessage = AdMelSdkError.GetErrorMessage(errorCode);
            AdMelSdkLogger.Error($"Error {{errorCode}}: {errorMessage}");
            
            onSdkInitializationFailed?.Invoke(errorCode, errorMessage);
        }
        
        public static void InvokeAudioAdLoaded()
        {
            onAudioAdLoaded?.Invoke();
        }

        public static void InvokeAudioAdLoadFailed(int errorCode)
        {
            var errorMessage = AdMelSdkError.GetErrorMessage(errorCode);
            AdMelSdkLogger.Error($"Error {errorCode}: {errorMessage}");
            
            onAudioAdLoadFailed?.Invoke(errorCode, errorMessage);
        }

        public static void InvokeAudioAdStarted()
        {
            onAudioAdShowStarted?.Invoke();
        }
        
        public static void InvokeAudioAdCompleted()
        {
            onAudioAdShowCompleted?.Invoke();
        }

        public static void InvokeAudioAdClicked()
        {
            onAudioAdClicked?.Invoke();
        }

        public static void InvokeAudioAdClosed()
        {
            onAudioAdClosed?.Invoke();
        }
    }
}
