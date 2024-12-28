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
        private Button backButton = default;

        [SerializeField]
        private Image backButtonImage = default;

        [SerializeField]
        private Sprite backButtonSprite = default;

        private IHeaderEventDelegate headerEventDelegate;

        public override void Init(string playerName, int playerLevel)
        {
            // ホーム画面かどうか
            bool isHomeScene = SceneManager.GetActiveScene().name == OutGameScenes.HomeScene.ToString();
            // ホーム画面の場合、ホームボタンを非表示にする
            backButton.gameObject.SetActive(!isHomeScene);

            nameText.text = playerName;
            levelText.text = "Lv. " + playerLevel;

            backButton.onClick.AddListener(OnBackButton);
        }

        public override void SetEventDelegate(IHeaderEventDelegate eventDelegate)
        {
            headerEventDelegate = eventDelegate;
        }

        public override void SetBackButtonImage()
        {
            backButtonImage.sprite = backButtonSprite;
        }

        private void OnBackButton()
        {
            headerEventDelegate.LoadScene(OutGameScenes.HomeScene.ToString());
        }
    }
}
