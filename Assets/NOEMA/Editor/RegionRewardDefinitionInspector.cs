using System;
using System.Linq;
using NOEMA.Combat;
using NOEMA.Dive;
using UnityEditor;
using UnityEngine;

namespace NOEMA.Editor
{
    [CustomEditor(typeof(RegionRewardDefinition))]
    public sealed class RegionRewardDefinitionInspector : UnityEditor.Editor
    {
        int depth;
        string report="";
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            EditorGUILayout.Space();
            depth=EditorGUILayout.IntField(new GUIContent("验证深度","使用全部现有 MOD 类型进行候选池检查"),depth);
            if(GUILayout.Button("Validate"))
            {
                var definition=(RegionRewardDefinition)target;
                var issues=definition.ValidateAt(depth,Enum.GetValues(typeof(Mod)).Cast<Mod>());
                report=issues.Count==0?"当前深度候选池校验通过（未检查实际机体兼容性）":string.Join("\n",issues);
            }
            if(report.Length>0) EditorGUILayout.HelpBox(report,MessageType.Info);
        }
    }
}
