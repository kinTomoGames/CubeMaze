using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
