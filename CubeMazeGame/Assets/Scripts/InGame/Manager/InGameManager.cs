using UnityEngine;
using UnityEngine.SceneManagement;

public class InGameManager : MonoBehaviour
{
    [SerializeField]
    private CameraFollow cameraFollow = default;

    [SerializeField]
    private MiniMapCamera miniMapCamera = default;

    [SerializeField]
    private StartCountDownTimer startCountDownTimer = default;

    [SerializeField]
    private LongButtonComponent forwardButoon = default;

    [SerializeField]
    private Timer timer = default;

    private Player player = default;

    // スタートしているかどうか
    private bool isStart = false;

    public bool IsStart { get { return isStart; } }

    // ゴールしているかどうか
    private bool isGoal = false;

    public bool IsGoal {
        get { return isGoal; }
        set {  isGoal = value; }
    }

    void Start()
    {
        startCountDownTimer.OnStartCoundDown(OnEndStartCountDownTimer);

        // PlayerプレハブをGameObject型で取得
        GameObject obj = (GameObject)Resources.Load("Player/InGame/Player_" + InGameDataTransfer.useCharacter);
        // Playerプレハブを元に、インスタンスを生成、
        GameObject playerInstance = Instantiate(obj, new Vector3(2.0f, 0.5f, 2.5f), Quaternion.identity);

        // プレイヤー情報を取得する
        player = playerInstance.GetComponent<Player>();
        // プレイヤーにInGameManagerインスタンスを渡す
        player.SetGameManager(this);

        // プレイヤー情報が必要なクラスにそれぞれ共有
        cameraFollow.SetPlayer(player);
        miniMapCamera.SetPlayer(player);
        forwardButoon.SetGameObject(player.gameObject);
    }

    void Update()
    {
        
    }

    /// <summary>
    /// スタートカウントダウンタイマーが終了した時にコールバック
    /// </summary>
    private void OnEndStartCountDownTimer()
    {
        isStart = true;
    }

    /// <summary>
    /// ゲームが終了した時にコールバック
    /// </summary>
    public void OnFinishGame()
    {
        // タイムを取得する
        string[] times = timer.GetTime();

        // マジックナンバーになってしまっているが、00:00.00の順で配列に入れている
        string minutes = times[0];
        string seconds = times[1];
        string Milliseconds = times[2];

        // クリアタイムを引き継ぐためにデータを格納
        InGameDataTransfer.timerMinutes = int.Parse(minutes);
        InGameDataTransfer.timerSeconds = int.Parse(seconds);
        InGameDataTransfer.timerMilliseconds = int.Parse(Milliseconds);

        // シーン移動
        SceneLoader.Instance.LoadSceneAsync(OutGameScenes.ResultScene.ToString());
    }
}
