using System;
using System.IO;
using UnityEngine;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace SGT3V.ProMaze.Runtime
{
    public static class MazeUtils
    {
        public const string WallContainer = "WallContainer";
        public const string PillarContainer = "PillarContainer";
        public const string FloorContainer = "FloorContainer";
        public const string CeilingContainer = "CeilingContainer";
        public const string ObjectsContainer = "ObjectsContainer";

        #region Create / Destroy Maze Prefab Containers
        public static Transform CreateContainer(string containerName, Transform transform)
        {
            DestroyContainer(containerName, transform);
            Transform container = new GameObject(containerName).transform;
            container.parent = transform;
            return container;
        }

        public static void DestroyContainers(Transform transform)
        {
            DestroyContainer(WallContainer, transform);
            DestroyContainer(PillarContainer, transform);
            DestroyContainer(FloorContainer, transform);
            DestroyContainer(CeilingContainer, transform);
            DestroyContainer(ObjectsContainer, transform);
        }

        private static void DestroyContainer(string containerName, Transform transform)
        {
            Transform container = transform.Find(containerName);

            if (container != null)
            {
                UnityEngine.Object.DestroyImmediate(container.gameObject);
            }
        }
        #endregion

        public static void IterateCells(Vector2Int size, Action<int, int> action, int extraStep = 0)
        {
            for (int i = 0; i < size.x + extraStep; i++)
            {
                for (int j = 0; j < size.y + extraStep; j++)
                {
                    action.Invoke(i, j);
                }
            }
        }

        public static GameObject InstantiateRandom(GameObject[] array, Transform container, Vector3 position, Quaternion rotation, float scale)
        {
            GameObject instance = new GameObject();
#if UNITY_EDITOR
            instance = PrefabUtility.InstantiatePrefab(array[UnityEngine.Random.Range(0, array.Length)], container) as GameObject;
#endif
            instance.transform.localRotation = rotation;
            instance.transform.localPosition = position;
            instance.transform.localScale = Vector3.one * scale;
            return instance;
        }

        public static GameObject[] GetMazeParts(string levelPrefix, MazePartType type)
        {
            List<GameObject> prefabs = new List<GameObject>();
            DirectoryInfo prefabDirectory = new DirectoryInfo(Application.dataPath);

            string searchParameter = levelPrefix + "?*.prefab";
            var files = prefabDirectory.GetFiles(searchParameter, SearchOption.AllDirectories);

            foreach (var file in files)
            {
                string relativePath = file.FullName.Substring(file.FullName.IndexOf("Assets"));

                #if UNITY_EDITOR
                GameObject prefab = AssetDatabase.LoadAssetAtPath(relativePath, typeof(GameObject)) as GameObject;

                if (prefab)
                {
                    MazePart component = prefab.GetComponent<MazePart>();

                    if (component && (component.type & type) > 0)
                    {
                        prefabs.Add(prefab);
                    }
                }
                #endif
            }

            return prefabs.ToArray();
        }
    }
}
