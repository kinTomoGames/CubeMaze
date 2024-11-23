using SGT3V.ProMaze.Runtime;
using UnityEngine;
using System.Collections;

namespace SGT3V.ProMaze.Examples
{
    [RequireComponent(typeof(RuntimeMazeGenerator))]
    public class BallGameExample: MonoBehaviour
    {
        [SerializeField] private Animator winText;

        private RuntimeMazeGenerator mazeGenerator;

        private void Start()
        {
            mazeGenerator = GetComponent<RuntimeMazeGenerator>();
            mazeGenerator.Generate();
        }

        public void NextLevel()
        {
            winText.Play("YouWin");
            StartCoroutine(NextLevelAsync());
        }

        private IEnumerator NextLevelAsync()
        {
            yield return new WaitForSeconds(2);

            mazeGenerator.Destroy();
            mazeGenerator.Generate();
        }
    }
}