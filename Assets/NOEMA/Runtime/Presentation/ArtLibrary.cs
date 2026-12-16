using System;
using UnityEngine;

namespace NOEMA.Presentation
{
    /// <summary>独立美术资源映射。稳定键不参与战斗规则。</summary>
    [CreateAssetMenu(menuName="NOEMA/Art Library",fileName="ArtLibrary")]
    public sealed class ArtLibrary : ScriptableObject
    {
        [Serializable] public sealed class Entry
        {
            [Tooltip("稳定资源键，不随文件名改变")] public string key;
            [Tooltip("图片、字体或音效资源")] public UnityEngine.Object asset;
        }
        [SerializeField,Tooltip("美术资源映射")] Entry[] entries=Array.Empty<Entry>();
        internal T Find<T>(string key) where T:UnityEngine.Object
        {
            foreach(var entry in entries)
                if(entry!=null && entry.key==key && entry.asset is T asset) return asset;
            return null;
        }
    }

    internal sealed class ArtProvider
    {
        readonly ArtLibrary library;
        internal ArtProvider(ArtLibrary library=null) { this.library=library; }
        internal T Get<T>(string key,string fallback) where T:UnityEngine.Object
        {
            var asset=library==null?null:library.Find<T>(key);
            return asset!=null?asset:Resources.Load<T>(fallback);
        }
    }
}
