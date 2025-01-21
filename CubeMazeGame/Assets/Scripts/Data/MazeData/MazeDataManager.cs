using System.Collections.Generic;
using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;
using Data;
using System;
using API;
using System.Globalization;

public class MazeDataManager
{
    private const string SEASON_FORMAT = "yyyy/MM/dd";

    private static Action<bool, List<MazeData>, int> callback;

    // PlayFabから迷路データを取得
    public static void LoadData(Action<bool, List<MazeData>, int> action)
    {
        callback = action;

        PlayFabClientAPI.GetTitleData(new GetTitleDataRequest(), OnSuccess, OnError);
    }

    private static void OnSuccess(GetTitleDataResult result)
    {
        var mazeResultData = result.Data["MazeData"];
        var seasonResultData = result.Data["Season"];

        // エスケープ文字を正常なJSONに変換
        string decodedMazeJsonString = mazeResultData.Replace("\\\"", "\"");

        // JSON配列をラップしてパース
        var mazeDataList = JsonUtility.FromJson<MazeDataForJsonList>(decodedMazeJsonString);

        // エスケープ文字を正常なJSONに変換
        string decodedSeasonJsonString = seasonResultData.Replace("\\\"", "\"");

        // JSON配列をラップしてパース
        var seasonDataList = JsonUtility.FromJson<SeasonDataList>(decodedSeasonJsonString);

        int redBrickClearLevel = InternalData.GetMazeClearLevel(MazeTerrain.RedBrick);
        int whiteBrickClearLevel = InternalData.GetMazeClearLevel(MazeTerrain.WhiteBrick);

        List<MazeData> returnData = new List<MazeData>();
        // 迷路データを追加
        foreach (var mazeData in mazeDataList.MazeData)
        {
            switch (mazeData.terrain)
            {
                case "Red_Brick":
                    bool isOpenRedBrick = mazeData.level_number <= (redBrickClearLevel + 1);
                    returnData.Add(new MazeData(mazeData.id, mazeData.level_number, mazeData.scene_name, MazeTerrain.RedBrick, mazeData.exp, mazeData.full_screen_max_count, isOpenRedBrick, mazeData.open_condition));
                    break;
                case "White_Brick":
                    bool isOpenWhiteBrick = mazeData.level_number <= (whiteBrickClearLevel + 1);
                    returnData.Add(new MazeData(mazeData.id, mazeData.level_number, mazeData.scene_name, MazeTerrain.WhiteBrick, mazeData.exp, mazeData.full_screen_max_count, isOpenWhiteBrick, mazeData.open_condition));
                    break;
                case "Season":
                    switch (mazeData.level_number)
                    {
                        case 1:
                            // シーズン1の場合
                            bool isOpenSeason = whiteBrickClearLevel >= 8 && whiteBrickClearLevel >= 8;

                            returnData.Add(new MazeData(mazeData.id, mazeData.level_number, mazeData.scene_name, MazeTerrain.Season, mazeData.exp, mazeData.full_screen_max_count, isOpenSeason, mazeData.open_condition));
                            break;
                        default:
                            break;
                    }
                   break;
                default:
                    break;
            }
        }

        // サーバー時間を取得する
        ServerTimeApi.GetServerNowTime((isSuccess, nowTime) =>
        {
            if (!isSuccess)
            {
                // エラー時
                callback.Invoke(false, null, -1);
                return;
            }
            // 成功時
            foreach (var seasonData in seasonDataList.SeasonData)
            {
                var seasonStartDateString = seasonData.start_date.Split(" ")[0];
                var seasonEndDateString = seasonData.end_date.Split(" ")[0];

                DateTime seasonStartDate = DateTime.ParseExact(seasonStartDateString, SEASON_FORMAT, CultureInfo.InvariantCulture);
                DateTime seasonEndDate = DateTime.ParseExact(seasonEndDateString, SEASON_FORMAT, CultureInfo.InvariantCulture);

                if (seasonStartDate <= nowTime && nowTime <= seasonEndDate)
                {
                    // シーズン中の場合
                    callback.Invoke(true, returnData, seasonData.season);
                    return;
                }
            }

            callback.Invoke(false, null, -1);
        });
    }

    private static void OnError(PlayFabError error)
    {
        Debug.LogError("Failed to retrieve title data: " + error.GenerateErrorReport());
        callback.Invoke(false, null, -1);
    }
}
