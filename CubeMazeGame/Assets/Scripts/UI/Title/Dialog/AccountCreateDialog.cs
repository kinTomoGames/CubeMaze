using TMPro;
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

        private IAccountCreateDialog accountCreateDialogDelegate;

        public void Init(IAccountCreateDialog loginDialogDelegate)
        {
            // ダイアログ基盤の初期化
            this.Init("アカウント作成", OnLoginButton);

            this.accountCreateDialogDelegate = loginDialogDelegate;
        }

        private void OnLoginButton()
        {
            var name = nameInputField.text;

            accountCreateDialogDelegate.OnAccountCreateButton(name);
        }
    }
}
