using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AdMel
{
    public static class AdMelSdkError
    {
        // Error codes
        public const int SdkNotInitialized = 1001;
        
        public const int AdLoadFailed = 2001;
        public const int XmlParsingFailed = 2002;
        
        public const int AdPlayFailed = 3001;
        
        // Error messages
        private static readonly Dictionary<int, string> ErrorMessages = new Dictionary<int, string>
        {
            { SdkNotInitialized, "The SDK has not been initialized. Call AdMelSdk.Initialize() first." },
            { XmlParsingFailed, "Failed to parse Ad XML. The AdMelXmlParser returned null." },
            { AdLoadFailed, "Failed to load the advertisement. Please check the network connection." },
            { AdPlayFailed, "Failed to play the advertisement. The ad might not be loaded yet." }
        };

        public static string GetErrorMessage(int errorCode)
        {
            if (ErrorMessages.TryGetValue(errorCode, out string message))
            {
                return message;
            }
            return "Unknown error occurred.";
        }
    }
}
