using System;
using System.Collections.Generic;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

namespace Menu
{
    public class PlayBgmSettingApi
    {
        private const string PLAY_BGM_SETtING_KEY = "IsBgmPlay";

        /// <summary>
        /// BGMçƒê∂ÇÃê›íËï€ë∂
        /// </summary>
        /// <param name="isPlayBgm"></param>
        public static void SavePlayBgmSetting(bool isPlayBgm, Action<bool> callback)
        {
            var request = new UpdateUserDataRequest()
            {
                Data = new Dictionary<string, string>
            {
                { PLAY_BGM_SETtING_KEY, isPlayBgm.ToString() }
                },
                Permission = UserDataPermission.Private
            };

            PlayFabClientAPI.UpdateUserData(request, result =>
            {
                // ê¨å˜éû
                Debug.Log("Success SavePlayBgmSetting");
                callback.Invoke(true);
            }, error =>
            {
                // ÉGÉâÅ[éû
                Debug.LogError("Failed SavePlayBgmSetting statusCode:" + error.HttpCode + " errorMessage:" + error.GenerateErrorReport());
                callback.Invoke(false);
            });
        }
    }
}
