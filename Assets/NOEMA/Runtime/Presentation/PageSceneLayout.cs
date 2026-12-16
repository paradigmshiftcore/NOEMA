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
    }
}
