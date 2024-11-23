using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using SGT3V.ProMaze.Runtime;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace SGT3V.ProMaze.Editor
{
    public class MazeGeneratorWindow : EditorWindow
    {
        private static bool Initialized = false;
        private static bool AssetsLoaded = false;

        private Vector2Int size;
        private float scale;
        private bool rotateCeil;
        private bool rotateFloor;
        private string prefabPrefix;

        private MazeBuilder mazeBuilder;
        private MazeGenerator mazeGenerator;

        private Texture2D bannerTexture;
        private Color32 bannerColorLeft = new Color32(2, 69, 140, 255);
        private Color32 bannerColorRight = new Color32(128, 3, 177, 255);

        private Vector2 scrollPosition;
        private bool prefabFoldoutOpen;

        #region Prefab Arrays
        [SerializeField] private GameObject[] OuterWallPrefabs;
        [SerializeField] private GameObject[] InnerWallPrefabs;
        [SerializeField] private GameObject[] PillarPrefabs;
        [SerializeField] private GameObject[] FloorPrefabs;
        [SerializeField] private GameObject[] CeilingPrefabs;
        
        [SerializeField] private MazeObject[] MazeObjectPrefabs = new MazeObject[0];
        #endregion

        [MenuItem("ProMaze/Maze Generator")]
        private static void ShowWindowMenu()
        {
            ShowWindow();
        }

        public static void ShowWindow()
        {
            MazeGeneratorWindow window = GetWindow(typeof(MazeGeneratorWindow)) as MazeGeneratorWindow;
            window.titleContent = new GUIContent("ProMaze v1.0");
            window.minSize = new Vector2(370, 352);
            window.ShowUtility();

            Initialized = true;
            AssetsLoaded = false;
        }

        private void OnGUI()
        {
            if (!Initialized)
            {
                Initialized = true;
            }

            if (!AssetsLoaded) LoadAssets();

            Vertical(() => {
                Horizontal((Rect rect) =>
                {
                    DrawBanner(rect);
                });

                Vertical(() => {
                    scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

                    DrawUI();

                    EditorGUILayout.EndScrollView();
                });
            });
        }

        private void LoadAssets()
        {
            // Load saved values
            size = new Vector2Int(EditorPrefs.GetInt("ProMaze.SizeX", 3), EditorPrefs.GetInt("ProMaze.SizeY", 3));
            scale = EditorPrefs.GetFloat("ProMaze.Scale", 3);
            rotateCeil = EditorPrefs.GetBool("ProMaze.RotateCeil", false);
            rotateFloor = EditorPrefs.GetBool("ProMaze.RotateFloor", false);
            prefabPrefix = EditorPrefs.GetString("ProMaze.PrefabPrefix", "pm_basic");

            // Load banner texture
            string[] stuff = AssetDatabase.FindAssets("ProMazeBanner", null);
            string bannerPath = AssetDatabase.GUIDToAssetPath(stuff[0]);
            bannerTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(bannerPath);

            // Load maze prefabs
            LoadMazePrefabs();

            mazeGenerator = new MazeGenerator();
            mazeBuilder = new MazeBuilder();

            AssetsLoaded = true;
        }

        private void LoadMazePrefabs()
        {
            OuterWallPrefabs        = MazeUtils.GetMazeParts(prefabPrefix, MazePartType.OuterWall);
            InnerWallPrefabs        = MazeUtils.GetMazeParts(prefabPrefix, MazePartType.InnerWall);
            PillarPrefabs           = MazeUtils.GetMazeParts(prefabPrefix, MazePartType.Pillar);
            FloorPrefabs            = MazeUtils.GetMazeParts(prefabPrefix, MazePartType.Floor);
            CeilingPrefabs          = MazeUtils.GetMazeParts(prefabPrefix, MazePartType.Ceiling);
        }

        private void DrawUI()
        {
            Vertical(() =>
            {
                DrawOptions();
            }, true);

            Vertical(() =>
            {
                DrawPrefabsFields();
            }, true);

            Vertical(() =>
            {
                DrawObjectField();
            }, true);
        }

        private void DrawBanner(Rect rect)
        {
            rect.width = rect.width / 2;
            Rect leftRect = rect;

            rect.x += rect.width;
            Rect rightRect = rect;

            EditorGUI.DrawRect(leftRect, bannerColorLeft);
            EditorGUI.DrawRect(rightRect, bannerColorRight);
            GUILayout.FlexibleSpace();

            rect = GUILayoutUtility.GetRect(235, 45);
            EditorGUI.DrawPreviewTexture(rect, bannerTexture);
            GUILayout.FlexibleSpace();
        }

        private void DrawOptions()
        {
            Horizontal(() =>
            {
                Vector2Int temp = size;

                EditorGUILayout.LabelField("Maze Cell Count", GUILayout.Width(120), GUILayout.Height(20));
                EditorGUILayout.LabelField("X", GUILayout.Width(45));
                size.x = EditorGUILayout.IntField(size.x);
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Z", GUILayout.Width(45));
                size.y = EditorGUILayout.IntField(size.y);

                // Save values if they are changed
                if (temp != size)
                {
                    EditorPrefs.SetInt("ProMaze.SizeX", size.x);
                    EditorPrefs.SetInt("ProMaze.SizeY", size.y);
                }
            });

            Horizontal(() =>
            {
                float temp = scale;

                EditorGUILayout.LabelField("Maze Scale", GUILayout.Width(120));
                scale = EditorGUILayout.FloatField(scale);

                if(temp != scale)
                {
                    EditorPrefs.SetFloat("ProMaze.Scale", scale);
                }
            });

            Horizontal(() =>
            {
                bool temp = rotateFloor;

                EditorGUILayout.LabelField("Random Rotate", GUILayout.Width(120), GUILayout.Height(20));
                
                EditorGUILayout.LabelField("Floor", GUILayout.Width(45));
                rotateFloor = EditorGUILayout.Toggle(rotateFloor);

                if (temp != rotateFloor)
                {
                    EditorPrefs.SetBool("ProMaze.RotateFloor", rotateFloor);
                }

                EditorGUILayout.Space();

                bool temp1 = rotateCeil;

                EditorGUILayout.LabelField("Ceiling", GUILayout.Width(45));
                rotateCeil = EditorGUILayout.Toggle(rotateCeil);

                if (temp1 != rotateCeil)
                {
                    EditorPrefs.SetBool("ProMaze.RotateCeil", rotateCeil);
                }
            });

            if (GUILayout.Button("Generate Maze"))
            {
                Cell[,] cells = mazeGenerator.Generate(size);

                mazeBuilder.InnerWallPrefabs = InnerWallPrefabs;
                mazeBuilder.OuterWallPrefabs = OuterWallPrefabs;
                mazeBuilder.FloorPrefabs = FloorPrefabs;
                mazeBuilder.CeilingPrefabs = CeilingPrefabs;
                mazeBuilder.PillarPrefabs = PillarPrefabs;
                mazeBuilder.MazeObjectPrefabs = MazeObjectPrefabs;
                mazeBuilder.RandomRotateCeilingPieces = rotateCeil;
                mazeBuilder.RandomRotateFloorPieces = rotateFloor;
                mazeBuilder.MazeScale = scale;
                mazeBuilder.BuildMaze(cells);

                EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            }

            if (GUILayout.Button("Clean Maze"))
            {
                mazeBuilder.DestroyMaze();
            }

            if (GUILayout.Button("Save as Prefab"))
            {
                string name = Guid.NewGuid().ToString().Substring(0, 5);

                if (!Directory.Exists(Application.dataPath + "/ProMaze/Resources"))
                {
                    Directory.CreateDirectory(Application.dataPath + "/ProMaze/Resources");
                }

                GameObject maze = PrefabUtility.SaveAsPrefabAssetAndConnect(mazeBuilder.Maze, "Assets/ProMaze/Resources/Maze-" + name + ".prefab", InteractionMode.UserAction);
                Selection.activeObject = maze;
            }
        }

        private void DrawPrefabsFields()
        {
            EditorGUILayout.HelpBox("Here you can load all the prefabs with given name prefix. Each maze prefabs must have a 'MazePart' component and it's type assigned.", MessageType.Info, true);

            Horizontal(() =>
            {
                string temp = prefabPrefix;

                EditorGUILayout.LabelField("Maze Prefab Prefix", GUILayout.Width(120));
                prefabPrefix = EditorGUILayout.TextField(prefabPrefix);

                if(temp != prefabPrefix)
                {
                    EditorPrefs.SetString("ProMaze.PrefabPrefix", prefabPrefix);
                }
            });

            if (GUILayout.Button("Load Prefabs With Given Prefix"))
            {
                LoadMazePrefabs();
            }

            prefabFoldoutOpen = EditorGUILayout.Foldout(prefabFoldoutOpen, "Maze Prefabs", true);
            if (prefabFoldoutOpen)
            {
                EditorGUI.indentLevel++;
                ObjectArrayField("OuterWallPrefabs");
                ObjectArrayField("InnerWallPrefabs");
                ObjectArrayField("PillarPrefabs");
                ObjectArrayField("FloorPrefabs");
                ObjectArrayField("CeilingPrefabs");
                EditorGUI.indentLevel--;
            }
        }

        private void DrawObjectField()
        {
            EditorGUILayout.HelpBox("Here you can spawn certain prefabs into your maze cell at the given position.", MessageType.Info, true);
            ObjectArrayField("MazeObjectPrefabs");
        }

        #region Editor Window Helpers
        private Rect Vertical(Action content, bool isBox = false, GUIStyle style = null)
        {
            Rect rect = EditorGUILayout.BeginVertical(isBox ? "Box" : style ?? GUIStyle.none);
            if (content != null) content.Invoke();
            EditorGUILayout.EndVertical();
            return rect;
        }

        private Rect Vertical(Action<Rect> content, bool isBox = false, GUIStyle style = null)
        {
            Rect rect = EditorGUILayout.BeginVertical(isBox ? "Box" : style ?? GUIStyle.none);
            if(content != null) content.Invoke(rect);
            EditorGUILayout.EndVertical();
            return rect;
        }

        private Rect Horizontal(Action content, bool isBox = false, GUIStyle style = null)
        {
            Rect rect = EditorGUILayout.BeginHorizontal(isBox ? "Box" : style ?? GUIStyle.none);
            if (content != null) content.Invoke();
            EditorGUILayout.EndHorizontal();
            return rect;
        }

        private Rect Horizontal(Action<Rect> content, bool isBox = false, GUIStyle style = null)
        {
            Rect rect = EditorGUILayout.BeginHorizontal(isBox ? "Box" : style ?? GUIStyle.none);
            if (content != null) content.Invoke(rect);
            EditorGUILayout.EndHorizontal();
            return rect;
        }

        private void ObjectArrayField(string objectName)
        {
            SerializedObject so = new SerializedObject(this);
            SerializedProperty property = so.FindProperty(objectName);

            EditorGUILayout.PropertyField(property, true);
            so.ApplyModifiedProperties();
        }
        #endregion

        private void OnDestroy()
        {
            Initialized = false;
            AssetsLoaded = false;
        }
    }
}
