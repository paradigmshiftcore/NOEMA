using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using NOEMA.Presentation;

namespace NOEMA.Editor
{
    internal sealed class ArtLibraryWindow : EditorWindow
    {
        ArtLibrary library;
        Vector2 scroll;
        string search="";
        static readonly string[] Keys={"home.rei","home.foreground","battle.arena","battle.enemies","battle.rei","battle.aegis","card.rei.default","card.aegis.default","portrait.aegis","audio.hit","audio.shield","audio.cast","background.battle","ui.layout"};
        [MenuItem("Tools/NOEMA/Art Library")]
        static void Open()=>GetWindow<ArtLibraryWindow>("Art Library");
        void OnGUI()
        {
            library=(ArtLibrary)EditorGUILayout.ObjectField("资源库",library,typeof(ArtLibrary),false);
            if(library==null)
            {
                if(GUILayout.Button("加载或创建默认资源库"))
                {
                    const string path="Assets/NOEMA/Resources/ArtLibrary.asset";
                    library=AssetDatabase.LoadAssetAtPath<ArtLibrary>(path);
                    if(library==null)
                    {
                        library=CreateInstance<ArtLibrary>();
                        AssetDatabase.CreateAsset(library,path);
                        AssetDatabase.SaveAssets();
                    }
                }
                return;
            }
            var so=new SerializedObject(library);
            var entries=so.FindProperty("entries");
            search=EditorGUILayout.TextField("搜索键",search);
            scroll=EditorGUILayout.BeginScrollView(scroll);
            var seen=new HashSet<string>();
            int remove=-1;
            for(int i=0;i<entries.arraySize;i++)
            {
                var entry=entries.GetArrayElementAtIndex(i);
                var key=entry.FindPropertyRelative("key");
                var asset=entry.FindPropertyRelative("asset");
                if(string.IsNullOrWhiteSpace(key.stringValue)||!seen.Add(key.stringValue))
                    EditorGUILayout.HelpBox("空键或重复键: "+key.stringValue,MessageType.Error);
                if(!key.stringValue.ToLowerInvariant().Contains(search.ToLowerInvariant())) continue;
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.PropertyField(key);
                EditorGUILayout.PropertyField(asset);
                if(asset.objectReferenceValue==null) EditorGUILayout.HelpBox("未配置，使用默认资源（如存在）",MessageType.Info);
                var preview=asset.objectReferenceValue==null?null:AssetPreview.GetAssetPreview(asset.objectReferenceValue);
                if(preview!=null) GUILayout.Label(preview,GUILayout.Width(96),GUILayout.Height(96));
                if(GUILayout.Button("删除映射") && EditorUtility.DisplayDialog("删除映射","不会删除原始美术文件。","删除","取消")) remove=i;
                EditorGUILayout.EndVertical();
            }
            if(remove>=0) entries.DeleteArrayElementAtIndex(remove);
            if(GUILayout.Button("添加缺失的标准键"))
            {
                foreach(var key in Keys) if(seen.Add(key)) Add(entries,key);
                foreach(var id in new[]{"REI-07","AEGIS-01","NYX-02","ECHO-03","IRIS-09","VERA-05"})
                    if(seen.Add("character."+id)) Add(entries,"character."+id);
                for(int i=0;i<22;i++) if(seen.Add("card.code."+i)) Add(entries,"card.code."+i);
            }
            if(GUILayout.Button("添加自定义键")) Add(entries,"");
            EditorGUILayout.EndScrollView();
            so.ApplyModifiedProperties();
            if(GUILayout.Button("保存")) AssetDatabase.SaveAssets();
        }
        static void Add(SerializedProperty entries,string key)
        {
            int i=entries.arraySize++;
            var entry=entries.GetArrayElementAtIndex(i);
            entry.FindPropertyRelative("key").stringValue=key;
            entry.FindPropertyRelative("asset").objectReferenceValue=null;
        }
    }
}
