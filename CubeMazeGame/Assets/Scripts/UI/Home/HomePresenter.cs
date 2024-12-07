using UnityEngine;

namespace Home
{
    // HomeViewからHomePresenterに依頼する処理のインターフェース
    public interface IHomeEventDelegate
    {
        public void LoadScene(string sceneName);
    }

    public abstract class HomePresenterView : MonoBehaviour
    {
        // HomeViewの初期化用抽象メソッド
        public abstract void Init();
        // HomeViewにインターフェースを引継ぎする抽象メソッド
        public abstract void SetEventDelegate(IHomeEventDelegate eventDelegate);
    }

    public class HomePresenter : MonoBehaviour, IHomeEventDelegate
    {
        [SerializeField]
        private HomeView view = default;

        [SerializeField]
        private HomeModel model = default;

        void Start()
        {
            // HomeViewの初期化
            view.Init();
            // HomeViewにインターフェースを渡す
            view.SetEventDelegate(this);
        }

        /// <summary>
        /// シーン移動する
        /// </summary>
        /// <param name="sceneName"></param>
        public void LoadScene(string sceneName)
        {
            SceneLoader.Instance.LoadSceneAsync(sceneName);
        }
    }
}
