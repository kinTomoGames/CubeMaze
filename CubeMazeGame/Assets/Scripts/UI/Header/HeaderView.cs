using Home;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Header
{
    public class HeaderView : HeaderPresenterView
    {
        [SerializeField]
        private Text levelText = default;

        [SerializeField]
        private Text nameText = default;

        [SerializeField]
        private Button homeButton = default;

        private IHeaderEventDelegate headerEventDelegate;

        public override void Init(string playerName, int playerLevel)
        {
            // ホーム画面かどうか
            bool isHomeScene = SceneManager.GetActiveScene().name == OutGameScenes.HomeScene.ToString();
            // ホーム画面の場合、ホームボタンを非表示にする
            homeButton.gameObject.SetActive(!isHomeScene);

            nameText.text = playerName;
            levelText.text = "Lv. " + playerLevel;

            homeButton.onClick.AddListener(OnHomeButton);
        }

        public override void SetEventDelegate(IHeaderEventDelegate eventDelegate)
        {
            headerEventDelegate = eventDelegate;
        }

        private void OnHomeButton()
        {
            headerEventDelegate.LoadScene(OutGameScenes.HomeScene.ToString());
        }
    }
}
