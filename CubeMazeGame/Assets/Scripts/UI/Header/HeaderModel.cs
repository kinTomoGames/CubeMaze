using PlayFab.ClientModels;
using PlayFab;
using UnityEngine;
using System;

namespace Header
{
    public class HeaderModel : MonoBehaviour
    {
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
