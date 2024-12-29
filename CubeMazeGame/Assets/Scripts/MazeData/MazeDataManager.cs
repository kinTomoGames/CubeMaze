using System.Collections.Generic;
using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;
using Data;
using System;

public class MazeDataManager
{
    private static Action<List<MazeData>> callback;

    // PlayFabから迷路データを取得
    public static void LoadData(Action<List<MazeData>> action)
    {
        callback = action;

        PlayFabClientAPI.GetTitleData(new GetTitleDataRequest(), OnSuccess, OnError);
    }

    private static void OnSuccess(GetTitleDataResult result)
    {
        var data = result.Data["MazeData"];

        // 1. エスケープ文字を正常なJSONに変換
        string decodedJsonString = data.Replace("\\\"", "\"");

        // JSON配列をラップしてパース
        var mazeDataList = JsonUtility.FromJson<MazeDataForJsonList>(decodedJsonString);

        List<MazeData> returnData = new List<MazeData>();

        // データの表示
        foreach (var mazeData in mazeDataList.MazeData)
        {
            switch (mazeData.terrain)
            {
                case "Red_Brick":
                    returnData.Add(new MazeData(mazeData.id, mazeData.level_number, mazeData.scene_name, MazeTerrain.RedBrick, mazeData.exp, mazeData.full_screen_max_count));
                    break;
                case "White_Brick":
                    returnData.Add(new MazeData(mazeData.id, mazeData.level_number, mazeData.scene_name, MazeTerrain.WhiteBrick, mazeData.exp, mazeData.full_screen_max_count));
                    break;
                default:
                    break;
            }
        }
        callback.Invoke(returnData);
    }

    private static void OnError(PlayFabError error)
    {
        Debug.LogError("Failed to retrieve title data: " + error.GenerateErrorReport());
    }
}
