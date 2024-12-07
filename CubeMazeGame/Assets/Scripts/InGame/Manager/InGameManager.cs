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
        GameObject obj = (GameObject)Resources.Load("Player/Player");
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

    public void OnFinishGame()
    {
        SceneLoader.Instance.LoadSceneAsync(OutGameScenes.HomeScene.ToString());
    }
}
