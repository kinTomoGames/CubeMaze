using AnimationHander;
using Data;
using UnityEngine;

namespace Result
{
    // ResultViewからResultPresenterに依頼する処理のインターフェース
    public interface IResultEventDelegate
    {
        public bool IsAnimation();
        public void LoadScene(string sceneName);
    }

    public abstract class ResultPresenterView : MonoBehaviour
    {
        // ResultViewの初期化用抽象メソッド
        public abstract void Init(string timerText);
        // ResultViewにインターフェースを引継ぎする抽象メソッド
        public abstract void SetEventDelegate(IResultEventDelegate eventDelegate);
    }

    public class ResultPresenter : MonoBehaviour, IAnimationHandler, IResultEventDelegate
    {
        [SerializeField]
        private ResultView view = default;

        [SerializeField]
        private ResultModel model = default;

        [SerializeField]
        private AnimationHandler overViewAnimationHander = default;

        [SerializeField]
        private GameObject overView = default;

        private GameObject useCharacter = default;

        private bool isOverViewAnimation = false;

        public bool IsAnimation()
        {
            return isOverViewAnimation;
        }

        void Start()
        {
            // TODO:: 以下処理はロード画面が開いた時に行う
            overView.SetActive(true);
            isOverViewAnimation = true;

            // ResultViewの初期化
            ViewInit();

            overViewAnimationHander.SetHandler(this);

            // 使用しているキャラクターを生成する
            useCharacter = model.InstantiateUseCharacter();

            // OverView中は使用キャラクターを隠す
            useCharacter.SetActive(false);
        }

        /// <summary>
        /// Viewの初期化
        /// </summary>
        private void ViewInit()
        {
            // タイマーテキストを取得する
            var timerText = model.GetTimerText();

            // ResultViewの初期化
            view.Init(timerText);
            // ResultViewにインターフェースを渡す
            view.SetEventDelegate(this);
        }

        /// <summary>
        /// OverViewアニメーションの終了イベント
        /// </summary>
        public void OnAnimationComplete()
        {
            isOverViewAnimation = false;

            // 使用キャラクターを表示させる
            useCharacter.SetActive(true);
        }

        public void LoadScene(string sceneName)
        {
        }
    }
}
