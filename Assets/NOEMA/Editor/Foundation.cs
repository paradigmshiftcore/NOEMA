using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Compilation;
using UnityEngine;
using UnityEngine.SceneManagement;
using NOEMA.Presentation;

namespace NOEMA.Editor
{
    /// <summary>工程基础检查和测试场景初始化。</summary>
    public sealed class Foundation : EditorWindow
    {
        const string Path = "Assets/NOEMA/Scenes/Bootstrap.unity";
        static readonly string[] Folders = {"Runtime/Core","Runtime/Presentation","Content","Editor","Tests/EditMode","Tests/PlayMode","Scenes"};

        [MenuItem("Tools/NOEMA/工程检查")]
        static void ShowWindow() => GetWindow<Foundation>("NOEMA G0");

        void OnGUI()
        {
            GUILayout.Label("NOEMA   /   G0", EditorStyles.boldLabel);
            foreach (var folder in Folders)
            {
                var asset = AssetDatabase.LoadAssetAtPath<DefaultAsset>("Assets/NOEMA/"+folder);
                if (GUILayout.Button((asset ? "OK    " : "缺失    ")+folder)) EditorGUIUtility.PingObject(asset);
            }
            if (GUILayout.Button("验证工程")) Validate();
            if (GUILayout.Button("打开测试场景") && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(Path);
        }

        /// <summary>首次初始化，不覆盖已有场景。</summary>
        public static void Initialize()
        {
            if (!System.IO.File.Exists(Path))
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                var camera = new GameObject("Main Camera",typeof(Camera)).GetComponent<Camera>();
                camera.tag = "MainCamera";
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(.03f,.065f,.115f);
                new GameObject("NOEMA",typeof(Bootstrap));
                if (!EditorSceneManager.SaveScene(scene,Path)) throw new Exception(Path);
                EditorBuildSettings.scenes = new[]{new EditorBuildSettingsScene(Path,true)};
            }
            Validate();
        }

        /// <summary>验证目录、启动场景和 Player 程序集隔离。</summary>
        public static void Validate()
        {
            foreach (var folder in Folders)
                if (!AssetDatabase.IsValidFolder("Assets/NOEMA/"+folder)) throw new Exception(folder);
            if (!System.IO.File.Exists(Path) || EditorBuildSettings.scenes.FirstOrDefault(s=>s.enabled)?.path != Path)
                throw new Exception(Path);
            var names = CompilationPipeline.GetAssemblies(AssembliesType.Player).Select(a=>a.name).ToArray();
            if (!names.Contains("NOEMA.Runtime") || names.Contains("NOEMA.Editor")) throw new Exception("Player assembly isolation");
            Debug.Log("[NOEMA/G0] Folders, startup scene and Player assembly isolation PASS");
        }
    }
}
