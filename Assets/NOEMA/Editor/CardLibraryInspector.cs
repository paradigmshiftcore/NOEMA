using System;
using NOEMA.Combat;
using UnityEditor;
using UnityEngine;

namespace NOEMA.Editor
{
    [CustomEditor(typeof(CardLibraryAsset))]
    public sealed class CardLibraryInspector : UnityEditor.Editor
    {
        string result;
        MessageType severity;
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.HelpBox("定义键必须唯一。效果按列表顺序编译；此工具不会修改运行中战斗或存档。",MessageType.Info);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("definitions"),true);
            if(serializedObject.ApplyModifiedProperties()) result=null;
            if(GUILayout.Button("验证并编译全部卡牌"))
            {
                try
                {
                    var library=(CardLibraryAsset)target;
                    library.BuildCatalog();
                    result="验证成功："+library.definitions.Count+" 张定义";
                    severity=MessageType.Info;
                }
                catch(Exception ex)
                {
                    result=ex.Message;
                    severity=MessageType.Error;
                }
            }
            if(!string.IsNullOrEmpty(result)) EditorGUILayout.HelpBox(result,severity);
        }
    }
}
