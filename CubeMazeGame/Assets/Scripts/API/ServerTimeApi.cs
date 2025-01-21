using PlayFab.ClientModels;
using PlayFab;
using System;
using UnityEngine;

namespace API
{
    public class ServerTimeApi
    {
        /// <summary>
        /// サーバーの現在時間を取得する
        /// </summary>
        /// <param name="callback"></param>
        public static void GetServerNowTime(Action<bool, DateTime> callback)
        {
            PlayFabClientAPI.GetTime(new GetTimeRequest(), result =>
            {
                Debug.Log("Success GetServerNowTime");
                // UTCでサーバー時間を取得する
                var nowUtcTime = result.Time;
                // JSTに変換する
                var nowJstTime = nowUtcTime.AddHours(9);

                InternalData.SaveNewTime(nowJstTime);

                callback.Invoke(true, nowJstTime);
            },
            error =>
            {
                // エラー時
                Debug.LogError("Failed GetServerNowTime statusCode:" + error.HttpCode + " errorMessage:" + error.GenerateErrorReport());
                callback.Invoke(false, new DateTime());
            });
        }
    }
}
