

using Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MazeSelect
{
    public interface IMazeSelectInfoDialogDelegate
    {
        public void OnClickDialogButton(bool isOk, int dataIndex);
    }

    public class MazeSelectInfoDialog : DialogBase
    {
        [SerializeField]
        private Image mazeImage = default;

        [SerializeField]
        private TMP_Text terrainText = default;

        [SerializeField]
        private TMP_Text levelText = default;

        private IMazeSelectInfoDialogDelegate dialogDelegate;

        private int dataIndex = -1;

        public void Init(IMazeSelectInfoDialogDelegate dialogDelegate, MazeTerrain terrain, string terrainText, int dataIndex)
        {
            // ダイアログ基盤の初期化
            this.Init("迷路選択", OnOkButton, OnCancelButton);

            this.terrainText.text = terrainText;
            this.levelText.text = (dataIndex + 1).ToString();

            string mazeIamgePath = string.Format("Texture/MazeImage/{0}/{0}_{1}", terrain.ToString(), dataIndex + 1);

            this.mazeImage.sprite = Resources.Load<Sprite>(mazeIamgePath);

            this.dialogDelegate = dialogDelegate;
            this.dataIndex = dataIndex;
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
