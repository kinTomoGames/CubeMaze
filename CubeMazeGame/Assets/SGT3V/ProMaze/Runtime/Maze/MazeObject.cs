using UnityEngine;

namespace SGT3V.ProMaze.Runtime
{
    [System.Serializable]
    public struct MazeObject
    {
        public GameObject prefab;
        public Vector2 cellPosition;
    }
}
