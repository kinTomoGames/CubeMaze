using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace AdMel
{
    public class AdMelSdkHandlerBase : IAdMelSdkHandler
    {
        private AdMelAdView _adView;
        
        private static readonly string ProductionAdUrlTemplate = "https://admelapi.com/v1/vast?ad_slot_id={0}&media_id={1}";
        private static readonly string SandboxAdUrlTemplate = "https://sandbox.admelapi.com/v1/vast?ad_slot_id={0}&media_id={1}";        
        private static readonly string DevelopmentAdUrlTemplate = "https://dev.admelapi.com/v1/vast?ad_slot_id={0}&media_id={1}";
        private static readonly string LocalAdUrlTemplate = "http://localhost:5173/v1/vast?ad_slot_id={0}&media_id={1}";
        
        private static readonly string PrefabPath = "AdMelAdView";

        private static readonly string SandboxMediaId = "media01";
        private static readonly string SandboxSlotId = "adslot01";

        private static AdPosition CurrentAdPosition { get; set; }
        private static Vector2 CurrentAdOffset { get; set; }
        
        private bool _isInitialized = false;
        public bool IsInitialized() => _isInitialized;

        private bool _isLoaded = false;
        public bool IsAdLoaded() => _isLoaded;

        private bool _isShowing = false;
        public bool IsAdShowing() => _isShowing;

        private bool _isAutoRefreshEnabled = false;
        public bool IsAutoRefreshEnabled() => _isAutoRefreshEnabled;

        private bool _wasAutoRefreshEnabled = false;
        
        private bool _isAutoRefreshing;
        private bool _wasAutoRefreshing;
        
        private int _retryLoadCount;
        private int _retryShowCount;
        
        private string _currentSlotId;
        
        private AdMelData _adMelData;

        private CancellationTokenSource _cancellationTokenSource;
        
        private AdMelSdkEnvironment _currentEnvironment;
        
#if ADMEL_DEV || ADMEL_LOCAL     
        private static float InitialRefreshInterval { get; set; } = 5.0f;
        private static float RefreshInterval { get; set; } = 15.0f;
#else
        private static float InitialRefreshInterval {get; set;} = 90.0f;
        private static float RefreshInterval {get; set;} = 90.0f;
#endif
        private float _currentRefreshInterval;

        /// <summary>
        /// Initializes the SDK by setting the appropriate platform handler 
        /// and calling its initialization logic.
        /// </summary>
        /// <param name="environment">The environment to initialize the SDK for</param>
        public void Initialize(AdMelSdkEnvironment environment)
        {
            ApplyEnvironmentSettings(environment);
            
            AdMelSdkLogger.Debug("Initialize Ad Sdk");

            AdMelNativeAudioManager.Initialize();
            
            EnableAutoRefresh();
            
            _isInitialized = true;

            Application.wantsToQuit += OnApplicationQuit;
            
            AdMelSdkCallbacks.InvokeSdkInitialized();
        }

        /// <summary>
        /// Applies environment-specific settings.
        /// </summary>
        /// <param name="environment">The environment to apply settings for</param>
        private void ApplyEnvironmentSettings(AdMelSdkEnvironment environment)
        {

            if (AdMelSdk.IsLocalMode() || AdMelSdk.IsDevelopmentMode())
            {
                ConfigureDevelopmentSettings();
                return;
            }
            
            switch (environment)
            {
                case AdMelSdkEnvironment.Sandbox:
                    ConfigureSandboxSettings();
                    AdMelSdkLogger.Info("Environment: Sandbox - Using test settings.");
                    break;

                case AdMelSdkEnvironment.Production:
                    ConfigureProductionSettings();
                    break;

                default:
                    ConfigureProductionSettings();
                    AdMelSdkLogger.Warning($"Unknown environment: {environment}. Defaulting to Production settings.");
                    break;
            }

            _currentEnvironment = environment;
        }        
        
        /// <summary>
        /// Configures the SDK to use development settings.
        /// </summary>
        private void ConfigureDevelopmentSettings()
        {
            AdMelSdkLogger.CurrentLogLevel = AdMelSdkLogger.LogLevel.Debug;
        }
        
        
        /// <summary>
        /// Configures the SDK to use sandbox settings.
        /// </summary>
        private void ConfigureSandboxSettings()
        {
            AdMelSdkLogger.CurrentLogLevel = AdMelSdkLogger.LogLevel.Info;
        }

        /// <summary>
        /// Configures the SDK to use production settings.
        /// </summary>
        private void ConfigureProductionSettings()
        {
            AdMelSdkLogger.CurrentLogLevel = AdMelSdkLogger.LogLevel.Error;
        }        
        
        /// <summary>
        /// Sets the initial interval for the first ad refresh.
        /// </summary>
        /// <param name="interval">The time in seconds to wait before the first refresh</param>
        public static void SetInitialRefreshInterval(float interval)
        {
            InitialRefreshInterval = interval;
        }

        /// <summary>
        /// Sets the refresh interval.
        /// </summary>
        /// <param name="interval">The time in seconds between each refresh</param>
        public static void SetRefreshInterval(float interval)
        {
            RefreshInterval = interval;
        }

        /// <summary>
        /// Sets the current refresh interval.
        /// </summary>
        /// <param name="interval">The time in seconds between each refresh</param>
        void SetCurrentRefreshInterval(float interval)
        {
            _currentRefreshInterval = interval;
        }

        /// <summary>
        /// Modifies the MediaId based on the current environment.
        /// </summary>
        /// <param name="originalMediaId">The original MediaId.</param>
        /// <returns>The modified MediaId.</returns>
        private string ModifyMediaId(string originalMediaId)
        {
            if (_currentEnvironment == AdMelSdkEnvironment.Sandbox)
            {
                return SandboxMediaId;
            }

            return originalMediaId;
        } 

        /// <summary>
        /// Modifies the SlotId based on the current environment.
        /// </summary>
        /// <param name="originalSlotId">The original SlotId.</param>
        /// <returns>The modified SlotId.</returns>
        private string ModifySlotId(string originalSlotId)
        {
            if (_currentEnvironment == AdMelSdkEnvironment.Sandbox)
            {
                return SandboxSlotId;
            }

            return originalSlotId;
        }
        
        /// <summary>
        /// Gets or creates a cancellation token for the current operation.
        /// </summary>
        /// <returns>The cancellation token.</returns>
        CancellationToken GetOrCreateCancellationToken()
        {
            if (_cancellationTokenSource == null || _cancellationTokenSource.IsCancellationRequested)
            {
                _cancellationTokenSource = new CancellationTokenSource();
            }

            return _cancellationTokenSource.Token;
        }
        
        /// <summary>
        /// Clears the cancellation token source.
        /// </summary>
        private void ClearCancellationTokenSource()
        {
            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource.Cancel();
                _cancellationTokenSource.Dispose();
                _cancellationTokenSource = null;
            }
        }

        /// <summary>
        /// Enables automatic refresh of advertisements.
        /// When enabled, ads will be automatically refreshed based on the refresh interval.
        /// </summary>
        public void EnableAutoRefresh()
        {
            _isAutoRefreshEnabled = true;

            // オートリフレッシュを動かしていた場合は復帰させる
            if (_wasAutoRefreshing)
            {
                StartAutoRefresh(_currentSlotId);
                _wasAutoRefreshing = false;
            }

            GetOrCreateCancellationToken();
        }

        /// <summary>
        /// Disables automatic refresh of advertisements.
        /// When disabled, ads must be loaded manually using LoadAd().
        /// </summary>
        public void DisableAutoRefresh()
        {
            if (_isAutoRefreshing)
            {
                _wasAutoRefreshing = true;
                
                StopAutoRefresh();
            }

            _isAutoRefreshEnabled = false;
            
            ClearCancellationTokenSource();
        }

        /// <summary>
        /// Updates the current SlotId.
        /// </summary>
        /// <param name="slotId">The new SlotId.</param>
        public void UpdateSlotId(string slotId)
        {
            _currentSlotId = slotId;
        }

        /// <summary>
        /// Updates the current ad position and offset.
        /// </summary>
        /// <param name="position">The new ad position.</param>
        /// <param name="offset">The new ad offset.</param>
        static public void UpdateAdPosition(AdPosition position, Vector2 offset)
        {
            CurrentAdPosition = position;
            CurrentAdOffset = offset;
        }

        /// <summary>
        /// Gets the appropriate Ad URL based on the current mode (Production, Development, or Local).
        /// This method dynamically inserts the ad_slot_id and media_id into the URL.
        /// </summary>
        /// <param name="slotId">The SlotId associated with the ad placement.</param>
        /// <param name="mediaId">The MediaId associated with the publisher.</param>
        /// <returns>The Ad URL as a string.</returns>
        private string GetAdUrl(string slotId, string mediaId)
        {
            if (string.IsNullOrEmpty(slotId) || string.IsNullOrEmpty(mediaId))
            {
                AdMelSdkLogger.Error("SlotId or MediaId is null or empty. Cannot construct Ad URL.");
                return null;
            }            
            
            string urlTemplate;

            if (AdMelSdk.IsLocalMode())
            {
                AdMelSdkLogger.Debug("Using Local Ad URL.");
                urlTemplate = LocalAdUrlTemplate;
            }
            else if (AdMelSdk.IsDevelopmentMode())
            {
                AdMelSdkLogger.Debug("Using Development Ad URL.");
                urlTemplate = DevelopmentAdUrlTemplate;
            }
            else
            {
                if (_currentEnvironment == AdMelSdkEnvironment.Sandbox)
                {
                    AdMelSdkLogger.Debug("Using Sandbox Ad URL.");
                    urlTemplate = SandboxAdUrlTemplate;
                }
                else
                {
                    AdMelSdkLogger.Debug("Using Production Ad URL.");
                    urlTemplate = ProductionAdUrlTemplate;
                }
            }

            string adUrl = string.Format(urlTemplate, slotId, mediaId);
            AdMelSdkLogger.Debug($"Generated Ad URL: {adUrl}");

            return adUrl;
        }
        
        /// <summary>
        /// Loads an advertisement. 
        /// This method requires the SDK to be initialized.
        /// </summary>
        /// <param name="slotId">The SlotId associated with the ad placement.</param>
        public void LoadAd(string slotId)
        {
            slotId = ModifySlotId(slotId);
            
            var token = GetOrCreateCancellationToken();
            var _ = LoadAdAsync(slotId, token);
        }
        
        /// <summary>
        /// Asynchronously loads an advertisement.
        /// </summary>
        /// <param name="slotId">The SlotId associated with the ad placement.</param>
        /// <param name="token">The cancellation token.</param>
        /// <returns>The task representing the asynchronous operation.</returns>
        private async Task LoadAdAsync(string slotId, CancellationToken token)
        {
            string mediaId = AdMelSdk.GetMediaId();

            mediaId = ModifyMediaId(mediaId);
            
            if (string.IsNullOrEmpty(mediaId))
            {
                AdMelSdkLogger.Error("MediaId is not set. LoadAd cannot proceed.");
                return;
            }
            
            // 既にロード済みなら無視
            if (_isLoaded)
            {
                AdMelSdkLogger.Warning("Ad is already loaded. Ignoring this call.");
                return;
            }
            
            while (true)
            {
                var adXml = await AdMelXmlLoader.LoadAdXmlAsync(GetAdUrl(slotId, mediaId));

                if (adXml != null)
                {
                    _adMelData = AdMelXmlParser.Parse(adXml);
                    if (_adMelData == null)
                    {
                        AdMelSdkCallbacks.InvokeAudioAdLoadFailed(AdMelSdkError.XmlParsingFailed);
                        return;
                    }

                    AdMelSdkLogger.Debug(_adMelData.ToDebugString());

                    var loader = new AdMelResourceLoader();
                    await loader.LoadResourceAsync(_adMelData);

                    if (loader.IsLoaded)
                    {
                        AdMelSdkLogger.Debug("Resources successfully loaded.");

                        _isLoaded = true;

                        _retryLoadCount = 0;

                        AdMelSdkCallbacks.InvokeAudioAdLoaded();
                        
                        break;
                    }
                    else
                    {
                        AdMelSdkCallbacks.InvokeAudioAdLoadFailed(AdMelSdkError.AdLoadFailed);
                    }
                }
                else
                {
                    AdMelSdkCallbacks.InvokeAudioAdLoadFailed(AdMelSdkError.AdLoadFailed);
                    
                    // オートリフレッシュ中に広告がロードできない場合、毎フレームリクエストが投げられるのを防止する
                    if (_isAutoRefreshEnabled)
                    {
                        _retryLoadCount++;
                        
                        // 最小１秒。最大64秒
                        var retryDelay = (int)Math.Pow(2, Math.Min(6, _retryLoadCount));
                        
                        await Task.Delay(retryDelay * 1000, token);
                    }
                    else
                    {
                        break;
                    }
                }
                AdMelSdkLogger.Debug("Audio Ad simulated as loaded");
            }
        }

        /// <summary>
        /// Displays an advertisement in the specified position with an optional offset.
        /// </summary>
        /// <param name="position">The position where the ad should be displayed (TopLeft, TopRight, BottomLeft, BottomRight)</param>
        /// <param name="offset">Optional offset from the specified position. If not provided, default offset will be used</param>
        public void ShowAd(AdPosition position, Vector2 offset)
        {
            ShowAd(_currentSlotId, position, offset);
        }

        /// <summary>    
        /// Displays an advertisement in the specified position with an optional offset.
        /// </summary>
        /// <param name="slotId">The SlotId associated with the ad placement.</param>
        /// <param name="position">The position where the ad should be displayed (TopLeft, TopRight, BottomLeft, BottomRight)</param>
        /// <param name="offset">Optional offset from the specified position. If not provided, default offset will be used</param>
        public void ShowAd(string slotId, AdPosition position, Vector2 offset)
        {
            slotId = ModifySlotId(slotId);
            
            UpdateAdPosition(position, offset);
            
            if (string.IsNullOrEmpty(slotId))
            {
                AdMelSdkLogger.Warning("No slotId is set. Cannot display ad.");
                return;
            }

            if (_isAutoRefreshEnabled)
            {
                if (!_isAutoRefreshing)
                {
                    // 初回時のオートリフレッシュ
                    StartAutoRefresh(slotId);
                }
                else
                {
                    AdMelSdkLogger.Warning("Auto-refresh is already in progress.");
                }
            }
            else
            {
                var token = GetOrCreateCancellationToken();
                var _ = ShowAdAsync(token);
            }
        }
        
        /// <summary>
        /// Displays an advertisement in the specified position with an optional offset.
        /// </summary>
        /// <param name="position">The position where the ad should be displayed (TopLeft, TopRight, BottomLeft, BottomRight)</param>
        /// <param name="offset">Optional offset from the specified position. If not provided, default offset will be used</param>
        /// <param name="token">A cancellation token that can be used to cancel the operation.</param>
        private async Task ShowAdAsync(CancellationToken token)
        {
            // 表示中の場合は無視
            if (_isShowing)
            {
                AdMelSdkLogger.Warning("Ad is already showing. Ignoring this call.");
                return;
            }
            
            if (_isLoaded == false)
            {
                AdMelSdkLogger.Debug("Ad is not loaded. Attempting to load...");
                return;
            }

            // 初回のみ作成
            if (_adView == null)
            {
                var prefab = Resources.Load<AdMelAdView>(PrefabPath);
                if (prefab == null)
                {
                    AdMelSdkLogger.Warning($"Failed to load AdMelAd prefab from Resources/{PrefabPath}");
                    return;
                }

                _adView = UnityEngine.Object.Instantiate(prefab).GetComponent<AdMelAdView>();
                if (_adView == null)
                {
                    AdMelSdkLogger.Warning("AdMelAdView component not found in AdMelAdView prefab");
                    return;
                }

                _adView.OnSuspend += OnAdViewSuspend;
                _adView.OnResume += OnAdViewResume;
                _adView.OnDestroyed += OnAdViewDestroyed;
            }

            _adView.SetAdMelData(_adMelData);
            
            await RunShowAndUnloadAsync(token);
            
            AdMelSdkLogger.Debug("Editor: Show Ad");
            
        }
        
        /// <summary>
        /// Unloads the current ad and stops any running ad refresh task.
        /// </summary>
        private void UnloadAd()
        {
            if (!_isLoaded)
            {
                return;
            }

            if (_adMelData != null)
            {
#if UNITY_EDITOR
                if (_adMelData.MediaFileClip != null)
                {
                    UnityEngine.Object.Destroy(_adMelData.MediaFileClip);
                    _adMelData.MediaFileClip = null;
                }
#endif
                if (_adMelData.StaticResourceSprite != null)
                {
                    var oldTexture = _adMelData.StaticResourceSprite.texture;
                    UnityEngine.Object.Destroy(_adMelData.StaticResourceSprite);
                    UnityEngine.Object.Destroy(oldTexture);
                    _adMelData.StaticResourceSprite = null;
                }

                _adMelData = null;
            }

            _isLoaded = false;
            AdMelSdkLogger.Debug("Ad resources have been successfully unloaded.");
        }

        /// <summary>
        /// Runs the show and unload process asynchronously.
        /// </summary>
        /// <param name="position">The position where the ad should be displayed (TopLeft, TopRight, BottomLeft, BottomRight)</param>
        /// <param name="offset">Optional offset from the specified position. If not provided, default offset will be used</param>
        /// <param name="token">A cancellation token that can be used to cancel the operation.</param>
        private async Task RunShowAndUnloadAsync(CancellationToken token)
        {
            _isShowing = true;

            var showResult = await _adView.Show(CurrentAdPosition, CurrentAdOffset);

            if (showResult == AdMelAdView.AdShowResult.VolumeMuted)
            {
                // ミュート時ならアンロードさせずに、次のインターバルにまかせる
                _isShowing = false;
                return;
            }

            AdMelSdkLogger.Debug("Ad displayed successfully, now unloading resources.");
           
            // 表示が完了したら広告が再ロードできるようにアンロードする
            UnloadAd();
            
            _isShowing = false;
        }
        
        /// <summary>
        /// Starts an automatic ad refresh task.
        /// </summary>
        /// <param name="slotId">The SlotId associated with the ad placement.</param>
        /// <param name="position">The position where the ad should be displayed (TopLeft, TopRight, BottomLeft, BottomRight)</param>
        /// <param name="offset">Optional offset from the specified position. If not provided, default offset will be used</param>
        /// <param name="token">A cancellation token that can be used to cancel the operation.</param>
        private void StartAutoRefresh(string slotId)
        {
            if (!_isAutoRefreshEnabled)
            {
                return;
            }

            AdMelSdkLogger.Debug($"Starting auto-refresh for slotId: {slotId}");
            
            UpdateSlotId(slotId);

            _isAutoRefreshing = true;
            
            SetCurrentRefreshInterval(InitialRefreshInterval);
            ScheduleNextRefresh();
        }

        /// <summary>
        /// Stops the automatic ad refresh task.
        /// </summary>
        private void StopAutoRefresh()
        {
            _isAutoRefreshing = false;
        }
        
        /// <summary>
        /// Schedules the next ad refresh.
        /// </summary>
        /// <param name="position">The position where the ad should be displayed (TopLeft, TopRight, BottomLeft, BottomRight)</param>
        /// <param name="offset">Optional offset from the specified position. If not provided, default offset will be used</param>
        /// <param name="token">A cancellation token that can be used to cancel the operation.</param>
        private async void ScheduleNextRefresh()
        {
            var token = GetOrCreateCancellationToken();

            try
            {
                await Task.Delay((int)(_currentRefreshInterval * 1000), token);

                await LoadAdAsync(_currentSlotId, token);
                
                await ShowAdAsync(token);
                
                // オートリフレッシュ
                if (_isAutoRefreshEnabled)
                {
                    SetCurrentRefreshInterval(RefreshInterval);
                    ScheduleNextRefresh();
                }
            }
            catch (OperationCanceledException)
            {
                AdMelSdkLogger.Debug("Ad refresh task was canceled.");
            }
            catch (Exception ex)
            {
                AdMelSdkLogger.Error($"Error during ad refresh: {ex.Message}");
            }
        }

        /// <summary>
        /// Stops the current ad display.
        /// </summary>
        public virtual void StopAd()
        {
            if (!_isShowing)
            {
                AdMelSdkLogger.Warning("No ad is currently showing. StopAd has no effect.");
                return;
            }

            if (_adView != null)
            {
                _adView.StopAd();
                UnloadAd();
                
                _isShowing = false;
            }
        }

        /// <summary>
        /// Suspends the ad display.
        /// </summary>
        private void OnAdViewSuspend()
        {
            _wasAutoRefreshEnabled = _isAutoRefreshEnabled;
            
            DisableAutoRefresh();
        }

        /// <summary>
        /// Resumes the ad display.
        /// </summary>
        private void OnAdViewResume()
        {
            if (_wasAutoRefreshEnabled)
            {
                EnableAutoRefresh();

                _wasAutoRefreshEnabled = false;
            }
        }
        
        /// <summary>
        /// Called when the AdMelAdView is destroyed.
        /// </summary>
        private void OnAdViewDestroyed()
        {
            AdMelSdkLogger.Debug("AdMelAdView destroyed. Cleaning up resources in AdMelSdkHandlerBase.");

            _adView.OnSuspend -= OnAdViewSuspend;
            _adView.OnResume -= OnAdViewResume;
            _adView.OnDestroyed -= OnAdViewDestroyed;
            _adView = null;

            CleanUp();
        }

        private bool OnApplicationQuit()
        {
            CleanUp();
            
            return true;
        }
        private void CleanUp()
        {
            DisableAutoRefresh();
        }
    }
}