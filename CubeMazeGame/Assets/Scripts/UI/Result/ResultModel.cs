using System.Collections;
using System.Collections.Generic;
using Data;
using UnityEngine;

namespace Result
{
    public class ResultModel : MonoBehaviour
    {
        public GameObject InstantiateUseCharacter()
        {
            // PlayerプレハブをGameObject型で取得
            GameObject obj = (GameObject)Resources.Load("Player/OutGame/Player_" + InternalData.GetUseCharacter());
            // Playerプレハブを元に、インスタンスを生成、
            var character = Instantiate(obj, new Vector3(2f, 0.7f, 0f), Quaternion.identity);

            // characterの角度を右に-120度に設定 (Y軸を基準に回転)
            character.transform.rotation = Quaternion.Euler(0f, -120f, 0f);

            return character;
        }

        public string GetUseCharacter()
        {
            return InGameDataTransfer.useCharacter;
        }

        public MazeTerrain GetMazeTerrain()
        {
            return InGameDataTransfer.mazeTerrain;
        }

        public int GetMazeLevel()
        {
            return InGameDataTransfer.mazeLevel;
        }

        public int GetTimerMinutes()
        {
            return InGameDataTransfer.timerMinutes;
        }

        public int GetTimerSeconds()
        {
            return InGameDataTransfer.timerSeconds;
        }

        public int GetTimerMilliseconds()
        {
            return InGameDataTransfer.timerMilliseconds;
        }

        /// <summary>
        /// タイマーテキストをフォーマットして返却
        /// </summary>
        /// <returns></returns>
        public string GetTimerText()
        {
            return string.Format("{0}:{1:D2}.{2:D2}", GetTimerMinutes(), GetTimerSeconds(), GetTimerMilliseconds());
        }
    }
}
