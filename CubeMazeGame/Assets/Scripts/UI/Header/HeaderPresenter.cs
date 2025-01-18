using System;
using SeasonStamina;
using UnityEngine;

namespace Header
{
    // HeaderViewからHomePresenterに依頼する処理のインターフェース
    public interface IHeaderEventDelegate
    {
        public void LoadScene(string sceneName);
    }

    public interface IHeaderProcessDelegate
    {
        public void OnCompleteHeaderProcessInitialize(bool isSuccess);
    }

    public abstract class HeaderPresenterView : MonoBehaviour
    {
        // HeaderViewの初期化用抽象メソッド
        public abstract void Init(string playerName, int playerLevel);
        // HeaderViewにインターフェースを引継ぎする抽象メソッド
        public abstract void SetEventDelegate(IHeaderEventDelegate eventDelegate);

        public abstract void SetBackButtonImage();
    }

    public class HeaderPresenter : MonoBehaviour, IHeaderEventDelegate, ISeasonStaminaController
    {
        [SerializeField]
        private HeaderView view = default;

        [SerializeField]
        private HeaderModel model = default;

        [SerializeField]
        private SeasonStaminaController seasonStaminaController = default;

        private bool isRankingScene = false;

        private IHeaderProcessDelegate headerProcessDelegate;

        void Start()
        {
            // HeaderViewの初期化
            view.Init(model.GetPlayerName(), model.GetPlayerLevel());
            // HeaderViewにインターフェースを渡す
            view.SetEventDelegate(this);

            // シーズンスタミナを更新する
            seasonStaminaController.SetDelegate(this);
        }

        public void SetHeaderProcessDelegate(IHeaderProcessDelegate processDelegate)
        {
            headerProcessDelegate = processDelegate;
        }

        
        public void UpdateSeasonStamina(Action<bool, bool> callback)
        {
            // シーズンスタミナを更新
            seasonStaminaController.UpdateSeasonStamina((isSuccess, isUpdatingMaxSeasonStamina) =>
            {
                callback.Invoke(isSuccess, isUpdatingMaxSeasonStamina);
            });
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

        /// <summary>
        /// シーズンスタミナ更新処理が完了した時のコールバック
        /// </summary>
        /// <param name="isSuccess"></param>
        public void OnCompleteUpdatingSeasonStamina(bool isSuccess)
        {
            headerProcessDelegate.OnCompleteHeaderProcessInitialize(isSuccess);
        }
    }
}
