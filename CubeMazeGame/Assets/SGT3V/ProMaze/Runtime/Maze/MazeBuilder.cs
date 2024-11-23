using UnityEngine;
using UnityEditor;

namespace SGT3V.ProMaze.Runtime
{
    [ExecuteInEditMode]
    public class MazeBuilder
    {
        public GameObject[] OuterWallPrefabs { get; set; }
        public GameObject[] InnerWallPrefabs { get; set; }
        public GameObject[] FloorPrefabs { get; set; }
        public GameObject[] PillarPrefabs { get; set; }
        public GameObject[] CeilingPrefabs { get; set; }

        public float MazeScale { get; set; }

        public bool RandomRotateFloorPieces { get; set; }
        public bool RandomRotateCeilingPieces { get; set; }

        public MazeObject[] MazeObjectPrefabs { get; set; }

        private Transform wallContainer;
        private Transform floorContainer;
        private Transform pillarContainer;
        private Transform ceilingContainer;
        private Transform objectsContainer;

        public GameObject Maze;

        public void BuildMaze(Cell[,] cells)
        {
            CreateContainers();
            SpawnComponents(cells);
        }

        public void DestroyMaze()
        {
            if (Maze == null)
            {
                Maze = GameObject.Find("[Maze Container]");
            }

            if (Maze == null)
            {
                Debug.LogWarning("[Maze Container] not found.");
            }
            else
            {
                Object.DestroyImmediate(Maze);
            }
        }

        private void CreateContainers()
        {
            if(Maze == null)
            {
                Maze = GameObject.Find("[Maze Container]") ?? new GameObject("[Maze Container]");
            }

            MazeUtils.DestroyContainers(Maze.transform);

            wallContainer = MazeUtils.CreateContainer(MazeUtils.WallContainer, Maze.transform);
            floorContainer = MazeUtils.CreateContainer(MazeUtils.FloorContainer, Maze.transform);
            ceilingContainer = MazeUtils.CreateContainer(MazeUtils.CeilingContainer, Maze.transform);
            pillarContainer = MazeUtils.CreateContainer(MazeUtils.PillarContainer, Maze.transform);
            objectsContainer = MazeUtils.CreateContainer(MazeUtils.ObjectsContainer, Maze.transform);
        }

        private void SpawnComponents(Cell[,] cells)
        {
            float halfSize = MazeScale / 2;
            Vector2Int size = new Vector2Int(cells.GetLength(0), cells.GetLength(1));

            MazeUtils.IterateCells(size, (i, j) =>
            {
                WallState state = cells[i, j].State;

                if (j == 0)
                {
                    MazeUtils.InstantiateRandom((j == 0) ? OuterWallPrefabs : InnerWallPrefabs, wallContainer, new Vector3(i * MazeScale + halfSize, 0, j * MazeScale), Quaternion.Euler(0, 90, 0), MazeScale);
                }
                if (i == 0)
                {
                    MazeUtils.InstantiateRandom((i == 0) ? OuterWallPrefabs : InnerWallPrefabs, wallContainer, new Vector3(i * MazeScale, 0, j * MazeScale + halfSize), Quaternion.identity, MazeScale);
                }
                if ((state & WallState.N) > 0)
                {
                    MazeUtils.InstantiateRandom((j == size.y - 1) ? OuterWallPrefabs : InnerWallPrefabs, wallContainer, new Vector3(i * MazeScale + halfSize, 0, j * MazeScale + MazeScale), Quaternion.Euler(0, 90, 0), MazeScale);
                }
                if ((state & WallState.E) > 0)
                {
                    MazeUtils.InstantiateRandom((i == size.x - 1) ? OuterWallPrefabs : InnerWallPrefabs, wallContainer, new Vector3(i * MazeScale + MazeScale, 0, j * MazeScale + halfSize), Quaternion.identity, MazeScale);
                }
            });

            if(PillarPrefabs.Length > 0)
            {
                MazeUtils.IterateCells(size, (i, j) =>
                {
                    MazeUtils.InstantiateRandom(PillarPrefabs, pillarContainer, new Vector3(i * MazeScale, 0, j * MazeScale), Quaternion.identity, MazeScale);
                }, 1);
            }

            if (FloorPrefabs.Length > 0)
            {
                MazeUtils.IterateCells(size, (i, j) =>
                {
                    Quaternion rotation = RandomRotateFloorPieces ? Quaternion.Euler(0, 90 * Random.Range(0, 4), 0) : Quaternion.identity;
                    MazeUtils.InstantiateRandom(FloorPrefabs, floorContainer, new Vector3(i * MazeScale + halfSize, 0, j * MazeScale + halfSize), rotation, MazeScale);
                });
            }

            if (CeilingPrefabs.Length > 0)
            {
                MazeUtils.IterateCells(size, (i, j) =>
                {
                    Quaternion rotation = RandomRotateCeilingPieces ? Quaternion.Euler(0, 90 * Random.Range(0, 4), 0) : Quaternion.identity;
                    MazeUtils.InstantiateRandom(CeilingPrefabs, ceilingContainer, new Vector3(i * MazeScale + halfSize, MazeScale, j * MazeScale + halfSize), rotation, MazeScale);
                });
            }

            if(MazeObjectPrefabs.Length > 0)
            {
                foreach (var item in MazeObjectPrefabs)
                {
                    GameObject instance = new GameObject();
#if UNITY_EDITOR
                    instance = PrefabUtility.InstantiatePrefab(item.prefab, objectsContainer) as GameObject;
#endif
                    instance.transform.localPosition = new Vector3(item.cellPosition.x * MazeScale + halfSize, 0, item.cellPosition.y * MazeScale + halfSize);
                }
            }
        }
    }
}
