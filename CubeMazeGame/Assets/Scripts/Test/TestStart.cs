using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TestStart : MonoBehaviour
{
    [SerializeField]
    private Button button = default;

    void Start()
    {
        button.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        SceneManager.LoadScene("InGameScene");
    }
}
