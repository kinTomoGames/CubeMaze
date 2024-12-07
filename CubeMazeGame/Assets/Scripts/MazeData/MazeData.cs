namespace Data
{
    public enum MazeTerrain
    {
        // レンガ系
        RedBrick,
        WhiteBrick
    }
    public struct MazeData
    {
        public int mazeLevelNumber;
        public string mazeSceneName;
        public MazeTerrain mazeTerrain;

        // コンストラクタ
        public MazeData(int mazeLevelNumber, string mazeSceneName, MazeTerrain mazeTerrain)
        {
            this.mazeLevelNumber = mazeLevelNumber;
            this.mazeSceneName = mazeSceneName;
            this.mazeTerrain = mazeTerrain;
        }
    }
}