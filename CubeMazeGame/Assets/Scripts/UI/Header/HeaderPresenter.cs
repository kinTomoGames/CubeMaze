using System.Collections;
using System.Collections.Generic;
using Home;
using UnityEngine;

namespace Header
{
    // HeaderViewからHomePresenterに依頼する処理のインターフェース
    public interface IHeaderEventDelegate
    {
        public void LoadScene(string sceneName);
    }

    public abstract class HeaderPresenterView : MonoBehaviour
    {
        // HeaderViewの初期化用抽象メソッド
        public abstract void Init();
        // HeaderViewにインターフェースを引継ぎする抽象メソッド
        public abstract void SetEventDelegate(IHeaderEventDelegate eventDelegate);
    }

    public class HeaderPresenter : MonoBehaviour, IHeaderEventDelegate
    {
        [SerializeField]
        private HeaderView view = default;

        [SerializeField]
        private HeaderModel model = default;

        void Start()
        {
            // HeaderViewの初期化
            view.Init();
            // HeaderViewにインターフェースを渡す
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
