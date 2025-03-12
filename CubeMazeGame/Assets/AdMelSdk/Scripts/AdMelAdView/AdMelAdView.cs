using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace AdMel
{
    [RequireComponent(typeof(AdMelViewManager))]
    [RequireComponent(typeof(AdMelAudioController))]
    [RequireComponent(typeof(AdMelProgressTracker))]
    [RequireComponent(typeof(AdMelAnimatorController))]
    [RequireComponent(typeof(Canvas))]
    public class AdMelAdView : MonoBehaviour
    {
        [Header("Animation")]
        [SerializeField]
        private RectTransform iconRectTransform;
        [SerializeField]
        private float scaleInDuration = 0.5f; // スケールインの時間
        [SerializeField]
        private float hideDuration = 1.0f; // 左に移動する時間
        [SerializeField]
        private float moveOutDistance = 500f; // 画面外に移動する距離

        private float _postAdCompletionDelay = 2.0f; 
        
        private AdMelViewManager _viewManager;
        private AdMelAudioController _audioController;
        private AdMelProgressTracker _progressTracker;
        private AdMelData _adMelData;

        private Canvas _canvas;
        private static readonly Vector2 PortraitResolution = new Vector2(720, 1280);
        private static readonly Vector2 LandscapeResolution = new Vector2(1280, 720);
        
        private AdMelAnimatorController _animatorController;
        private Vector2 _originalPosition;
        private Vector3 _originalScale;

        private CancellationTokenSource _cancellationTokenSource;
        
        public event Action OnSuspend;
        public event Action OnResume;
        public event Action OnDestroyed;
        
        private Button _adButton;
        
        private bool _isSuspended = false;
        private bool _isResumed = true; 

        
        public enum AdShowResult
        {
            Success,         // 成功
            VolumeMuted,     // 音量がゼロ
            Failed           // その他のエラー
        }
        
        
        private void Awake()
        {
            // view
            _viewManager = GetComponent<AdMelViewManager>();

            _originalPosition = iconRectTransform.anchoredPosition;
            _originalScale = iconRectTransform.localScale;
            iconRectTransform.localScale = Vector3.zero;
            
            _canvas = GetComponent<Canvas>();
            AdjustCanvasScaler();
            
            // button
            _adButton = GetComponentInChildren<Button>();
            _adButton.onClick.AddListener(OnAdClick);

            // animation
            _animatorController = GetComponent<AdMelAnimatorController>();

            // audio
            _audioController = GetComponent<AdMelAudioController>();
            _audioController.OnAudioComplete += OnAudioComplete;
            
            // progress
            _progressTracker = GetComponent<AdMelProgressTracker>();
            _progressTracker.OnProgressReached += HandleProgressReached;
            
            _cancellationTokenSource = new CancellationTokenSource();
            
            DontDestroyOnLoad(gameObject);
        }

        private void AdjustCanvasScaler()
        {
            if (_canvas == null)
            {
                AdMelSdkLogger.Debug("Canvas is not assigned");
                return;
            }

            var scaler = _canvas.GetComponent<CanvasScaler>();

            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;

            if (Screen.width > Screen.height)
            {
                scaler.referenceResolution = LandscapeResolution;
                scaler.matchWidthOrHeight = 1.0f;
                
                AdMelSdkLogger.Debug($"Set LandscapeResolution: {LandscapeResolution.ToString()}");
            }
            else
            {
                scaler.referenceResolution = PortraitResolution;
                scaler.matchWidthOrHeight = 0.0f;
                
                AdMelSdkLogger.Debug($"Set PortraitResolution: {PortraitResolution.ToString()}");
            }
        }
        
        private void OnAdClick()
        {
            if (_adMelData != null && !string.IsNullOrEmpty(_adMelData.CompanionClickThroughUrl))
            {
                AdMelSdkCallbacks.InvokeAudioAdClicked();

                var _ = AdMelSdkNetworkManager.SendRequestAsync(_adMelData.CompanionClickThroughUrl, false);

                StopAd();

                Application.OpenURL(_adMelData.CompanionClickThroughUrl);

                AdMelSdkLogger.Debug($"Navigating to: {_adMelData.CompanionClickThroughUrl}.");
            }
            else
            {
                AdMelSdkLogger.Warning("AdMelData or CompanionClickThroughUrl is invalid.");
            }
        }
        public void SetAdMelData(AdMelData adMelData)
        {
            if (adMelData == null)
            {
                AdMelSdkLogger.Warning("AdMelData is null");
                return;
            }

            _adMelData = adMelData;

            _viewManager.SetAdImage(adMelData.StaticResourceSprite);
#if UNITY_EDITOR
            _audioController.SetAdAudio(adMelData.MediaFileClip);
#endif
            _progressTracker.SetProgressData(adMelData.GetProgressUrls());
        }

        private bool CanShowAd()
        {
            if (_audioController == null)
            {
                return false;
            }

            return _audioController.GetCurrentVolume() > 0.0f;
        }

        public async Task<AdShowResult> Show(AdPosition position, Vector2 offset)
        {
            
            if (CanShowAd() == false)
            {
                AdMelSdkLogger.Warning("Ad not shown: Volume is zero");
                return AdShowResult.VolumeMuted;
            }
            
            var token = _cancellationTokenSource.Token;

            try
            {
                ResetView();

                Vector2 movePosition = ConfigureIconPositionWithSafeArea(position, offset);

                _canvas.enabled = true;

                AdMelSdkCallbacks.InvokeAudioAdStarted();

                await _animatorController.ScaleAsync(iconRectTransform, Vector3.zero, _originalScale, scaleInDuration, token);

                // Todo: Load済みかどうかにチェック条件を変えた方が良さそう
                if (string.IsNullOrEmpty(_adMelData?.MediaFilePath) == false)
                {
                    await _audioController.PlayAdAudioAsync(_adMelData.MediaFilePath, token);
                }

                AdMelSdkCallbacks.InvokeAudioAdCompleted();

                await Task.Delay(TimeSpan.FromSeconds(_postAdCompletionDelay), token);
                
                if (position == AdPosition.Center)
                {
                    await _animatorController.ScaleAsync(iconRectTransform, _originalScale, Vector3.zero, hideDuration, token);
                }   
                else
                {
                    await _animatorController.MoveAsync(iconRectTransform, movePosition, hideDuration, token);    
                }

                StopAd();

            }
            catch (OperationCanceledException)
            {
                //Hide();
                AdMelSdkLogger.Debug("Show: Task was canceled");

                return AdShowResult.Failed;
            }

            return AdShowResult.Success;
        }

        private void ResetView()
        {
            iconRectTransform.localScale = Vector3.zero;
            iconRectTransform.anchoredPosition = _originalPosition;
        }

        private Vector2 ConfigureIconPositionWithSafeArea(AdPosition position, Vector2 offset)
        {
            Rect safeArea = Screen.safeArea;
            Vector2 anchorMin = Vector2.zero;
            Vector2 pivot = Vector2.zero;
            Vector2 anchoredPosition = Vector2.zero;
            float moveOutPositionX = 0f;
            float moveOutPositionY = 0f;

            switch (position)
            {
                case AdPosition.TopLeft:
                    anchorMin = new Vector2(safeArea.xMin / Screen.width, safeArea.yMax / Screen.height);
                    pivot = new Vector2(0, 1);
                    anchoredPosition = new Vector2(Mathf.Abs(offset.x), -Mathf.Abs(offset.y));
                    moveOutPositionX = -moveOutDistance;
                    break;
                case AdPosition.TopCenter:
                    anchorMin = new Vector2(safeArea.center.x / Screen.width, safeArea.yMax / Screen.height);
                    pivot = new Vector2(0.5f, 1);
                    anchoredPosition = new Vector2(0, -Mathf.Abs(offset.y));
                    moveOutPositionY = moveOutDistance;
                    break;
                case AdPosition.TopRight:
                    anchorMin = new Vector2(safeArea.xMax / Screen.width, safeArea.yMax / Screen.height);
                    pivot = new Vector2(1, 1);
                    anchoredPosition = new Vector2(-Mathf.Abs(offset.x), -Mathf.Abs(offset.y));
                    moveOutPositionX = moveOutDistance;
                    break;
                case AdPosition.CenterLeft:
                    anchorMin = new Vector2(safeArea.xMin / Screen.width, safeArea.center.y / Screen.height);
                    pivot = new Vector2(0, 0.5f);
                    anchoredPosition = new Vector2(Mathf.Abs(offset.x), Mathf.Abs(offset.y));
                    moveOutPositionX = -moveOutDistance;
                    break;
                case AdPosition.Center:
                    anchorMin = new Vector2(safeArea.center.x / Screen.width, safeArea.center.y / Screen.height);
                    pivot = new Vector2(0.5f, 0.5f);
                    anchoredPosition = new Vector2(Mathf.Abs(offset.x), Mathf.Abs(offset.y));;
                    break;
                case AdPosition.CenterRight:
                    anchorMin = new Vector2(safeArea.xMax / Screen.width, safeArea.center.y / Screen.height);
                    pivot = new Vector2(1, 0.5f);
                    anchoredPosition = new Vector2(-Mathf.Abs(offset.x), Mathf.Abs(offset.y));
                    moveOutPositionX = moveOutDistance;
                    break;
                case AdPosition.BottomLeft:
                    anchorMin = new Vector2(safeArea.xMin / Screen.width, safeArea.yMin / Screen.height);
                    pivot = new Vector2(0, 0);
                    anchoredPosition = new Vector2(Mathf.Abs(offset.x), Mathf.Abs(offset.y));
                    moveOutPositionX = -moveOutDistance;
                    break;
                case AdPosition.BottomCenter:
                    anchorMin = new Vector2(safeArea.center.x / Screen.width, safeArea.yMin / Screen.height);
                    pivot = new Vector2(0.5f, 0);
                    anchoredPosition = new Vector2(0, Mathf.Abs(offset.y));
                    moveOutPositionY = -moveOutDistance;
                    break;
                case AdPosition.BottomRight:
                    anchorMin = new Vector2(safeArea.xMax / Screen.width, safeArea.yMin / Screen.height);
                    pivot = new Vector2(1, 0);
                    anchoredPosition = new Vector2(-Mathf.Abs(offset.x), Mathf.Abs(offset.y));
                    moveOutPositionX = moveOutDistance;
                    break;
            }

            iconRectTransform.anchorMin = iconRectTransform.anchorMax = anchorMin;
            iconRectTransform.pivot = pivot;
            iconRectTransform.anchoredPosition = anchoredPosition;

            return new Vector2(moveOutPositionX, moveOutPositionY);
        }

        /// <summary>
        /// Stops the currently playing advertisement and hides the view.
        /// This method handles both the visual and audio aspects of stopping the ad.
        /// </summary>
        public void StopAd()
        {
            if (gameObject == null)
            {
                AdMelSdkLogger.Error("gameobject is already destroyed");
                return;
            }

            // Cancel any ongoing tasks
            CancelOngoingTasks();

            // Stop audio playback
            StopAudioPlayback();

            // Hide the view
            HideView();

            AdMelSdkLogger.Debug("Advertisement stopped and view hidden.");
        }

        /// <summary>
        /// Cancels any ongoing tasks and disposes of the cancellation token.
        /// </summary>
        private void CancelOngoingTasks()
        {
            if (_cancellationTokenSource != null && !_cancellationTokenSource.IsCancellationRequested)
            {
                _cancellationTokenSource.Cancel();
                _cancellationTokenSource.Dispose();
                _cancellationTokenSource = new CancellationTokenSource();
                AdMelSdkLogger.Debug("Ongoing tasks cancelled.");
            }
        }

        /// <summary>
        /// Stops the audio playback using the audio controller.
        /// </summary>
        private void StopAudioPlayback()
        {
            if (_audioController != null)
            {
                _audioController.StopAudio();
                AdMelSdkLogger.Debug("Audio playback stopped.");
            }
        }

        /// <summary>
        /// Hides the advertisement view by disabling the canvas.
        /// </summary>
        private void HideView()
        {
            if (_canvas != null)
            {
                _canvas.enabled = false;

                AdMelSdkCallbacks.InvokeAudioAdClosed();

                AdMelSdkLogger.Debug("Advertisement view hidden.");
            }
        }

        private void OnAudioComplete()
        {
            //Hide();
        }

        private void HandleProgressReached(float progress, string url)
        {
            // プログレス送信時は既にCookieが保持されているかつuidとfrequency_capも変わらないので、PlayerPrefsに保存の必要はない
            var _ = AdMelSdkNetworkManager.SendRequestAsync(url, false);
        }

        private void OnApplicationPause(bool pause)
        {
            HandleAppStateChange(pause);
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            HandleAppStateChange(!hasFocus);
        }
        
        private void HandleAppStateChange(bool shouldSuspend)
        {
            if (shouldSuspend)
            {
                // サスペンド状態であれば処理をしない
                if (_isSuspended)
                {
                    return;
                }

                _isSuspended = true;
                _isResumed = false;

                StopAd();
                OnSuspend?.Invoke();
            }
            else
            {
                // 再開状態であれば処理をしない
                if (_isResumed)
                {
                    return;
                }

                _isResumed = true;
                _isSuspended = false;

                OnResume?.Invoke();
            }
        }
        
        private void OnDestroy()
        {
            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource?.Dispose();

            _progressTracker.OnProgressReached -= HandleProgressReached;
            _audioController.OnAudioComplete -= OnAudioComplete;

            OnDestroyed?.Invoke();
        }
    }
}