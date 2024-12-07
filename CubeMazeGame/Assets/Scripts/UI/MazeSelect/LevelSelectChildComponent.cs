using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MazeSelect
{
    public interface ILevelSelectChildComponent
    {
        public void OnSelectLevel(int level);
    }

    public class LevelSelectChildComponent : MonoBehaviour
    {
        [SerializeField]
        private Button button = default;

        [SerializeField]
        private Text text = default;

        private MazeSelectView mazeSelectView = default;

        private int levelNumber;
        
        public void Init(MazeSelectView mazeSelectView, int levelNumber)
        {
            this.mazeSelectView = mazeSelectView;
            this.levelNumber = levelNumber;

            this.text.text = levelNumber.ToString();

            button.onClick.AddListener(OnClick);
        }

        private void OnClick()
        {
            mazeSelectView.OnSelectLevel(levelNumber);
        }
    }
}
