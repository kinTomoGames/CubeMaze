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
        public abstract void Init(string playerName, int playerLevel);
        // HeaderViewにインターフェースを引継ぎする抽象メソッド
        public abstract void SetEventDelegate(IHeaderEventDelegate eventDelegate);

        public abstract void SetBackButtonImage();
    }

    public class HeaderPresenter : MonoBehaviour, IHeaderEventDelegate
    {
        [SerializeField]
        private HeaderView view = default;

        [SerializeField]
        private HeaderModel model = default;

        private bool isRankingScene = false;

        void Start()
        {
            // HeaderViewの初期化
            view.Init(model.GetPlayerName(), model.GetPlayerLevel());
            // HeaderViewにインターフェースを渡す
            view.SetEventDelegate(this);
        }

        /// <summary>
        /// ランキングシーンかどうかをセット
        /// </summary>
        /// <param name="isRanking"></param>
        public void SetIsRankingScene(bool isRanking)
        {
            isRankingScene = isRanking;

            if (isRanking)
            {
                // ランキング画面の場合、ヘッダーの戻るボタンを設定
                view.SetBackButtonImage();
            }
        }

        /// <summary>
        /// シーン移動する
        /// </summary>
        /// <param name="sceneName"></param>
        public void LoadScene(string sceneName)
        {
            if (isRankingScene)
            {
                // ランキング画面の場合
                SetIsRankingScene(false);

                // ランキングシーンをアンロードする
                SceneLoader.Instance.UnloadAdditiveScene(OutGameScenes.RankingScene.ToString());
            }
            else
            {
                SceneLoader.Instance.LoadSceneAsync(sceneName);
            }
        }
    }
}
