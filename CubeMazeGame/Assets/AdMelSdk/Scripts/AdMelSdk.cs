using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace AdMel
{
    /// <summary>
    /// The main entry point for the AdMel SDK. 
    /// This class provides methods to initialize the SDK, load ads, show ads, and check the state of the SDK.
    /// </summary>    
    public class AdMelSdk
    {
        private const string _version = "1.0.0";

        /// <summary>
        /// Gets the version of the SDK.
        /// </summary>        
        public static string Version
        {
            get { return _version; }
        }

        private static string _mediaId;

        /// <summary>
        /// Sets the MediaId to be used by the SDK.
        /// </summary>
        /// <param name="mediaId">The MediaId to be set.</param>
        public static void SetMediaId(string mediaId)
        {
            if (string.IsNullOrEmpty(mediaId))
            {
                AdMelSdkLogger.Warning("MediaId is null or empty. It will not be set.");
                return;
            }

            _mediaId = mediaId;
        }

        /// <summary>
        /// Retrieves the current MediaId used by the SDK.
        /// </summary>
        /// <returns>The MediaId string.</returns>
        public static string GetMediaId()
        {
            if (string.IsNullOrEmpty(_mediaId))
            {
                AdMelSdkLogger.Warning("MediaId is not set. Please set it before using the SDK.");
            }

            return _mediaId;
        }

        private static IAdMelSdkHandler _handler;

        /// <summary>
        /// Initializes the SDK by setting the appropriate platform handler 
        /// and calling its initialization logic.
        /// </summary>
        public static void Initialize(AdMelSdkEnvironment environment)
        {
            
            if (_handler == null)
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                _handler = new AdMelSdkAndroidHandler();
#elif UNITY_IOS && !UNITY_EDITOR
                _handler = new AdMelSdkiOSHandler();
#else
                _handler = new AdMelSdkUnityEditorHandler();
#endif
                _handler.Initialize(environment);
            }
        }

        /// <summary>
        /// Ensures that the SDK is initialized.
        /// </summary>
        /// <returns>
        /// Returns true if the SDK is initialized; otherwise, false.
        /// </returns>        
        private static bool EnsureInitialized()
        {
            if (_handler == null)
            {
                AdMelSdkLogger.Warning("AdMelSdk not initialized. Please call AdMelSdk.Initialize() first.");
                return false;
            }

            return true;
        }
        
        /// <summary>
        /// Enables automatic refresh of advertisements.
        /// When enabled, ads will be automatically refreshed based on the refresh interval.
        /// </summary>
        public static void EnableAutoRefresh()
        {
            if (!EnsureInitialized())
            {
                return;
            }
            
            _handler.EnableAutoRefresh();
        }

        /// <summary>
        /// Disables automatic refresh of advertisements.
        /// When disabled, ads must be loaded manually using LoadAd().
        /// </summary>
        public static void DisableAutoRefresh()
        {
            if (!EnsureInitialized())
            {
                return;
            }

            _handler.DisableAutoRefresh();
        }        

        /// <summary>
        /// Sets the initial interval for the first ad refresh.
        /// </summary>
        /// <param name="interval">The time in seconds to wait before the first refresh</param>
        public static void SetInitialRefreshInterval(float interval)
        {
            AdMelSdkHandlerBase.SetInitialRefreshInterval(interval);
        }

        /// <summary>
        /// Sets the interval between subsequent ad refreshes.
        /// </summary>
        /// <param name="interval">The time in seconds between each refresh</param>
        public static void SetRefreshInterval(float interval)
        {
            AdMelSdkHandlerBase.SetRefreshInterval(interval);
        }        
        
        /// <summary>
        /// Updates the SlotId associated with the ad placement.
        /// </summary>
        /// <param name="slotId">The new SlotId for the ad placement</param>
        public static void UpdateSlotId(string slotId)
        {
            if (!EnsureInitialized())
            {
                return;
            }
            
            _handler.UpdateSlotId(slotId);
        }

        /// <summary>
        /// Updates the position and offset of the currently showing advertisement.
        /// </summary>
        /// <param name="position">The new position for the advertisement</param>
        /// <param name="offset">The new offset for the advertisement. If not specified, the default offset will be used</param>
        public static void UpdateAdPosition(AdPosition position, Vector2 offset = default)
        {
            if (offset == default)
            {
                offset = GetDefaultOffsetForPosition(position);
            }
            
            AdMelSdkHandlerBase.UpdateAdPosition(position, offset);
        }
        
        /// <summary>
        /// Loads an advertisement. 
        /// This method requires the SDK to be initialized.
        /// </summary>
        /// <param name="slotId">The SlotId associated with the ad placement.</param>
        public static void LoadAd(string slotId)
        {
            if (!EnsureInitialized())
            {
                return;
            }

            if (string.IsNullOrEmpty(slotId))
            {
                AdMelSdkLogger.Error("SlotId is null or empty. LoadAd cannot proceed.");
                return;
            }

            if (_handler.IsAdLoaded())
            {
                AdMelSdkLogger.Warning("The ad is already loaded.");
                return;
            }

            if (_handler.IsAutoRefreshEnabled())
            {
                AdMelSdkLogger.Warning("LoadAd cannot be called manually when auto-refresh is enabled.");
                return;
            }

            _handler.LoadAd(slotId);
        }
        
        /// <summary>
        /// Displays an advertisement in the specified position with an optional offset.
        /// </summary>
        /// <param name="slotId">The SlotId associated with the ad placement</param>
        /// <param name="position">The position where the ad should be displayed (TopLeft, TopRight, BottomLeft, BottomRight)</param>
        /// <param name="offset">Optional offset from the specified position. If not provided, default offset will be used</param>
        public static void ShowAd(string slotId, AdPosition position, Vector2 offset = default)
        {
            if (!EnsureInitialized())
            {
                return;
            }
            
            if (offset == default)
            {
                offset = GetDefaultOffsetForPosition(position);
            }
            
            _handler.ShowAd(slotId, position, offset);
        }
        
        /// <summary>
        /// Gets the default offset for the specified ad position.
        /// The offset determines the distance from the screen edges in pixels.
        /// </summary>
        /// <param name="position">The position for which to get the default offset</param>
        /// <returns>A Vector2 representing the X and Y offset values from the specified position</returns>
        private static Vector2 GetDefaultOffsetForPosition(AdPosition position)
        {
            switch (position)
            {
                case AdPosition.TopLeft:
                    return new Vector2(150f, 150f);
                case AdPosition.TopCenter:
                    return new Vector2(0, 150f);
                case AdPosition.TopRight:
                    return new Vector2(-150f, 150f);
                case AdPosition.CenterLeft:
                    return new Vector2(150f, 0f);
                case AdPosition.Center:
                    return new Vector2(0, 0f);
                case AdPosition.CenterRight:
                    return new Vector2(-150f, 0f);
                case AdPosition.BottomLeft:
                    return new Vector2(150f, -150f);
                case AdPosition.BottomCenter:
                    return new Vector2(0, -150f);
                case AdPosition.BottomRight:
                    return new Vector2(-150f, -150f);
                default:
                    return Vector2.zero;
            }
        }

        /// <summary>
        /// Checks if an advertisement is currently being shown.
        /// </summary>
        /// <returns>Returns true if an ad is currently showing, false otherwise</returns>
        public static bool IsAdShowing()
        {
            if (!EnsureInitialized())
            {
                return false;
            }

            return _handler.IsAdShowing();
        }

        /// <summary>
        /// Forcefully stops the currently playing advertisement.
        /// If no advertisement is playing, this method has no effect.
        /// </summary>
        public static void StopAd()
        {
            if (!EnsureInitialized())
            {
                return;
            }

            _handler.StopAd();
        }

        /// <summary>
        /// Checks whether the SDK is initialized.
        /// </summary>
        /// <returns>
        /// Returns true if the SDK is initialized; otherwise, false.
        /// </returns>        
        public static bool IsInitialized()
        {
            if (!EnsureInitialized())
            {
                return false;
            }

            return _handler.IsInitialized();
        }

        /// <summary>
        /// Checks whether an advertisement is loaded.
        /// </summary>
        /// <returns>
        /// Returns true if an advertisement is loaded; otherwise, false.
        /// </returns>
        public static bool IsAdLoaded()
        {
            if (!EnsureInitialized())
            {
                return false;
            }

            return _handler.IsAdLoaded();
        }


        // Flag to manage development mode
        // Used for debugging or testing the SDK during development
        private static bool _isDevelopmentMode = false;

        // Flag to manage local mode
        // Used for testing with local resources or servers
        private static bool _isLocalMode = false;

        /// <summary>
        /// Sets the development mode for the SDK.
        /// This should be set to <c>false</c> in normal user environments.
        /// Enable this mode (<c>true</c>) only during development to activate debug information and sandbox URLs.
        /// </summary>
        public static void SetDevelopmentMode()
        {
            _isDevelopmentMode = true;
            AdMelSdkLogger.Debug($"Development Mode set to: {_isDevelopmentMode}");
        }

        /// <summary>
        /// Sets the local mode for the SDK.
        /// This mode is used for testing with local resources or server endpoints.
        /// </summary>
        public static void SetLocalMode()
        {
            _isLocalMode = true;
            AdMelSdkLogger.Debug($"Local Mode set to: {_isLocalMode}");
        }
        public static bool IsDevelopmentMode() => _isDevelopmentMode;
        public static bool IsLocalMode() => _isLocalMode;
    }
}