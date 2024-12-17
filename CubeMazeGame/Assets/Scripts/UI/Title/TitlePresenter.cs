using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Title
{
    // TitleViewからHomePresenterに依頼する処理のインターフェース
    public interface ITitleEventDelegate
    {
        public void OnStartButton();
        public void LoadScene(string sceneName);
    }

    public abstract class TitlePresenterView : MonoBehaviour
    {
        // TitleViewの初期化用抽象メソッド
        public abstract void Init();
        // TitleViewにインターフェースを引継ぎする抽象メソッド
        public abstract void SetEventDelegate(ITitleEventDelegate eventDelegate);
        public abstract void SetStartButton();
    }

    public class TitlePresenter : MonoBehaviour, ITitleEventDelegate, IAccountCreateDialog
    {
        [SerializeField]
        private TitleView titleView = default;

        [SerializeField]
        private TitleModel titleModel = default;

        [SerializeField]
        private GameObject dialog = default;

        [SerializeField]
        private AccountCreateDialog accountCreateDialog = default;

        [SerializeField]
        private Animator accountCreateDialogAnimator = default;

        [SerializeField]
        private GameObject loadingScreen = default;

        void Start()
        {
            loadingScreen.SetActive(false);

            titleView.Init();
            titleView.SetEventDelegate(this);

            dialog.gameObject.SetActive(false);
            accountCreateDialogAnimator.enabled = false;
            accountCreateDialog.Init(this);

            // コルーチンの起動
            StartCoroutine(DelayCoroutine(2, () =>
            {
                // 3秒後にここの処理が実行される
                titleView.SetStartButton();
            }));
        }

        /// <summary>
        /// 一定時間後に処理を呼び出すコルーチン
        /// </summary>
        /// <param name="seconds"></param>
        /// <param name="action"></param>
        /// <returns></returns>
        private IEnumerator DelayCoroutine(float seconds, Action action)
        {
            yield return new WaitForSeconds(seconds);
            action?.Invoke();
        }

        public void OnStartButton()
        {
            if (titleModel.IsCreateAccount())
            {
                // アカウントを新規作成する場合
                // アカウント作成ダイアログを表示させる
                dialog.gameObject.SetActive(true);
                accountCreateDialogAnimator.enabled = true;
            }
            else
            {
                // 既にアカウントがある場合、ログインを行う
                LoginProcess();
            }
        }

        public void OnAccountCreateButton(string name)
        {
            LoginProcess(name);
        }

        private void LoginProcess(string name = "")
        {
            // ロード画面を表示
            loadingScreen.SetActive(true);

            titleModel.LoginApiProcess(OnResultLoginProcess, name);
        }

        public void OnResultLoginProcess(bool isSuccess)
        {
            if (isSuccess)
            {
                // ログイン成功した場合はホーム画面に遷移する
                LoadScene(OutGameScenes.HomeScene.ToString());
                return;
            }
            // TODO:: 失敗した時の処理
            dialog.gameObject.SetActive(false);
        }

        public void LoadScene(string sceneName)
        {
            SceneLoader.Instance.LoadSceneAsync(sceneName);
        }
    }
}
