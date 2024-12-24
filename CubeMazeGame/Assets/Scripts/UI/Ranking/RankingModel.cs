using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Api;
using Data;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

namespace Ranking
{
    public class RankingModel : MonoBehaviour
    {
        /// <summary>
        /// ランキングを取得する
        /// </summary>
        /// <param name="callback"></param>
        public void GetRanking(Action<bool, List<PlayerLeaderboardEntry>> callback)
        {
            RankingApiClient.GetRanking(GetMazeTerrain(), GetMazeLevel(), 0, 10, (isSuccess, data) =>
            {
                callback.Invoke(isSuccess, data);
            });
        }

        public Task<(int level, string useCharacterName)> GetUserLevelUseCharacterAsync(string playFabId)
        {
            var taskCompletionSource = new TaskCompletionSource<(int, string)>();

            GetUserLevelUseCharacter(playFabId, (level, useCharacterName) =>
            {
                taskCompletionSource.SetResult((level, useCharacterName));
            });

            return taskCompletionSource.Task;
        }

        public void GetUserLevelUseCharacter(string playFabId, Action<int, string> callback)
        {
            // プレイヤーデータからキャラクター情報を取得
            PlayFabClientAPI.GetUserData(new GetUserDataRequest
            {
                PlayFabId = playFabId,
                Keys = new List<string> { "Level", "UseCharacter" } // 必要なキーを指定
            },
            userDataResult =>
            {
                string characterName = "";
                int level = 0;
                if (userDataResult.Data != null && userDataResult.Data.ContainsKey("UseCharacter"))
                {
                    characterName = userDataResult.Data["UseCharacter"].Value;
                }
                if (userDataResult.Data != null && userDataResult.Data.ContainsKey("Level"))
                {
                    level = int.Parse(userDataResult.Data["Level"].Value);
                }

                callback.Invoke(level, characterName);
            },
            error => {
                Debug.LogError($"Failed to get user data for {playFabId}: {error.ErrorMessage}");
                callback.Invoke(1, "");
            });
        }

        private MazeTerrain GetMazeTerrain()
        {
            return RankingDataTransfer.mazeTerrain;
        }

        private int GetMazeLevel()
        {
            return RankingDataTransfer.mazeLevel;
        }
    }
}
