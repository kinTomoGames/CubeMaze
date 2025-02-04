using System;
using Data;
using UnityEngine;

namespace Menu
{
    public class MenuModel : MonoBehaviour
    {
        /// <summary>
        /// 通知データを取得する
        /// </summary>
        /// <param name="callback"></param>
        public void GetNotificationData(Action<bool, NotificationDataList> callback)
        {
            NotificationDataApi.GetNotificationData((isSuccess, dataList) =>
            {
                callback.Invoke(isSuccess, dataList);
            });
        }

        /// <summary>
        /// BGM再生の設定保存
        /// </summary>
        /// <param name="isPlayBgm"></param>
        /// <param name="callback"></param>
        public void SavePlayBgmSetting(bool isPlayBgm, Action<bool> callback)
        {
            PlayBgmSettingApi.SavePlayBgmSetting(isPlayBgm, isSuccess =>
            {
                callback.Invoke(isSuccess);
            });
        }
    }
}
