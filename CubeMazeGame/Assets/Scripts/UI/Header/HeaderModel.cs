using PlayFab.ClientModels;
using PlayFab;
using UnityEngine;
using System;
using API;
using Data;

namespace Header
{
    public class HeaderModel : MonoBehaviour
    {
        // ƒV[ƒYƒ“‚ğæ“¾‚·‚é
        public void GetSeason(Action<bool, SeasonData> callback)
        {
            SeasonApi.GetSeason((isSuccess, seasonDataList, seasonData) =>
            {
                callback.Invoke(isSuccess, seasonData);
            });
        }

        public string GetPlayerName()
        {
            return InternalData.GetPlayerName();
        }

        public int GetPlayerLevel()
        {
            return InternalData.GetPlayerLevel();
        }
    }
}
