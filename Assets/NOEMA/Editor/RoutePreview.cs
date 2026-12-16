using UnityEditor;
using UnityEngine;
using NOEMA.Dive;

namespace NOEMA.Editor
{
    /// <summary>无需运行场景即可预览路线。</summary>
    public sealed class RoutePreview : EditorWindow
    {
        int seed = 42;
        bool branch = true;

        [MenuItem("Tools/NOEMA/区域地图")]
        static void Open() => GetWindow<RoutePreview>("深潜路线");

        void OnGUI()
        {
            seed = Mathf.Max(0,EditorGUILayout.IntField("种子",seed));
            branch = EditorGUILayout.Toggle("种子分支",branch);
            var domain = new DomainDefinition((uint)seed,branch);
            foreach (var node in domain.Nodes)
                EditorGUILayout.LabelField(node.Id+"   "+node.Type,"→  "+string.Join(" / ",node.Next));
        }
    }
}
