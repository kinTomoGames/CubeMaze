using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Home
{
    public class HomeView : HomePresenterView
    {
        [SerializeField]
        private Button mazeGameButton = default;

        [SerializeField]
        private Button CharChangeButton = default;

        [SerializeField]
        private Button CharTrainingButton = default;

        [SerializeField]
        private Button SettingButton = default;

        private IHomeEventDelegate homeEventDelegate;

        public override void Init()
        {
            mazeGameButton.onClick.AddListener(OnMazeGameButton);
            CharChangeButton.onClick.AddListener(OnCharChangeButton);
            CharTrainingButton.onClick.AddListener(OnCharTrainingButton);
            SettingButton.onClick.AddListener(OnSettingButton);
        }

        public override void SetEventDelegate(IHomeEventDelegate eventDelegate)
        {
            homeEventDelegate = eventDelegate;
        }

        private void OnMazeGameButton()
        {
            Debug.Log("ñ¿òH");
            homeEventDelegate.LoadScene(OutGameScenes.MazeSelectScene.ToString());
        }

        private void OnCharChangeButton()
        {
            Debug.Log("ÉLÉÉÉâïœçX");
        }

        private void OnCharTrainingButton()
        {
            Debug.Log("ÉLÉÉÉâàÁê¨");
        }

        private void OnSettingButton()
        {
            Debug.Log("ê›íË");
        }
    }
}
