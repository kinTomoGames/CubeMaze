using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AdMel
{
    [System.Serializable]
    public enum AdMelSdkEnvironment
    {
        Sandbox,
        Production
    }

    public static class AdjustEnvironmentExtension
    {
        private static readonly Dictionary<AdMelSdkEnvironment, string> EnvironmentStrings = new Dictionary<AdMelSdkEnvironment, string>
        {
            { AdMelSdkEnvironment.Sandbox, "sandbox" },
            { AdMelSdkEnvironment.Production, "production" }
        };

        public static string ToEnvironmentString(this AdMelSdkEnvironment environment)
        {
            if (EnvironmentStrings.TryGetValue(environment, out var value))
            {
                return value;
            }

            AdMelSdkLogger.Warning($"Unexpected AdMelSdkEnvironment value: {environment}");
            return "unknown";
        }
    }
}
