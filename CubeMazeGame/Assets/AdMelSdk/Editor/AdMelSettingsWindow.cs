using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace AdMel.Editor
{
    public class AdMelSettingsWindow : EditorWindow
    {
        [MenuItem("AdMel/Settings")]
        private static void IntegrationManager()
        {
            AdMelSettingsWindow.ShowManager();
        }

        private Vector2 scrollPosition;
        private GUIStyle titleLabelStyle;
        private GUIStyle wrapTextLabelStyle;
        private GUIStyle linkLabelStyle;

        public static void ShowManager()
        {
            var manager = GetWindow<AdMelSettingsWindow>("AdMel SDK Settings");
        }

        private void Awake()
        {
            titleLabelStyle = new GUIStyle(EditorStyles.label)
            {
                fontSize = 14,
                fontStyle = FontStyle.Bold,
                fixedHeight = 20
            };

            linkLabelStyle = new GUIStyle(EditorStyles.label)
            {
                wordWrap = true,
                normal = { textColor = EditorGUIUtility.isProSkin ? new Color(0.3f, 0.6f, 0.8f) : Color.blue }
            };

            wrapTextLabelStyle = new GUIStyle(EditorStyles.label)
            {
                wordWrap = true
            };
        }

        private void OnEnable()
        {
            OnWindowEnabled();
        }

        private void OnWindowEnabled()
        {
            Load();
        }

        private void OnDisable()
        {
            EditorUtility.ClearProgressBar();

            AssetDatabase.SaveAssets();
        }

        private void OnGUI()
        {
            using (var scrollView = new EditorGUILayout.ScrollViewScope(scrollPosition, false, false))
            {
                scrollPosition = scrollView.scrollPosition;

                GUILayout.Space(5);

                EditorGUILayout.LabelField("Versions", titleLabelStyle);
                DrawVersion();

                const string admelWebSiteUrl = "https://docs.admelapi.com/";
                EditorGUILayout.LabelField(new GUIContent("AdMel SDK Documentation (日本語) :"), wrapTextLabelStyle);
                if (GUILayout.Button(new GUIContent(admelWebSiteUrl), linkLabelStyle))
                {
                    Application.OpenURL(admelWebSiteUrl);
                }
            }

        }

        private void DrawVersion()
        {
            GUILayout.BeginHorizontal();
            GUILayout.Space(10);
            using (new EditorGUILayout.VerticalScope("box"))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    GUILayout.Space(5);
                    EditorGUILayout.LabelField("AdMel SDK Version", GUILayout.Width(250));
                    GUILayout.FlexibleSpace();

                    var style = new GUIStyle(EditorStyles.label)
                    {
                        alignment = TextAnchor.MiddleRight
                    };
                    EditorGUILayout.LabelField(AdMelSdk.Version, style);
                    GUILayout.Space(5);

                    GUILayout.Space(5);
                }

                // var _ = DrawTextField("AdMel Media ID", "Dummy", GUILayout.Width(250));
                // GUILayout.BeginHorizontal();
                // GUILayout.Space(4);

                // GUILayout.FlexibleSpace();
                // GUILayout.EndHorizontal();
            }

            GUILayout.Space(5);
            GUILayout.EndHorizontal();
        }

        private void Load()
        {
            Repaint();
        }

        private string DrawTextField(string fieldTitle, string text, GUILayoutOption labelWidth)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Space(4);
            EditorGUILayout.LabelField(fieldTitle, labelWidth);
            GUILayout.Space(4);
            GUILayout.TextField(text);
            GUILayout.Space(4);
            GUILayout.EndHorizontal();
            GUILayout.Space(4);
            return text;
        }
    }
}
