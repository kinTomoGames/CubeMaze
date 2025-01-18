using System.Collections.Generic;
using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;
using Data;
using System;
using Api;

public class MazeDataManager
{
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
        var seasonResultData = int.Parse(result.Data["Season"]);

        // 1. エスケープ文字を正常なJSONに変換
        string decodedJsonString = mazeResultData.Replace("\\\"", "\"");

        // JSON配列をラップしてパース
        var mazeDataList = JsonUtility.FromJson<MazeDataForJsonList>(decodedJsonString);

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
        callback.Invoke(true, returnData, seasonResultData);
    }

    private static void OnError(PlayFabError error)
    {
        Debug.LogError("Failed to retrieve title data: " + error.GenerateErrorReport());
        callback.Invoke(false, new List<MazeData>(), -1);
    }
}
