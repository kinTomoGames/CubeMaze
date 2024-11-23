using UnityEngine;

namespace SGT3V.ProMaze.Examples
{
    public class Exit : MonoBehaviour
    {
        private BallGameExample game;

        private void Start()
        {
            game = FindObjectOfType<BallGameExample>();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.collider.CompareTag("Player"))
            {
                game.NextLevel();
            }
        }
    }
}
