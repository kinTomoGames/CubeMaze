using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Title
{
    public interface IAccountCreateDialog
    {
        void OnAccountCreateButton(string name);
    }
    public class AccountCreateDialog : MonoBehaviour
    {
        [SerializeField]
        private TMP_InputField nameInputField = default;

        [SerializeField]
        private Button accountCreateButton = default;

        private IAccountCreateDialog accountCreateDialogDelegate;

        public void Init(IAccountCreateDialog loginDialogDelegate)
        {
            this.accountCreateDialogDelegate = loginDialogDelegate;

            accountCreateButton.onClick.AddListener(OnLoginButton);
        }

        private void OnLoginButton()
        {
            var name = nameInputField.text;

            accountCreateDialogDelegate.OnAccountCreateButton(name);
        }
    }
}
