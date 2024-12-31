using System.Collections;
using System.Collections.Generic;
using Data;
using MazeSelect;
using TMPro;
using UnityEngine;

namespace MazeSelect
{
    public interface IMazeSelectNotOpenDialogDelegate
    {
        public void OnClickCloseButton();
    }

    public class MazeSelectNotOpenDialog : DialogBase
    {
        [SerializeField]
        private TMP_Text messageText = default;

        private IMazeSelectNotOpenDialogDelegate dialogDelegate = null;

        public void Init(IMazeSelectNotOpenDialogDelegate dialogDelegate, int dataIndex)
        {
            // ダイアログ基盤の初期化
            this.Init("迷路選択", OnOkButton, OnCancelButton);

            this.messageText.text = string.Format("Lv.{0}をクリアすると解除されます。", dataIndex);

            this.dialogDelegate = dialogDelegate;
        }

        private void OnOkButton()
        {
        }

        private void OnCancelButton()
        {
            dialogDelegate.OnClickCloseButton();
        }
    }
}
