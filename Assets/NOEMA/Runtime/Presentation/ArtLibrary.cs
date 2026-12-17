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
        /// <summary>检查资源映射；空资源允许作为布局占位，不视为错误。</summary>
        public string[] ValidateMappings()
        {
            var issues = new System.Collections.Generic.List<string>();
            var keys = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
            foreach (var entry in entries ?? Array.Empty<Entry>())
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.key))
                {
                    issues.Add("资源键不能为空");
                    continue;
                }
                if (entry.key != entry.key.Trim()) issues.Add("资源键包含首尾空格: " + entry.key);
                if (!keys.Add(entry.key)) issues.Add("重复资源键: " + entry.key);
                if (entry.asset != null && entry.key.StartsWith("character.", StringComparison.Ordinal))
                {
                    var profile = entry.asset as CharacterArtProfile;
                    if (profile == null) issues.Add("角色映射类型错误: " + entry.key);
                    else if (entry.key != "character." + profile.frameId)
                        issues.Add("角色映射与机体ID不一致: " + entry.key);
                }
            }
            return issues.ToArray();
        }

        #if UNITY_EDITOR
        [ContextMenu("Validate Art Mappings")]
        void ValidateInEditor()
        {
            var issues=ValidateMappings();
            if(issues.Length==0) Debug.Log("NOEMA: 美术映射校验无错误（允许空资源占位）。",this);
            else foreach(var issue in issues) Debug.LogWarning("NOEMA: "+issue,this);
        }
        #endif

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
            if(typeof(T)==typeof(Texture2D) || string.IsNullOrWhiteSpace(fallback)) return null; // No implicit artwork binding in layout-only build.
            if(!defaults.TryGetValue(cacheKey,out var cached)) defaults[cacheKey]=cached=Resources.Load<T>(fallback);
            return cached as T;
        }
    }
}
