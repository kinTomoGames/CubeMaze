using System.Collections;
using System.Collections.Generic;
using PlayFab.ClientModels;
using PlayFab;
using UnityEngine;
using System;

namespace Api
{
    public class ExpApiClient
    {
        /// <summary>
        /// 経験値を更新する
        /// </summary>
        /// <param name="updateExp">更新後の経験値</param>
        public static void UpdateExpAndLevel(int updateExp, int updateLevel, bool isUpdateLevel, Action<bool> callback)
        {
            var request = new UpdateUserDataRequest();

            request.Permission = UserDataPermission.Public;

            if (isUpdateLevel)
            {
                // レベルアップした場合
                request.Data = new Dictionary<string, string>
                {
                    {
                        "Exp" , updateExp.ToString()
                    },
                    {
                        "Level", updateLevel.ToString()
                    }
                };
            }
            else
            {
                // レベルアップしていない場合
                request.Data = new Dictionary<string, string>
                {
                    {
                        "Exp" , updateExp.ToString()
                    }
                };
            }

            PlayFabClientAPI.UpdateUserData(request, result =>
            {
                callback.Invoke(true);
            }, error =>
            {
                callback.Invoke(false);
            });
        }
    }
}
