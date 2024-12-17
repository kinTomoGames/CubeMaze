using System.Collections;
using System.Collections.Generic;
using AnimationHander;
using Data;
using UnityEngine;

namespace MazeSelect
{
    // MazeSelectViewからHomePresenterに依頼する処理のインターフェース
    public interface IMazeSelectEventDelegate
    {
        public bool IsChangeThmbnail(int changeIndex);
        public void SetSelectedThumbnailIndex(int index);
        public string GetMazeTerrainSpriteName(int dataIndex);
        public int GetLevelCountFromIndex(int dataIndex);
        public bool IsAnimation();
        public void LoadScene(int dataIndex);
    }

    public abstract class MazeSelectPresenterView : MonoBehaviour
    {
        // MazeSelectViewの初期化用抽象メソッド
        public abstract void Init(int thumbnailMaxCount, int levelMaxCount);
        // MazeSelectViewにインターフェースを引継ぎする抽象メソッド
        public abstract void SetEventDelegate(IMazeSelectEventDelegate eventDelegate);
    }

    public class MazeSelectPresenter : MonoBehaviour, IMazeSelectEventDelegate, IMazeSelectModelEventDelegate, IAnimationHandler
    {
        [SerializeField]
        private MazeSelectView view = default;

        [SerializeField]
        private AnimationHandler hander = default;

        [SerializeField]
        private GameObject overView;

        [SerializeField]
        private GameObject loadingView;

        private MazeSelectModel model = default;

        private MazeSelectManager manager = default;

        private int selectedThumbnailIndex = 0;

        private bool isOverViewAnimation = false;

        public bool IsAnimation()
        {
            return isOverViewAnimation;
        }

        public void SetSelectedThumbnailIndex(int index)
        {
            selectedThumbnailIndex = index;
        }

        void Start()
        {
            // ロード画面の表示
            loadingView.SetActive(true);

            // HeaderViewにインターフェースを渡す
            view.SetEventDelegate(this);

            // マネージャーの生成
            manager = new MazeSelectManager();
            // マネージャーの初期化
            manager.Init();

            // Modelの生成
            model = new MazeSelectModel();
            // Modelへ迷路データ取得依頼
            model.GetMazeData(this);

            hander.SetHandler(this);
        }

        /// <summary>
        /// サムネイルを変更したかどうか
        /// </summary>
        /// <param name="changeIndex">確認するサムネイルのIndex</param>
        /// <returns>trueの場合、変更</returns>
        public bool IsChangeThmbnail(int changeIndex)
        {
            return selectedThumbnailIndex != changeIndex;
        }

        public void OnMazeData(List<MazeData> mazeData)
        {
            foreach (MazeData data in mazeData)
            {
                manager.Add(data);
            }

            // サムネイルの最大数を取得する
            int thumbnailMaxCount = manager.GetMazeTerrainCount();

            // レベルの最大数を取得する(1番最初に選択されるのはRedBrickなので固定で設定)
            int levelMaxCount = manager.GetLevelCount(MazeTerrain.RedBrick);

            // MazeSelectViewの初期化
            view.Init(thumbnailMaxCount, levelMaxCount);

            // overViewのアニメーション開始
            overView.SetActive(true);
            isOverViewAnimation = true;

            // ロード画面の非表示
            loadingView.SetActive(false);
        }

        /// <summary>
        /// 迷路地形のSprite用のファイル名取得
        /// </summary>
        /// <param name="dataIndex"></param>
        /// <returns></returns>
        public string GetMazeTerrainSpriteName(int dataIndex)
        {
            var terrain = manager.GetMazeTerrainFromIndex(dataIndex);
            switch (terrain)
            {
                case MazeTerrain.RedBrick:
                    return "Red_Brick";
                case MazeTerrain.WhiteBrick:
                    return "White_Brick";
                default:
                    return "";
            }
        }

        /// <summary>
        /// データインデックスからレベルの最大数を取得
        /// </summary>
        /// <param name="dataIndex"></param>
        /// <returns></returns>
        public int GetLevelCountFromIndex(int dataIndex)
        {
            // データインデックスから迷路の地形を取得する
            var terrain = manager.GetMazeTerrainFromIndex(dataIndex);
            // 迷路の地形からレベルの最大値を取得する
            return manager.GetLevelCount(terrain);
        }

        /// <summary>
        /// OverViewアニメーションの終了イベント
        /// </summary>
        public void OnAnimationComplete()
        {
            isOverViewAnimation = false;
        }

        /// <summary>
        /// シーン移動する
        /// </summary>
        /// <param name="dataIndex"></param>
        public void LoadScene(int dataIndex)
        {
            var sceneName = manager.GetMazeSceneName(selectedThumbnailIndex, dataIndex);
            SceneLoader.Instance.LoadSceneAsync(sceneName);
        }
    }
}
