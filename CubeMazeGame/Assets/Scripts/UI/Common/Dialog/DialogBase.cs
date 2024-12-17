using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class DialogBase : MonoBehaviour
{
    [SerializeField]
    private TMP_Text title = default;

    [SerializeField]
    private Button button = default;

    [SerializeField]
    private Animator animator = default;

    protected void Init(string title, UnityAction buttonCallback)
    {
        if (animator != null)
            animator.enabled = false;

        // タイトル設定
        this.title.text = title;

        // ボタンクリックハンドリング登録
        button.onClick.AddListener(buttonCallback);
    }

    void Start()
    {
        if (animator != null)
            animator.enabled = true;
    }
}
