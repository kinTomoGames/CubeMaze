using System;
using System.Collections.Generic;

namespace Data
{
    public enum MazeTerrain
    {
        // レンガ系
        RedBrick,
        WhiteBrick
    }

    /// <summary>
    /// クライアント側の迷路データ
    /// </summary>
    [Serializable]
    public class MazeData
    {
        public string id;
        public int levelNumber;
        public string sceneName;
        public MazeTerrain terrain;
        public int exp;

        public MazeData(string id, int levelNumber, string sceneName, MazeTerrain terrain, int exp)
        {
            this.id = id;
            this.levelNumber = levelNumber;
            this.sceneName = sceneName;
            this.terrain = terrain;
            this.exp = exp;
        }
    }

    /// <summary>
    /// サーバー側の迷路データ
    /// </summary>
    [Serializable]
    public class MazeDataForJson
    {
        public string id;
        public int level_number;
        public string scene_name;
        public string terrain;
        public int exp;
    }

    /// <summary>
    /// サーバー側の迷路データリスト
    /// </summary>
    [Serializable]
    public class MazeDataForJsonList
    {
        public List<MazeDataForJson> MazeData;
    }
}