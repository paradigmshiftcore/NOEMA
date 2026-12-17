using UnityEngine;
using UnityEngine.UIElements;

namespace NOEMA.Presentation
{
    /// <summary>独立页面场景的可编辑布局入口；不持有游戏存档。</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class PageSceneLayout : MonoBehaviour
    {
        [SerializeField, Tooltip("页面稳定ID")] string pageId;
        /// <summary>页面稳定ID。</summary>
        public string PageId => pageId;
        /// <summary>UI Builder 布局根节点。</summary>
        public VisualElement Root => GetComponent<UIDocument>().rootVisualElement;
        static string Theme(string id)
        {
            switch(id)
            {
                case "Home": return "home";
                case "AIArchive": case "AIDetail": return "ai";
                case "FrameCatalog": case "FrameDetail": return "frame";
                case "InstructionEditor": return "instruction";
                case "MODArchive": case "MODDetail": case "ProtocolCatalog": return "mod";
                case "Research": return "research";
                case "Region": case "Guide": case "Items": case "Settings": return "world";
                case "DiveSetup": case "DiveMap": return "map";
                case "Battle": case "BossGate": return "battle";
                case "Rewards": return "reward";
                case "Encounter": return "event";
                case "Restoration": return "repair";
                case "Workshop": case "Reconstruction": return "rebuild";
                case "Report": return "report";
                default:return "home";
            }
        }
        void Start()
        {
            Root?.Q<VisualElement>("page-root")?.AddToClassList("theme-"+Theme(pageId));
        }
        Rect lastSafe;
        int lastWidth,lastHeight;
        float lastPanelWidth,lastPanelHeight;
        void LateUpdate()
        {
            var root=Root;
            if(root==null || root.panel==null || Screen.width<=0 || Screen.height<=0) return;
            var safe=Screen.safeArea;
            float w=root.layout.width,h=root.layout.height;
            if(float.IsNaN(w)||float.IsNaN(h)||w<=0||h<=0) return;
            if(safe==lastSafe && lastWidth==Screen.width && lastHeight==Screen.height && w==lastPanelWidth && h==lastPanelHeight) return;
            lastSafe=safe; lastWidth=Screen.width; lastHeight=Screen.height; lastPanelWidth=w; lastPanelHeight=h;
            root.style.paddingLeft=safe.xMin*w/Screen.width;
            root.style.paddingRight=(Screen.width-safe.xMax)*w/Screen.width;
            root.style.paddingTop=(Screen.height-safe.yMax)*h/Screen.height;
            root.style.paddingBottom=safe.yMin*h/Screen.height;
        }
    }
}
