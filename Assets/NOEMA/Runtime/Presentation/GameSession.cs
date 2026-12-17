using System;
using NOEMA.Dive;
using NOEMA.Combat;
using UnityEngine;

namespace NOEMA.Presentation
{
    /// <summary>Bootstrap 生命周期内唯一深潜会话；页面切换不创建存档副本。</summary>
    internal sealed class GameSession
    {
        readonly SaveSlot slot;
        internal Expedition Active { get; set; }
        internal Expedition Saved { get; private set; }
        internal uint Seed { get; set; }
        internal int Lead { get; set; }
        internal bool Branches { get; set; }
        internal GameSession(uint initial,SaveSlot slot,out string notice)
        {
            this.slot=slot;
            Seed=initial;
            Saved=slot.Load(out notice);
            if(Saved!=null) Seed=Saved.Record.seed;
        }
        internal void Begin()
        { Active=Expedition.Begin(Seed,Branches,Lead,Saved); }
        internal bool Begin(ProfileDeployment deployment)
        {
            if(deployment==null)return false;
            try
            {
                var next=new Expedition(Seed,Branches,Lead,null,deployment);
                next.Record.bestDepth=Saved?.BestDepth??0;
                if(!next.Act("prepare"))return false;
                slot.Write(next);
                Active=Saved=next;
                return true;
            }
            catch(Exception e){Debug.LogWarning(e.Message);return false;}
        }
        internal bool Resume()
        { if(Active!=null || Saved==null) return false; Active=Saved; return true; }
        internal string Persist()
        {
            if(Active==null) return "";
            Saved=Active;
            try { slot.Write(Active); return ""; }
            catch(Exception e) { Debug.LogWarning(e.Message); return "保存失败，请检查磁盘权限"; }
        }
        internal string PageId
        {
            get
            {
                if(Active==null) return "Home";
                if(Active.Fight!=null) return "Battle";
                if(Active.Modern && Active.Preparing) return "Workshop";
                if(Active.Modern && Active.At(Kind.Rebuild)) return "Reconstruction";
                if(Active.BossChoice) return "BossGate";
                if(Active.Finished) return "Report";
                if(Active.Run.Status==Phase.Map) return "DiveMap";
                if(Active.Offers.Count>0) return "Rewards";
                if(Active.At(Kind.Event)) return "Encounter";
                return "Restoration";
            }
        }
    }
}
