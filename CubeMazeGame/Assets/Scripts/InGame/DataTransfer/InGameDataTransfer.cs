using Data;

/// <summary>
/// インゲームデータを引き渡す用のクラス
/// </summary>
public static class InGameDataTransfer
{
    // 使用キャラ
    public static string useCharacter;

    // 迷路の地形
    public static MazeTerrain mazeTerrain;

    // 迷路のレベル
    public static int mazeLevel;

    // 迷路の獲得経験値
    public static int mazeExp;

    // 迷路のマップ拡大上限
    public static int fullScreenMaxCount = 2;

    // 分タイマー
    public static int timerMinutes;

    // 秒タイマー
    public static int timerSeconds;

    // ミリ秒タイマー
    public static int timerMilliseconds;
}
