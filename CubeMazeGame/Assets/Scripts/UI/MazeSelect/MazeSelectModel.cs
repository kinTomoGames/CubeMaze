using System.Collections;
using System.Collections.Generic;
using Data;
using UnityEngine;

namespace MazeSelect
{
    public interface IMazeSelectModelEventDelegate
    {
        public void OnMazeData(List<MazeData> mazeData);
    }

    public class MazeSelectModel
    {
        private IMazeSelectModelEventDelegate eventDelegate;

        /// <summary>
        /// 迷路データを取得する
        /// </summary>
        /// <param name="eventDelegate">コールバック</param>
        public void GetMazeData(IMazeSelectModelEventDelegate eventDelegate)
        {
            this.eventDelegate = eventDelegate;

            MazeDataManager.LoadData(OnLoadData);
        }

        /// <summary>
        /// 迷路データを取得した後のコールバック
        /// </summary>
        /// <param name="data">迷路データリスト</param>
        private void OnLoadData(List<MazeData> data)
        {
            eventDelegate.OnMazeData(data);
        }

        /// <summary>
        /// 使用キャラクターを取得する
        /// </summary>
        /// <returns></returns>
        public string GetUseCharacter()
        {
            return InternalData.GetUseCharacter();
        }
    }
}
