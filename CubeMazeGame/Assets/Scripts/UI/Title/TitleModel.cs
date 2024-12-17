using System.Collections;
using System.Collections.Generic;
using PlayFab.ClientModels;
using PlayFab;
using UnityEngine;
using System;
using UnityEngine.Events;

namespace Title
{
    public class TitleModel : MonoBehaviour
    {

        // アカウントを作成するかどうか
        private bool isCreateAccount;
        //ログイン時に使うID
        private string customId;

        private UnityAction<bool> callback;
        private string registerPlayerName;

        public void LoginApiProcess(UnityAction<bool> action, string registerPlayerName = null)
        {
            callback = action;
            this.registerPlayerName = registerPlayerName;

            if (string.IsNullOrEmpty(PlayFabSettings.TitleId))
            {
                PlayFabSettings.TitleId = "56BCD";
            }

            customId = LoadCustomID();

            var request = new LoginWithCustomIDRequest { CustomId = customId, CreateAccount = isCreateAccount };
            PlayFabClientAPI.LoginWithCustomID(request, OnSuccessLogin, OnErrorLogin);
        }

        /// <summary>
        /// ログイン成功時
        /// </summary>
        /// <param name="result"></param>
        private void OnSuccessLogin(LoginResult result)
        {
            if (isCreateAccount && !result.NewlyCreated)
            {
                // アカウントを作成しようとしたのに、IDが既に使われていて、出来なかった場合
                Debug.LogWarning("CustomId already used:" + customId);
                // ログインのリトライ
                LoginApiProcess(callback, registerPlayerName);
                return;
            }

            if (result.NewlyCreated)
            {
                // アカウント新規作成できたらIDを保存
                Debug.Log("Create Success");
                SaveCustomID(result.PlayFabId);

                // プレイヤー名を設定する
                SetPlayerName();
            }
            else
            {
                Debug.Log("Login Success");
                // 迷路データをロードする
                callback.Invoke(true);
            }
        }

        /// <summary>
        /// ログイン失敗時
        /// </summary>
        /// <param name="error"></param>
        private void OnErrorLogin(PlayFabError error)
        {
            Debug.LogError("Login Error Statas Code:" + error.Error);
            Debug.LogError("Login Error:" + error.GenerateErrorReport());
            callback.Invoke(false);
        }

        /// <summary>
        /// プレイヤー名を設定する
        /// </summary>
        private void SetPlayerName()
        {
            if (string.IsNullOrEmpty(registerPlayerName))
            {
                // 名前がない場合、何もしない
                callback.Invoke(true);
                return;
            }
            // 名前をリクエストに格納
            var request = new UpdateUserDataRequest()
            {
                Data = new Dictionary<string, string>
            {
                { "Name", registerPlayerName },
                { "Level", "0" }
                }
            };

            PlayFabClientAPI.UpdateUserData(request, OnSuccessSetPlayerName, OnErrorSetPlayerName);
        }

        /// <summary>
        /// プレイヤー名の設定が成功した場合のコールバック
        /// </summary>
        /// <param name="result"></param>
        private void OnSuccessSetPlayerName(UpdateUserDataResult result)
        {
            Debug.Log("Success SetPlayerName");
            SavePlayerName();
            SavePlayerLevel();

            // 迷路データをロードする
            callback.Invoke(true);
        }

        /// <summary>
        /// プレイヤー名の設定が失敗した場合のコールバック
        /// </summary>
        /// <param name="error"></param>
        private void OnErrorSetPlayerName(PlayFabError error)
        {
            Debug.LogError("Error SetPlayerName Statas Code:" + error.Error);
            Debug.LogError("Error SetPlayerName:" + error.GenerateErrorReport());
            callback.Invoke(false);
        }

        /// <summary>
        /// カスタムIDをロード取得する
        /// </summary>
        /// <returns>カスタムID</returns>
        private string LoadCustomID()
        {
            // IDをセーブデータから取得
            string id = InternalData.GetCustomId();

            // idの中身がnullもしくは空の文字列("")の場合はisCreateAccountはtrueになる。
            isCreateAccount = string.IsNullOrEmpty(id);

            // idの中身がない場合、文字列を新規作成
            if (isCreateAccount)
            {
                // 文字列を新規作成
                return GenerateCustomID();
            }
            else
            {
                // セーブされた文字列を返す
                return id;
            }
        }

        /// <summary>
        /// カスタムIDを保存
        /// </summary>
        private void SaveCustomID(string playFabId)
        {
            InternalData.SaveCustomID(customId, playFabId);
        }

        /// <summary>
        /// プレイヤー名を保存
        /// </summary>
        private void SavePlayerName()
        {
            InternalData.SavePlayerName(registerPlayerName);
        }

        /// <summary>
        /// プレイヤーレベルを保存
        /// </summary>
        private void SavePlayerLevel()
        {
            InternalData.SavePlayerLevel(0);
        }

        /// <summary>
        /// カスタムIDを生成する
        /// ユニークな文字列をGuidを使用し生成
        /// </summary>
        /// <returns>カスタムID</returns>
        private string GenerateCustomID()
        {
            //Guidの構造体生成
            Guid guid = Guid.NewGuid();

            //書式指定子はNを指定　詳細は「Guid.ToString メソッド」のドキュメント参照
            return guid.ToString("N");
        }

        /// <summary>
        /// アカウントを作成する必要があるかどうか
        /// </summary>
        /// <returns>trueの場合、必要</returns>
        public bool IsCreateAccount()
        {
            // IDをセーブデータから取得
            string id = InternalData.GetCustomId();

            // idの中身がnullもしくは空の文字列("")の場合はisCreateAccountはtrueになる。
            return string.IsNullOrEmpty(id);
        }
    }
}
