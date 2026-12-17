using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace NOEMA.Presentation
{
    /// <summary>加载独立页面，不卸载 Bootstrap 或重建游戏状态。</summary>
    public sealed class PageSceneRouter : MonoBehaviour
    {
        const string Prefix="Assets/NOEMA/Scenes/Pages/";
        readonly Stack<string> history=new Stack<string>();
        Scene current;
        /// <summary>当前页面ID。</summary>
        public string CurrentPage { get; private set; }
        /// <summary>切换过程中禁止重复导航。</summary>
        public bool Busy { get; private set; }
        /// <summary>页面成功加载事件。</summary>
        public event Action<PageSceneLayout> PageLoaded;
        /// <summary>打开已注册页面。</summary>
        public bool Open(string id) => Begin(id,false);
        /// <summary>返回上一个页面。</summary>
        public bool Back() => history.Count>0 && Begin(history.Peek(),true);
        public bool Close()
        {
            if(Busy || !current.IsValid() || !current.isLoaded) return false;
            Busy=true;
            StartCoroutine(ClosePage());
            return true;
        }
        IEnumerator ClosePage()
        {
            try { yield return SceneManager.UnloadSceneAsync(current); current=default; CurrentPage=null; history.Clear(); }
            finally { Busy=false; }
        }
        bool Begin(string id,bool back)
        {
            if(Busy || string.IsNullOrWhiteSpace(id) || id==CurrentPage || id.IndexOfAny(new[]{'/','\\','.'})>=0) return false;
            string path=Prefix+id+".unity";
            if(!Application.CanStreamedLevelBeLoaded(path)) return false;
            Busy=true;
            StartCoroutine(SwitchPage(id,path,back));
            return true;
        }
        IEnumerator SwitchPage(string id,string path,bool back)
        {
            try
            {
                var load=SceneManager.LoadSceneAsync(path,LoadSceneMode.Additive);
                if(load==null) yield break;
                yield return load;
                var next=SceneManager.GetSceneByPath(path);
                if(!next.IsValid() || !next.isLoaded) yield break;
                PageSceneLayout layout=null;
                foreach(var root in next.GetRootGameObjects())
                {
                    layout=root.GetComponentInChildren<PageSceneLayout>(true);
                    if(layout!=null) break;
                }
                if(layout==null || layout.PageId!=id)
                {
                    yield return SceneManager.UnloadSceneAsync(next);
                    yield break;
                }
                var previous=current;
                if(back) history.Pop();
                else if(!string.IsNullOrEmpty(CurrentPage)) history.Push(CurrentPage);
                current=next;
                CurrentPage=id;
                if(previous.IsValid() && previous.isLoaded) yield return SceneManager.UnloadSceneAsync(previous);
                PageLoaded?.Invoke(layout);
            }
            finally { Busy=false; }
        }
    }
}
