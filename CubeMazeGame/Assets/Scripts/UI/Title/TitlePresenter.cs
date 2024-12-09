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
        private TitleView titleView;

        [SerializeField]
        private TitleModel titleModel;

        [SerializeField]
        private AccountCreateDialog accountCreateDialog;

        [SerializeField]
        private Animator accountCreateDialogAnimator;

        void Start()
        {
            titleView.Init();
            titleView.SetEventDelegate(this);

            accountCreateDialog.gameObject.SetActive(false);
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
                accountCreateDialog.gameObject.SetActive(true);
                accountCreateDialogAnimator.enabled = true;
            }
            else
            {
                // 既にアカウントがある場合、ログインを行う
                titleModel.LoginApiProcess(OnResultLoginProcess);
            }
        }

        public void OnAccountCreateButton(string name)
        {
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
            accountCreateDialog.gameObject.SetActive(false);
        }

        public void LoadScene(string sceneName)
        {
            SceneLoader.Instance.LoadSceneAsync(sceneName);
        }
    }
}
