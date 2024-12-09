using AnimationHander;
using UnityEngine;

namespace Home
{
    // HomeViewからHomePresenterに依頼する処理のインターフェース
    public interface IHomeEventDelegate
    {
        public bool IsAnimation();
        public void LoadScene(string sceneName);
    }

    public abstract class HomePresenterView : MonoBehaviour
    {
        // HomeViewの初期化用抽象メソッド
        public abstract void Init();
        // HomeViewにインターフェースを引継ぎする抽象メソッド
        public abstract void SetEventDelegate(IHomeEventDelegate eventDelegate);
    }

    public class HomePresenter : MonoBehaviour, IHomeEventDelegate, IAnimationHandler
    {
        [SerializeField]
        private HomeView view = default;

        [SerializeField]
        private HomeModel model = default;

        [SerializeField]
        private AnimationHandler overViewAnimationHander = default;

        [SerializeField]
        private GameObject player = default;

        private bool isOverViewAnimation = false;

        public bool IsAnimation()
        {
            return isOverViewAnimation;
        }

        void Start()
        {
            // OverView中はPlayerオブジェクトを隠す
            player.SetActive(false);

            isOverViewAnimation = true;

            // HomeViewの初期化
            view.Init();
            // HomeViewにインターフェースを渡す
            view.SetEventDelegate(this);

            overViewAnimationHander.SetHandler(this);
        }

        /// <summary>
        /// シーン移動する
        /// </summary>
        /// <param name="sceneName"></param>
        public void LoadScene(string sceneName)
        {
            SceneLoader.Instance.LoadSceneAsync(sceneName);
        }

        /// <summary>
        /// OverViewアニメーションの終了イベント
        /// </summary>
        public void OnAnimationComplete()
        {
            isOverViewAnimation = false;

            // Playerオブジェクトを表示させる
            player.SetActive(true);
        }
    }
}
