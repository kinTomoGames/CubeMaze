using UnityEngine;
using UnityEngine.SceneManagement;

public class InGameManager : MonoBehaviour
{
    [SerializeField]
    private StartCountDownTimer startCountDownTimer = default;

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
        SceneManager.LoadScene("TestGameStart");
    }
}
