using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using NOEMA.Presentation;

namespace NOEMA.Editor
{
    internal static class PageSceneGenerator
    {
        const string Folder="Assets/NOEMA/Scenes/Pages";
        const string Layouts="Assets/NOEMA/Presentation/Layouts";
        static readonly string[] Pages={"Home","Recompilation","Enhancement","Evolution","Salvage","InstructionEditor","InstructionDetail","ProtocolCatalog","Workshop","DiveSetup","AIArchive","AIDetail","FrameCatalog","FrameDetail","MODArchive","MODDetail","Research","Items","Settings","Region","DiveMap","Battle","Rewards","Encounter","Restoration","Reconstruction","Report","Guide","BossGate"};

        [MenuItem("Tools/NOEMA/Pages/Generate Editable Page Scenes")]
        static void Generate()
        {
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var previous=EditorSceneManager.GetSceneManagerSetup();
            Directory.CreateDirectory(Folder);
            Directory.CreateDirectory(Layouts);
            string themePath=Layouts+"/PageTheme.uss";
            if(!File.Exists(themePath)) File.WriteAllText(themePath,"#page-root { background-color: #071620; color: #f3f7fa; padding: 32px; } Button { min-height: 44px; margin-bottom: 8px; background-color: #284355; color: #f3f7fa; } Label { margin-bottom: 8px; }");
            AssetDatabase.Refresh();
            var settings=AssetDatabase.LoadAssetAtPath<PanelSettings>(Layouts+"/PagePanel.asset");
            if(settings==null)
            {
                settings=ScriptableObject.CreateInstance<PanelSettings>();
                settings.scaleMode=PanelScaleMode.ScaleWithScreenSize;
                settings.referenceResolution=new Vector2Int(1280,720);
                AssetDatabase.CreateAsset(settings,Layouts+"/PagePanel.asset");
            }
            try
            {
                foreach(var page in Pages)
                {
                    string scenePath=Folder+"/"+page+".unity";
                    string layoutPath=Layouts+"/"+page+".uxml";
                    if(!File.Exists(layoutPath))
                    {
                        File.WriteAllText(layoutPath,"<ui:UXML xmlns:ui=\"UnityEngine.UIElements\"><ui:VisualElement name=\"page-root\" style=\"flex-grow: 1; padding: 32px;\"><ui:Label name=\"page-title\" text=\""+page+"\" style=\"font-size: 32px;\"/><Style src=\"PageTheme.uss\"/><ui:VisualElement name=\"navigation\"/><ui:ScrollView name=\"content\" style=\"flex-grow: 1;\"/></ui:VisualElement></ui:UXML>");
                        AssetDatabase.ImportAsset(layoutPath);
                    }
                    if(File.Exists(scenePath))
                    {
                        var existing=EditorSceneManager.OpenScene(scenePath,OpenSceneMode.Single);
                        bool changed=false;
                        foreach(var obj in existing.GetRootGameObjects())
                            foreach(var docExisting in obj.GetComponentsInChildren<UIDocument>(true))
                            {
                                if(docExisting.panelSettings==null)
                                {
                                    docExisting.panelSettings=settings;
                                    EditorUtility.SetDirty(docExisting);
                                    changed=true;
                                }
                                if(docExisting.visualTreeAsset==null)
                                {
                                    var asset=AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(layoutPath);
                                    if(asset!=null)
                                    {
                                        docExisting.visualTreeAsset=asset;
                                        EditorUtility.SetDirty(docExisting);
                                        changed=true;
                                    }
                                }
                            }
                        if(changed)
                        {
                            EditorSceneManager.MarkSceneDirty(existing);
                            EditorSceneManager.SaveScene(existing);
                        }
                        continue;
                    }
                    var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                    var root=new GameObject("Page Layout");
                    var doc=root.AddComponent<UIDocument>();
                    doc.panelSettings=settings;
                    doc.visualTreeAsset=AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(layoutPath);
                    var layout=root.AddComponent<PageSceneLayout>();
                    var serialized=new SerializedObject(layout);
                    serialized.FindProperty("pageId").stringValue=page;
                    serialized.ApplyModifiedPropertiesWithoutUndo();
                    EditorSceneManager.SaveScene(scene,scenePath);
                }
                AssetDatabase.SaveAssets();
            }
            finally { if(previous.Length>0) EditorSceneManager.RestoreSceneManagerSetup(previous); }
            Debug.Log("NOEMA: Editable page scenes generated. Use Register Page Scenes to enable optional preview.");
        }

        [MenuItem("Tools/NOEMA/Pages/Register Page Scenes")]
        static void Register()
        {
            var scenes=new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            foreach(var page in Pages)
            {
                string path=Folder+"/"+page+".unity";
                if(!File.Exists(path)) continue;
                int index=scenes.FindIndex(s=>s.path==path);
                if(index<0) scenes.Add(new EditorBuildSettingsScene(path,true));
                else if(!scenes[index].enabled) scenes[index]=new EditorBuildSettingsScene(path,true);
            }
            EditorBuildSettings.scenes=scenes.ToArray();
            Debug.Log("NOEMA: Generated page scenes registered; existing build scene order preserved.");
        }
    }
}
