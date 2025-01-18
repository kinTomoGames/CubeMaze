using System;
using System.Collections;
using System.Collections.Generic;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

namespace API
{
    public class SeasonApi
    {
        private const string SEASON_STAMINA_KEY = "SeasonStamina";

        /// <summary>
        /// シーズンの取得
        /// </summary>
        /// <param name="callback"></param>
        public static void GetSeason(Action<bool, int> callback)
        {
            var request = new GetTitleDataRequest()
            {
                Keys = new List<string>{ "Season" }
            };

            PlayFabClientAPI.GetTitleData(request, result =>
            {
                Debug.Log("Success GetSeason");
                var seasonResultData = int.Parse(result.Data["Season"]);

                Debug.Log("season:" + seasonResultData);

                callback.Invoke(true, seasonResultData);
            },error =>
            {
                Debug.LogError("Failed GetSeason statusCode:" + error.HttpCode + " errorMessage:" + error.GenerateErrorReport());
                callback.Invoke(false, -1);
            });
        }

        /// <summary>
        /// シーズンスタミナを取得する
        /// </summary>
        public static void GetSeasonStamina(Action<bool, int> callback)
        {
            var request = new GetUserDataRequest
            {
                PlayFabId = InternalData.GetPlayFabId(),
                Keys = new List<string> { SEASON_STAMINA_KEY } // シーズンスタミナを指定
            };

            PlayFabClientAPI.GetUserData(request, result =>
            {
                Debug.Log("Success GetSeasonStamina");
                int seasonStamina = 0;
                if (result.Data != null && result.Data.ContainsKey(SEASON_STAMINA_KEY))
                {
                    // シーズンスタミナを取得する
                    seasonStamina = int.Parse(result.Data[SEASON_STAMINA_KEY].Value);
                }

                callback.Invoke(true, seasonStamina);
            }, error =>
            {
                Debug.Log("Failed GetSeasonStamina statusCode:" + error.HttpCode + " errorMessage:" + error.GenerateErrorReport());
                callback.Invoke(false, -1);
            });
        }

        /// <summary>
        /// シーズンスタミナを保存する
        /// </summary>
        public static void SaveSeasonStamina(int stamina, Action<bool> callback)
        {
            var request = new UpdateUserDataRequest()
            {
                Data = new Dictionary<string, string>
            {
                { SEASON_STAMINA_KEY, stamina.ToString() }
                },
                Permission = UserDataPermission.Private
            };

            PlayFabClientAPI.UpdateUserData(request, result =>
            {
                Debug.Log("Success SaveSeasonStamina");
                callback.Invoke(true);
            }, error =>
            {
                // エラー時
                Debug.LogError("Failed SaveSeasonStamina statusCode:" + error.HttpCode + " errorMessage:" + error.GenerateErrorReport());
                callback.Invoke(false);
            });
        }
    }
}
