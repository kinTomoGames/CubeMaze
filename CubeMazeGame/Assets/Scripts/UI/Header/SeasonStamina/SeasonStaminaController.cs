using System;
using System.Collections.Generic;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

namespace SeasonStamina
{
    public interface ISeasonStaminaController
    {
        public void OnCompleteUpdatingSeasonStamina(bool isSuccess);
    }

    public class SeasonStaminaController : MonoBehaviour
    {
        [SerializeField]
        private GameObject stamina1;

        [SerializeField]
        private GameObject stamina2;

        [SerializeField]
        private GameObject stamina3;

        private const string SEASON_STAMINA_KEY = "SeasonStamina";

        private const int SEASON_STAMINA_MAX_COUNT = 3;

        private ISeasonStaminaController seasonStaminaControllerDelegate;

        void Start()
        {
            var stamina = InternalData.GetNowSeasonStamina();

            // シーズンスタミナ画像を更新
            UpdateSeasonStaminaImage(stamina);

            // シーズンスタミナを更新する
            UpdateSeasonStamina();
        }

        public void SetDelegate(ISeasonStaminaController seasonStaminaControllerDelegate)
        {
            this.seasonStaminaControllerDelegate = seasonStaminaControllerDelegate;
        }

        /// <summary>
        /// シーズンスタミナ画像の更新
        /// </summary>
        /// <param name="stamina"></param>
        private void UpdateSeasonStaminaImage(int stamina)
        {
            switch (stamina)
            {
                case 1:
                    stamina1.SetActive(true);
                    stamina2.SetActive(false);
                    stamina3.SetActive(false);
                    break;
                case 2:
                    stamina1.SetActive(true);
                    stamina2.SetActive(true);
                    stamina3.SetActive(false);
                    break;
                case 3:
                    stamina1.SetActive(true);
                    stamina2.SetActive(true);
                    stamina3.SetActive(true);
                    break;
                default:
                    stamina1.SetActive(false);
                    stamina2.SetActive(false);
                    stamina3.SetActive(false);
                    break;
            }
        }

        /// <summary>
        /// シーズンスタミナを更新する
        /// </summary>
        private void UpdateSeasonStamina()
        {
            // 現在のサーバー時間を取得する
            GetServerNowTime((isSuccess, nowTime) =>
            {
                if (!isSuccess)
                {
                    // エラー時
                    seasonStaminaControllerDelegate.OnCompleteUpdatingSeasonStamina(false);
                    return;
                }
                // 保存しておいた最新の時間を取得する
                DateTime? newTime = InternalData.GetNewTime();

                if (newTime == null)
                {
                    // 時間が保存されていない場合、現在日時を保存する
                    InternalData.SaveNewTime(nowTime);

                    seasonStaminaControllerDelegate.OnCompleteUpdatingSeasonStamina(true);
                    return;
                }

                if (nowTime.Date > newTime.Value.Date)
                {
                    // 日時が変更されている場合、シーズンスタミナを上限まで回復させる
                    UpdateMaxSeasonStamina(nowTime);
                    return;
                }

                // 日時が変更されていない場合、現在日時を保存しておく
                InternalData.SaveNewTime(nowTime);

                seasonStaminaControllerDelegate.OnCompleteUpdatingSeasonStamina(true);
            });
        }

        /// <summary>
        /// サーバーの現在時間を取得する
        /// </summary>
        /// <param name="callback"></param>
        private void GetServerNowTime(Action<bool, DateTime> callback)
        {
            PlayFabClientAPI.GetTime(new GetTimeRequest(), result =>
            {
                Debug.Log("Success GetServerNowTime");
                var nowUtcTime = result.Time;
                var nowJstTime = nowUtcTime.AddHours(9);

                callback.Invoke(true, nowJstTime);
            },
            error =>
            {
                // エラー時
                Debug.LogError("Failed GetServerNowTime statusCode:" + error.HttpCode + " errorMessage:" + error.GenerateErrorReport());
                callback.Invoke(false, new DateTime());
            });
        }

        /// <summary>
        /// シーズンスタミナを最大まで更新する
        /// </summary>
        private void UpdateMaxSeasonStamina(DateTime nowTime)
        {
            var request = new GetUserDataRequest
            {
                PlayFabId = InternalData.GetPlayFabId(),
                Keys = new List<string> { "SeasonStamina" } // シーズンスタミナを指定
            };

            PlayFabClientAPI.GetUserData(request, result =>
            {
                Debug.Log("Success UpdateMaxSeasonStamina");

                int seasonStamina = 0;
                if (result.Data != null && result.Data.ContainsKey("SeasonStamina"))
                {
                    // シーズンスタミナを取得する
                    seasonStamina = int.Parse(result.Data["SeasonStamina"].Value);
                }

                if (seasonStamina < SEASON_STAMINA_MAX_COUNT)
                {
                    // シーズンスタミナが最大値より少ない場合、最大値まで回復する
                    SaveMaxSeasonStamina(nowTime);
                }
                else
                {
                    // 既にシーズンスタミナが最大値の場合
                    // 現在日時を保存しておく
                    InternalData.SaveNewTime(nowTime);

                    seasonStaminaControllerDelegate.OnCompleteUpdatingSeasonStamina(true);
                }
            }, error =>
            {
                // エラー時
                Debug.LogError("Failed UpdateMaxSeasonStamina statusCode:" + error.HttpCode + " errorMessage:" + error.GenerateErrorReport());
                seasonStaminaControllerDelegate.OnCompleteUpdatingSeasonStamina(false);
            });
        }

        /// <summary>
        /// シーズンスタミナを最大まで回復させる
        /// </summary>
        private void SaveMaxSeasonStamina(DateTime nowTime)
        {
            var request = new UpdateUserDataRequest()
            {
                Data = new Dictionary<string, string>
            {
                { SEASON_STAMINA_KEY, SEASON_STAMINA_MAX_COUNT.ToString() }
                },
                Permission = UserDataPermission.Public
            };

            PlayFabClientAPI.UpdateUserData(request, result =>
            {
                Debug.Log("Success SaveMaxSeasonStamina");
                // シーズンスタミナ画像の更新
                UpdateSeasonStaminaImage(SEASON_STAMINA_MAX_COUNT);

                // スタミナを保存しておく
                InternalData.SaveNowSeasonStamina(SEASON_STAMINA_MAX_COUNT);

                // 現在日時を保存しておく
                InternalData.SaveNewTime(nowTime);

                seasonStaminaControllerDelegate.OnCompleteUpdatingSeasonStamina(true);
            }, error =>
            {
                // エラー時
                Debug.LogError("Failed SaveMaxSeasonStamina statusCode:" + error.HttpCode + " errorMessage:" + error.GenerateErrorReport());
                seasonStaminaControllerDelegate.OnCompleteUpdatingSeasonStamina(false);
            });
        }
    }
}
