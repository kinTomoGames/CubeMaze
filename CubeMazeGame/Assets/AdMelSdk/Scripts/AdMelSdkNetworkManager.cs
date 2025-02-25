using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using UnityEngine; // use UNITY_2023_1_OR_NEWER

using JetBrains.Annotations;

namespace AdMel
{
    public static class AdMelSdkNetworkManager
    {
        private const string PLAYERPREFS_COOKIE_KEY = "AdmelSavedCookies";
        private static string _cookieStore = null;

        private static readonly CookieContainer _cookieContainer = new CookieContainer();
        private static readonly HttpClient _httpClient = new HttpClient(new HttpClientHandler()
        {
            CookieContainer = _cookieContainer,
        });
        
        static AdMelSdkNetworkManager()
        {
            LoadCookiesFromStorage();
            
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(GetUserAgent());
        }

        public static string GetUserAgent()
        {
            return $"UnityPlayer/{Application.unityVersion} (AdMelSDK {AdMelSdk.Version}; {SystemInfo.operatingSystem})";
        }        
        
        [ItemCanBeNull]
        public static async Task<string> SendRequestAsync(string url, bool shouldSaveCookies = true)
        {
            try
            {
                ApplyCookies(url, _cookieContainer);

                var request = new HttpRequestMessage(HttpMethod.Get, url);
                var response = await _httpClient.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    string responseBody = await response.Content.ReadAsStringAsync();

                    AdMelSdkLogger.Debug($"Request to {url} succeeded.");

                    if (shouldSaveCookies)
                    {
                        SaveCookies(url, _cookieContainer);
                    }

                    return responseBody;
                }
                else
                {
                    AdMelSdkLogger.Error($"Request to {url} failed: {response.StatusCode}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                AdMelSdkLogger.Error($"Request to {url} encountered an error: {ex.Message}");
                return null;
            }
        }
        
        private static void SaveCookies(string url, CookieContainer cookieContainer)
        {
            Uri uri = new Uri(url);
            var cookies = cookieContainer.GetCookies(uri);

            _cookieStore = string.Join(";",
                cookies.Cast<Cookie>().Select(c => $"{c.Name}={c.Value}"));

            SaveCookiesToStorage();
        }

        private static void ApplyCookies(string url, CookieContainer cookieContainer)
        {
            if (string.IsNullOrEmpty(_cookieStore))
            {
                return;
            }
            
            Uri uri = new Uri(url);

            foreach (var cookieString in _cookieStore.Split(';'))
            {
                var cookieParts = cookieString.Split('=');
                if (cookieParts.Length == 2)
                {
                    string name = cookieParts[0].Trim();
                    string value = cookieParts[1].Trim();
                    cookieContainer.Add(uri, new Cookie(name, value));
                }
            }

            AdMelSdkLogger.Debug($"<color=yellow>Restored Cookies: {_cookieStore}</color>");
        }

        private static void SaveCookiesToStorage()
        {
            PlayerPrefs.SetString(PLAYERPREFS_COOKIE_KEY, _cookieStore);
            PlayerPrefs.Save();
            
            AdMelSdkLogger.Debug($"<color=yellow>Saved Cookies: {_cookieStore}</color>");
        }

        private static void LoadCookiesFromStorage()
        {
            if (PlayerPrefs.HasKey(PLAYERPREFS_COOKIE_KEY))
            {
                _cookieStore = PlayerPrefs.GetString(PLAYERPREFS_COOKIE_KEY);
                AdMelSdkLogger.Debug($"Loaded cookies from storage: {_cookieStore}");
            }
        }
        
        public static void DeleteCookies()
        {
            if (PlayerPrefs.HasKey(PLAYERPREFS_COOKIE_KEY))
            {
                PlayerPrefs.DeleteKey(PLAYERPREFS_COOKIE_KEY);
            }
        }
    }
}
