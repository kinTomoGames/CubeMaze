using System.Collections;
using UnityEngine;
using GoogleMobileAds.Common;

public abstract class AdmobUnitBase : MonoBehaviour
{
    private void OnAppStateChangedBase(AppState state)
    {
        Debug.Log("App State changed to : " + state);
        OnAppStateChanged(state);
    }

    private IEnumerator Start()
    {
        while (AdmobManager.Instance.IsReady == false)
        {
            yield return 0;
        }
        Initialize();
    }
    protected virtual void Initialize()
    {
        // AdsManager‚Ì‰Šú‰»‚ªI‚í‚Á‚½‚ ‚Æ‚ÉŒÄ‚Î‚ê‚é
    }
    protected virtual void OnAppStateChanged(AppState state)
    {
    }
}