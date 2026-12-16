// Requires the separate experimental CardLibrary and ReactionRule implementation.
#if NOEMA_EXPERIMENTAL_TRIGGER_LIBRARY
using System;
using UnityEngine;

namespace NOEMA.Combat
{
    public enum ModTrigger { Swap, TurnStart, Damage, Cast }
    [CreateAssetMenu(menuName="NOEMA/Trigger MOD",fileName="TriggerMod")]
    public sealed class TriggerModAsset : ScriptableObject
    {
        [SerializeField,Tooltip("稳定MOD定义键")] internal string key;
        [SerializeField,Tooltip("触发阶段：监听战斗事件")] internal ModTrigger trigger;
        [SerializeField,Tooltip("条件阶段：来源必须为搭载机体")] internal bool ownSource=true;
        [SerializeField,Tooltip("条件阶段：事件快照温度必须低于此值；负数禁用")] internal int belowHeat=-1;
        [SerializeField,Tooltip("执行阶段：指令定义库")] internal CardLibraryAsset library;
        [SerializeField,Tooltip("执行阶段：自动执行的指令键")] internal string cardKey;

        internal ReactionRule Compile(int owner,int instanceId)
        {
            if(string.IsNullOrWhiteSpace(key) || library==null || !Enum.IsDefined(typeof(ModTrigger),trigger))
                throw new InvalidOperationException("无效MOD定义");
            var catalog=library.BuildCatalog();
            if(!catalog.Contains(cardKey)) throw new InvalidOperationException("无效执行指令");
            string stableKey=key, kind=trigger.ToString(), executionKey=cardKey;
            bool sourceOnly=ownSource;
            int threshold=belowHeat;
            return new ReactionRule(stableKey,kind,owner,e=>
            {
                if(sourceOnly && (kind=="Swap"?e.Target:e.Source)!=owner) return null;
                if(threshold>=0 && e.Heat>=threshold) return null;
                // 反馈阶段由统一结算负责；当前不允许额外反馈指令。
                return catalog.Create(executionKey,instanceId);
            });
        }
    }
}

#endif
