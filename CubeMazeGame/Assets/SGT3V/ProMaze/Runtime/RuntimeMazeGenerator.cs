using UnityEngine;

namespace SGT3V.ProMaze.Runtime
{
    public class RuntimeMazeGenerator : MonoBehaviour
    {
        #region Maze Properties
        public Vector2Int MazeSize;
        public float MazeScale;
        public bool RandomRotateFloor;
        public bool RandomRotateCeiling;
        #endregion

        #region Maze Prefabs
        public GameObject[] innerWallPrefabs;
        public GameObject[] outerWallPrefabs;
        public GameObject[] floorPrefabs;
        public GameObject[] ceilingPrefabs;
        public GameObject[] pillarPrefabs;
        public MazeObject[] mazeObjectPrefabs;
        #endregion

        private MazeBuilder mazeBuilder = new MazeBuilder();
        private MazeGenerator mazeGenerator = new MazeGenerator();

        /// <summary>
        /// Generate and build maze with given prefabs. 
        /// </summary>
        public GameObject Generate()
        {
            Cell[,] cells = mazeGenerator.Generate(MazeSize);

            mazeBuilder.InnerWallPrefabs = innerWallPrefabs;
            mazeBuilder.OuterWallPrefabs = outerWallPrefabs;
            mazeBuilder.FloorPrefabs = floorPrefabs;
            mazeBuilder.CeilingPrefabs = ceilingPrefabs;
            mazeBuilder.PillarPrefabs = pillarPrefabs;
            mazeBuilder.MazeObjectPrefabs = mazeObjectPrefabs;
            mazeBuilder.RandomRotateCeilingPieces = RandomRotateCeiling;
            mazeBuilder.RandomRotateFloorPieces = RandomRotateFloor;
            mazeBuilder.MazeScale = MazeScale;
            mazeBuilder.BuildMaze(cells);

            return mazeBuilder.Maze;
        }

        /// <summary>
        /// Clean up the maze from scene.
        /// </summary>
        public void Destroy()
        {
            mazeBuilder.DestroyMaze();
        }
    }
}