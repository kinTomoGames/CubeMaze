using System.Collections.Generic;
using PlayFab.ClientModels;
using PlayFab;
using UnityEngine;
using System;
using UnityEngine.Events;
using MasterData;
using Data;
using API;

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

            PlayFabSettings.TitleId = Debug.isDebugBuild ? "56BCD" : "C4DA2";

            customId = LoadCustomID();

            GetPlayerCombinedInfoRequestParams param = new GetPlayerCombinedInfoRequestParams()
            {
                GetUserData = true,
                GetTitleData = true
            };

            var request = new LoginWithCustomIDRequest { CustomId = customId, CreateAccount = isCreateAccount, InfoRequestParameters = param };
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

            // マスターデータをセットする
            MasterDataManager.instance.SetMasterData(result);

            // AdMob設定
            SetAdMobIdSetting(result);

            if (result.NewlyCreated)
            {
                // アカウント新規作成できたらIDを保存
                Debug.Log("Create Success");
                SaveCustomID();
                SavePlayFabId(result.PlayFabId);

                // プレイヤー名を設定する
                SetPlayerName();
            }
            else
            {
                Debug.Log("Login Success");

                var userData = result.InfoResultPayload.UserData;
                var titleData = result.InfoResultPayload.TitleData;

                // 各データを保存しておく
                if (userData.TryGetValue("Name", out UserDataRecord name))
                {
                    SavePlayerName(name.Value);
                }
                if (userData.TryGetValue("Level", out UserDataRecord level))
                {
                    SavePlayerLevel(int.Parse(level.Value));
                }
                if (userData.TryGetValue("Exp", out UserDataRecord exp))
                {
                    SavePlayerExp(int.Parse(exp.Value));
                }
                if (userData.TryGetValue("UseCharacter", out UserDataRecord useCharacter))
                {
                    SaveUseCharacter(useCharacter.Value);
                }
                if (userData.TryGetValue("SeasonStamina", out UserDataRecord seasonStamina))
                {
                    SaveNowSeasonStamina(int.Parse(seasonStamina.Value));
                }
                if (userData.TryGetValue("IsBgmPlay", out UserDataRecord isBgmPlay))
                {
                    SaveIsBgmPlay(bool.Parse(isBgmPlay.Value));
                }
                // 迷路のクリアレベルを保存
                SaveMazeClearLevel(userData);
                // 迷路のクリア回数を保存
                SaveMazeClearCount(titleData, userData);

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
        /// AdMobのID設定
        /// </summary>
        /// <param name="result"></param>
        private void SetAdMobIdSetting(LoginResult result)
        {
#if UNITY_EDITOR
            SaveAdMobBannerId("ca-app-pub-3940256099942544/6300978111");
            SaveAdMobRewardId("ca-app-pub-3940256099942544/5224354917");
            SaveAdMobInterstitialId("ca-app-pub-3940256099942544/1033173712");
#elif UNITY_ANDROID
            if (result.InfoResultPayload.TitleData.TryGetValue("AndroidBannerUnitId", out string androidBannerUnitId))
            {
                SaveAdMobBannerId(Debug.isDebugBuild ? "ca-app-pub-3940256099942544/6300978111" : androidBannerUnitId);
            } else
            {
                SaveAdMobBannerId("ca-app-pub-3940256099942544/6300978111");
            }
            if (result.InfoResultPayload.TitleData.TryGetValue("AndroidRewardUnitId", out string androidRewardUnitId))
            {
                SaveAdMobRewardId(Debug.isDebugBuild ? "ca-app-pub-3940256099942544/5224354917" : androidRewardUnitId);
            }
            else
            {
                SaveAdMobRewardId("ca-app-pub-3940256099942544/5224354917");
            }
            if (result.InfoResultPayload.TitleData.TryGetValue("AndroidInterstitialUnitId", out string AndroidInterstitialUnitId))
            {
                SaveAdMobInterstitialId(Debug.isDebugBuild ? "ca-app-pub-3940256099942544/1033173712" : AndroidInterstitialUnitId);
            }
            else
            {
                SaveAdMobInterstitialId("ca-app-pub-3940256099942544/1033173712");
            }
#elif UNITY_IPHONE
            if (result.InfoResultPayload.TitleData.TryGetValue("iOSBannerUnitId", out string iOSBannerUnitId))
            {
                SaveAdMobBannerId(Debug.isDebugBuild ? "ca-app-pub-3940256099942544/2934735716" : iOSBannerUnitId);
            }
            else
            {
                SaveAdMobBannerId("ca-app-pub-3940256099942544/2934735716");
            }
            if (result.InfoResultPayload.TitleData.TryGetValue("iOSRewardUnitId", out string iOSRewardUnitId))
            {
                SaveAdMobRewardId(Debug.isDebugBuild ? "ca-app-pub-3940256099942544/1712485313" : iOSRewardUnitId);
            }
            else
            {
                SaveAdMobRewardId("ca-app-pub-3940256099942544/1712485313");
            }
            if (result.InfoResultPayload.TitleData.TryGetValue("iOSInterstitialUnitId", out string iOSInterstitialUnitId))
            {
                SaveAdMobInterstitialId(Debug.isDebugBuild ? "ca-app-pub-3940256099942544/4411468910" : iOSInterstitialUnitId);
            }
            else
            {
                SaveAdMobInterstitialId("ca-app-pub-3940256099942544/4411468910");
            }
#endif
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
                { "Level", "1" },
                { "Exp" , "0" },
                { "UseCharacter", "Gray" },
                { "SeasonStamina", "3" },
                { "IsBgmPlay", "true" }
                },
                Permission = UserDataPermission.Public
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
            // 各情報の初期値をアプリ内に保存
            SavePlayerName(registerPlayerName);
            SavePlayerLevel(1);
            SavePlayerExp(0);
            SaveUseCharacter("Gray");
            SaveNowSeasonStamina(3);
            SaveIsBgmPlay(true);

            var request = new UpdateUserTitleDisplayNameRequest
            {
                DisplayName = registerPlayerName
            };

            PlayFabClientAPI.UpdateUserTitleDisplayName(request, OnSuccessSetDisplayPlayerName, OnErrorSetDisplayPlayerName);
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
        /// 名前登録成功時
        /// </summary>
        /// <param name="result"></param>
        private void OnSuccessSetDisplayPlayerName(UpdateUserTitleDisplayNameResult result)
        {
            // デフォルトのグレイキャラクターを登録
            CharacterApi.RegisterCharacter("Main", "Gray_Character", isSuccess =>
            {
                if (!isSuccess)
                {
                    // エラー時
                    callback.Invoke(false);
                    return;
                }
                // デフォルトのブラックキャラクターを登録
                CharacterApi.RegisterCharacter("Main", "Black_Character", isSuccess =>
                {
                    callback.Invoke(isSuccess);
                });
            });
        }

        /// <summary>
        /// 名前登録失敗時
        /// </summary>
        /// <param name="error"></param>
        private void OnErrorSetDisplayPlayerName(PlayFabError error)
        {
            Debug.LogError("Error SetDisplayPlayerName Statas Code:" + error.Error);
            Debug.LogError("Error SetDisplayPlayerName:" + error.GenerateErrorReport());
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
        private void SaveCustomID()
        {
            InternalData.SaveCustomID(customId);
        }

        /// <summary>
        /// PlayFabIDを保存
        /// </summary>
        /// <param name="playFabId"></param>
        private void SavePlayFabId(string playFabId)
        {
            InternalData.SavePlayFabId(playFabId);
        }

        /// <summary>
        /// プレイヤー名を保存
        /// </summary>
        private void SavePlayerName(string name)
        {
            InternalData.SavePlayerName(name);
        }

        /// <summary>
        /// プレイヤーレベルを保存
        /// </summary>
        private void SavePlayerLevel(int level)
        {
            InternalData.SavePlayerLevel(level);
        }

        /// <summary>
        /// プレイヤー経験値を保存
        /// </summary>
        /// <param name="exp"></param>
        private void SavePlayerExp(int exp)
        {
            InternalData.SavePlayerExp(exp);
        }

        /// <summary>
        /// 使用キャラを保存
        /// </summary>
        private void SaveUseCharacter(string characterName)
        {
            InternalData.SaveUseCharacterName(characterName);
        }

        /// <summary>
        /// シーズンスタミナを保存
        /// </summary>
        /// <param name="stamina"></param>
        private void SaveNowSeasonStamina(int stamina)
        {
            InternalData.SaveNowSeasonStamina(stamina);
        }

        /// <summary>
        /// BGM再生情報を保存
        /// </summary>
        /// <param name="stamina"></param>
        private void SaveIsBgmPlay(bool isBgmPlay)
        {
            InternalData.SaveIsBgmPlay(isBgmPlay);
        }

        /// <summary>
        /// 広告バナーIDを保存
        /// </summary>
        /// <param name="stamina"></param>
        private void SaveAdMobBannerId(string bannerId)
        {
            InternalData.SaveAdMobBannerId(bannerId);
        }

        /// <summary>
        /// 広告リワードIDを保存
        /// </summary>
        /// <param name="stamina"></param>
        private void SaveAdMobRewardId(string rewardId)
        {
            InternalData.SaveAdMobRewardId(rewardId);
        }

        /// <summary>
        /// 広告インタースティシャルIDを保存
        /// </summary>
        /// <param name="stamina"></param>
        private void SaveAdMobInterstitialId(string interstitialId)
        {
            InternalData.SaveAdMobInterstitialId(interstitialId);
        }

        /// <summary>
        /// 迷路のクリアレベルを保存
        /// </summary>
        /// <param name="userData"></param>
        private void SaveMazeClearLevel(Dictionary<string, UserDataRecord> userData)
        {
            foreach (MazeTerrain terrain in Enum.GetValues(typeof(MazeTerrain)))
            {
                var key = string.Format("{0}_ClearLevel", terrain.ToString());

                var clearLevel = 0;
                // 成功時
                if (userData != null && userData.TryGetValue(key, out UserDataRecord clearLevelValue))
                {
                    // クリアレベルがある場合
                    clearLevel = int.Parse(clearLevelValue.Value);
                }

                InternalData.SaveMazeClearLevel(terrain, clearLevel);
            }
        }

        /// <summary>
        /// 迷路のクリア回数を保存
        /// </summary>
        /// <param name="titleData"></param>
        /// <param name="userData"></param>
        private void SaveMazeClearCount(Dictionary<string, string> titleData, Dictionary<string, UserDataRecord> userData)
        {
            var mazeResultData = titleData["MazeData"];
            // エスケープ文字を正常なJSONに変換
            string decodedMazeJsonString = mazeResultData.Replace("\\\"", "\"");

            // JSON配列をラップしてパース
            var mazeDataList = JsonUtility.FromJson<MazeDataForJsonList>(decodedMazeJsonString);

            foreach (var mazeData in mazeDataList.MazeData)
            {
                MazeTerrain terrain;
                switch(mazeData.terrain)
                {
                    case "Red_Brick":
                        terrain = MazeTerrain.RedBrick;
                        break;
                    case "White_Brick":
                        terrain = MazeTerrain.WhiteBrick;
                        break;
                    case "Grass":
                        terrain = MazeTerrain.Grass;
                        break;
                    case "Season":
                        terrain = MazeTerrain.Season;
                        break;
                    default:
                        return;
                }

                var level = mazeData.level_number;
                var key = string.Format("{0}_{1}_ClearLevelCount", terrain.ToString(), level);
                
                if (userData != null && userData.TryGetValue(key, out UserDataRecord clearLevelCount))
                {
                    // クリア回数がある場合
                    var count = int.Parse(clearLevelCount.Value);
                    // クリア回数を保存する
                    InternalData.SaveMazeLevelClearCount(terrain, level, count);
                }
            }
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
