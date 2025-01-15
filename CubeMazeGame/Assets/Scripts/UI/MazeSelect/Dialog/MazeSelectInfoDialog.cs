

using Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MazeSelect
{
    public interface IMazeSelectInfoDialogDelegate
    {
        public void OnClickDialogButton(bool isOk, int dataIndex);
        public void OnClickRankingButton(MazeTerrain terrain, int level);
    }

    public class MazeSelectInfoDialog : DialogBase
    {
        [SerializeField]
        private Image mazeImage = default;

        [SerializeField]
        private TMP_Text terrainText = default;

        [SerializeField]
        private TMP_Text levelText = default;

        [SerializeField]
        private TMP_Text mapFullScreenMaxCountText = default;

        [SerializeField]
        private Button rankingButton = default;

        private IMazeSelectInfoDialogDelegate dialogDelegate;

        private MazeTerrain mazeTerrain;
        private int dataIndex = -1;

        public void Init(IMazeSelectInfoDialogDelegate dialogDelegate, MazeTerrain terrain, string terrainText, int dataIndex, int fullScreenMaxCount)
        {
            // ダイアログ基盤の初期化
            this.Init("迷路選択", OnOkButton, OnCancelButton);

            rankingButton.onClick.AddListener(OnRankingButton);

            this.terrainText.text = terrainText;
            this.levelText.text = terrain == MazeTerrain.Season
                ? (dataIndex + 1).ToString()
                : string.Format("Lv. {0}", (dataIndex + 1).ToString());
            this.mapFullScreenMaxCountText.text = string.Format("拡大マップ上限回数 {0}", fullScreenMaxCount.ToString());

            string mazeIamgePath = string.Format("Texture/MazeImage/{0}/{0}_{1}", terrain.ToString(), dataIndex + 1);

            this.mazeImage.sprite = Resources.Load<Sprite>(mazeIamgePath);

            this.dialogDelegate = dialogDelegate;
            this.mazeTerrain = terrain;
            this.dataIndex = dataIndex;
        }

        private void OnDisable()
        {
            rankingButton.onClick.RemoveListener(OnRankingButton);
        }

        private void OnRankingButton()
        {
            dialogDelegate.OnClickRankingButton(mazeTerrain, dataIndex + 1);
        }

        /// <summary>
        /// OKボタン押下時
        /// </summary>
        private void OnOkButton()
        {
            dialogDelegate.OnClickDialogButton(true, dataIndex);
        }

        /// <summary>
        /// キャンセルボタン押下時
        /// </summary>
        private void OnCancelButton()
        {
            dialogDelegate.OnClickDialogButton(false, dataIndex);
        }
    }
}
