using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // シングルトンインスタンス
    public static SceneLoader Instance { get; private set; }

    private void Awake()
    {
        // シングルトンの設定
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject); // シーン遷移しても破棄されない
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    /// <summary>
    /// シーンを遷移する
    /// </summary>
    /// <param name="sceneName">遷移先のシーン名</param>
    public void LoadScene(string sceneName)
    {
        if (SceneManager.GetSceneByName(sceneName) != null)
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError($"シーン名 '{sceneName}' が存在しません！");
        }
    }

    /// <summary>
    /// 非同期でシーンを遷移する
    /// </summary>
    /// <param name="sceneName">遷移先のシーン名</param>
    public void LoadSceneAsync(string sceneName)
    {
        if (SceneManager.GetSceneByName(sceneName) != null)
        {
            StartCoroutine(LoadSceneCoroutine(sceneName));
        }
        else
        {
            Debug.LogError($"シーン名 '{sceneName}' が存在しません！");
        }
    }

    private System.Collections.IEnumerator LoadSceneCoroutine(string sceneName)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        while (!asyncLoad.isDone)
        {
            yield return null; // ロードが完了するまで待つ
        }
    }
}