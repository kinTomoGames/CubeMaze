using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    [SerializeField]
    private InGameManager gameManager = default;

    // ミリ秒タイマーを表示するテキスト
    [SerializeField]
    private Text timerTextMilliseconds = default;

    // 秒タイマーを表示するテキスト
    [SerializeField]
    private Text timerTextSeconds = default;

    // 分タイマーを表示するテキスト
    [SerializeField]
    private Text timerTextMinutes = default;

    // 経過時間
    private float elapsedTime = 0.0f;

    void Start()
    {
        // 初期化（タイマーを止めておく）
        ResetTimer();
    }

    void Update()
    {
        if (gameManager.IsStart && !gameManager.IsGoal)
        {
            // スタートしていてゴールしていない場合、タイマーを動作させる
            elapsedTime += Time.deltaTime;
            UpdateTimerDisplay();
        }
    }

    /// <summary>
    /// タイマーの表示を更新する
    /// </summary>
    private void UpdateTimerDisplay()
    {
        // 分、秒、ミリ秒を計算
        int minutes = Mathf.FloorToInt(elapsedTime / 60f); // 分
        int seconds = Mathf.FloorToInt(elapsedTime % 60f); // 秒
        int milliseconds = Mathf.FloorToInt((elapsedTime * 100f) % 100f); // ミリ秒

        // フォーマットして表示（00:00.00形式）
        timerTextMilliseconds.text = milliseconds.ToString("00");
        timerTextSeconds.text = seconds.ToString("00");
        timerTextMinutes.text = minutes.ToString("00");
    }

    /// <summary>
    /// タイマーをリセットする
    /// </summary>
    public void ResetTimer()
    {
        elapsedTime = 0.0f;
        UpdateTimerDisplay();
    }

    /// <summary>
    /// タイムを取得する
    /// </summary>
    /// <returns></returns>
    public string[] GetTime()
    {
        return new string[] { timerTextMinutes.text, timerTextSeconds.text, timerTextMilliseconds.text };
    }
}