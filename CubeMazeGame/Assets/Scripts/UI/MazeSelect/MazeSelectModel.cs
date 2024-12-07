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

        public void GetMazeData(IMazeSelectModelEventDelegate eventDelegate)
        {
            List<MazeData> data = new List<MazeData>();

            data.Add(new MazeData(1, "Stage_2", MazeTerrain.RedBrick));
            data.Add(new MazeData(2, "Stage_3", MazeTerrain.WhiteBrick));

            eventDelegate.OnMazeData(data);
        }
    }
}
