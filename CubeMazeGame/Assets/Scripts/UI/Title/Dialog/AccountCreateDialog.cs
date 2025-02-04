using TMPro;
using Unity.VisualScripting;
using UnityEngine;

namespace Title
{
    public interface IAccountCreateDialog
    {
        void OnAccountCreateButton(string name);
    }
    public class AccountCreateDialog : DialogBase
    {
        [SerializeField]
        private TMP_InputField nameInputField = default;

        [SerializeField]
        private GameObject errorMessage = default;

        private IAccountCreateDialog accountCreateDialogDelegate;

        public void Init(IAccountCreateDialog loginDialogDelegate)
        {
            // ダイアログ基盤の初期化
            this.Init("アカウント作成", OnLoginButton, OnCancelButton);

            this.accountCreateDialogDelegate = loginDialogDelegate;
        }

        private void OnLoginButton()
        {
            var name = nameInputField.text;
            if (string.IsNullOrEmpty(name))
            {
                // 名前が入力されていない場合、エラーメッセージ表示
                errorMessage.SetActive(true);
                return;
            }

            accountCreateDialogDelegate.OnAccountCreateButton(name);
        }

        /// <summary>
        /// キャンセルボタンは使用しないので何もしない
        /// </summary>
        private void OnCancelButton() { }
    }
}
