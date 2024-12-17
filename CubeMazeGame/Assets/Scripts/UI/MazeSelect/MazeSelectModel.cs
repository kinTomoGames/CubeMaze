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

        public void GetMazeData(IMazeSelectModelEventDelegate eventDelegate)
        {
            this.eventDelegate = eventDelegate;

            MazeDataManager.LoadData(OnLoadData);
        }

        private void OnLoadData(List<MazeData> data)
        {
            eventDelegate.OnMazeData(data);
        }
    }
}
