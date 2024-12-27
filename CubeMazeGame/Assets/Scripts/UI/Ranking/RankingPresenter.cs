using System.Collections;
using System.Collections.Generic;
using PlayFab.ClientModels;
using PlayFab;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;
using AnimationHander;
using Header;
using Data;
using UnityEditorInternal.Profiling.Memory.Experimental;

namespace Ranking
{
    // RankingViewからRankingPresenterに依頼する処理のインターフェース
    public interface IRankingEventDelegate
    {
        public void LoadScene(string sceneName);
    }

    public abstract class RankingPresenterView : MonoBehaviour
    {
        // RankingViewの初期化用抽象メソッド
        public abstract void Init(string mazeNameText);
        // RankingViewにインターフェースを引継ぎする抽象メソッド
        public abstract void SetEventDelegate(IRankingEventDelegate eventDelegate);
    }

    public class RankingPresenter : MonoBehaviour, IRankingEventDelegate
    {
        [SerializeField]
        private RankingView view = default;

        [SerializeField]
        private RankingModel model = default;

        [SerializeField]
        private Transform rankingScrollContentTransform = default;

        [SerializeField]
        private GameObject rankingContentViewObject = default;

        [SerializeField]
        private GameObject loadingView = default;

        [SerializeField]
        private GameObject overView = default;

        [SerializeField]
        private HeaderPresenter headerPresenter = default;

        void Start()
        {
            // ロード画面を表示
            loadingView.SetActive(true);

            // 迷路名
            var mazeName = MazeSelectManager.GetMazeTextName(model.GetMazeTerrain());
            var mazeNameText = string.Format("{0} Lv.{1}", mazeName, model.GetMazeLevel());

            view.Init(mazeNameText);
            view.SetEventDelegate(this);

            headerPresenter.SetIsRankingScene(true);

            // ランキングを取得する
            GetRanking();
        }

        /// <summary>
        /// ランキングを取得する
        /// </summary>
        private void GetRanking()
        {
            // ランキングを取得する
            model.GetRanking(async (isSuccess, dataList) =>
            {
                int myRank = -1;
                string myRankingTime = null;
                foreach (var data in dataList)
                {
                    var rank = data.Position + 1;
                    var name = data.DisplayName;
                    var scoreTime = data.StatValue;

                    string playFabId = data.PlayFabId;

                    if (name == InternalData.GetPlayerName())
                    {
                        // 自分の場合
                        myRank = rank;
                        myRankingTime = model.GetTime(scoreTime);
                    }

                    // ユーザーのレベルと使用キャラを非同期で取得し、完了を待つ
                    var (level, useCharacterName) = await model.GetUserLevelUseCharacterAsync(playFabId);

                    // スクロールコンテンツを追加
                    AddScrollContent(rank, level, name, scoreTime, useCharacterName);
                }

                view.SetMyRankingInfo(myRank, myRankingTime);

                // ロード画面の終了
                FinishLoadingView();
            });
        }

        /// <summary>
        /// コンテンツの追加処理
        /// </summary>
        /// <param name="rank"></param>
        /// <param name="level"></param>
        /// <param name="name"></param>
        /// <param name="scoreTime"></param>
        /// <param name="useCharacterName"></param>
        private void AddScrollContent(int rank, int level, string name, int scoreTime, string useCharacterName)
        {
            // プレハブをインスタンス化
            GameObject content = Instantiate(rankingContentViewObject, rankingScrollContentTransform);

            // アイテムの名前を設定 (UIの場合はテキストなどの変更)
            var rankingContentView = content.GetComponentInChildren<RankingContentView>();
            if (rankingContentView != null)
            {
                // コンテンツを初期化
                rankingContentView.Init(rank, level, name, scoreTime, useCharacterName);
            }
        }

        /// <summary>
        /// ロード画面の終了
        /// </summary>
        private void FinishLoadingView()
        {
            // ロード画面の非表示
            loadingView.SetActive(false);

            // オーバー画面の表示
            overView.SetActive(true);
        }

        public void LoadScene(string sceneName)
        {
        }
    }
}
