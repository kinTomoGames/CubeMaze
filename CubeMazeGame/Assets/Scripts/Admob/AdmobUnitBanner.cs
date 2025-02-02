using UnityEngine;
using GoogleMobileAds.Api;

public class AdmobUnitBanner : AdmobUnitBase
{
    private BannerView bannerView;
#if UNITY_ANDROID
    private string bannerUnitId = "ca-app-pub-3940256099942544/6300978111";
#elif UNITY_IPHONE
    private string bannerUnitId = "ca-app-pub-3940256099942544/2934735716";
#else
  private string bannerUnitId = "ca-app-pub-3940256099942544/6300978111";
#endif

    private bool isInitialize = false;

    protected override void Initialize()
    {
        isInitialize = true;
    }

    public void ShowBanner(AdPosition position)
    {
        if (!isInitialize)
        {
            // 初期化がされていない場合、何もしない
            return;
        }

        if (bannerView != null)
        {
            Debug.Log("Destroying banner view.");
            DestroyBanner();
        }

        bannerView = new BannerView(
            bannerUnitId,
            AdSize.Banner,
            position);

        bannerView.OnBannerAdLoaded += () =>
        {
            Debug.Log("OnBannerAdLoaded");
            //bannerView.Show();
        };
        bannerView.OnBannerAdLoadFailed += (LoadAdError error) =>
        {
            Debug.Log("OnBannerAdLoadFailed errorCode:" + error.GetCode());
        };

        //リクエストを生成
        var adRequest = new AdRequest();
        bannerView.LoadAd(adRequest);
    }

    public void DestroyBanner()
    {
        if (bannerView != null)
        {
            bannerView.Destroy();
            bannerView = null;
        }
    }

    public void HideBanner()
    {
        if (bannerView != null)
        {
            Debug.Log("Destroying Banner Ad");
            bannerView.Hide();
            bannerView = null;
        }
        else
        {
            Debug.LogWarning("BannerView is null, cannot destroy the ad.");
        }
    }

    public void OpenBanner()
    {
        if (bannerView != null)
        {
            bannerView.Show();
        }
    }
}