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
            foreach(var entry in entries ?? Array.Empty<Entry>())
                if(entry!=null && entry.key==key && entry.asset is T asset) return asset;
            return null;
        }
    }

    internal sealed class ArtProvider
    {
        readonly ArtLibrary library;
        internal ArtProvider(ArtLibrary library=null) { this.library=library; }
        internal CharacterArtProfile Character(string id)=>Override<CharacterArtProfile>("character."+id);
        internal T Override<T>(string key) where T:UnityEngine.Object => library==null?null:library.Find<T>(key);
        readonly System.Collections.Generic.Dictionary<string,UnityEngine.Object> defaults=new System.Collections.Generic.Dictionary<string,UnityEngine.Object>();
        internal T Get<T>(string key,string fallback) where T:UnityEngine.Object
        {
            var asset=Override<T>(key);
            if(asset!=null) return asset;
            string cacheKey=typeof(T).FullName+":"+fallback;
            if(typeof(T)==typeof(Texture2D)) return null; // No implicit artwork binding in layout-only build.
            if(!defaults.TryGetValue(cacheKey,out var cached)) defaults[cacheKey]=cached=Resources.Load<T>(fallback);
            return cached as T;
        }
    }
}
