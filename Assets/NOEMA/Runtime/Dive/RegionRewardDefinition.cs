using System;
using System.Collections.Generic;
using System.Linq;
using NOEMA.Combat;
using UnityEngine;

namespace NOEMA.Dive
{
    /// <summary>区域掉落配置资产；未批准的配置仅供独立测试。</summary>
    [CreateAssetMenu(menuName="NOEMA/Region Reward Definition")]
    public sealed class RegionRewardDefinition : ScriptableObject
    {
        [Serializable]
        internal sealed class Entry
        {
            [SerializeField, Tooltip("MOD 类型，使用现有枚举名称")] internal string mod="Boost";
            [SerializeField, Tooltip("最低深度，非负整数"), Min(0)] internal int minimumDepth;
            [SerializeField, Tooltip("通用掉落，不限制区域")] internal bool universal;
        }
        [SerializeField, Tooltip("稳定区域 ID，区分大小写")] string regionId="NULL";
        [SerializeField, Tooltip("区域奖励规则")] List<Entry> entries=new List<Entry>();
        internal string RegionId=>regionId;

        internal RewardRule[] Snapshot()
        {
            if(string.IsNullOrWhiteSpace(regionId) || regionId=="*")
                throw new InvalidOperationException("Invalid region ID");
            if(entries==null) throw new InvalidOperationException("Missing reward entries");
            return entries.Select(e=>{
                if(e==null || !Enum.TryParse<Mod>(e.mod,false,out var type) ||
                    !Enum.IsDefined(typeof(Mod),type) || type.ToString()!=e.mod)
                    throw new InvalidOperationException("Invalid MOD name");
                return new RewardRule(type,e.universal?"*":regionId,e.minimumDepth);
            }).ToArray();
        }

        internal List<string> ValidateAt(int depth,IEnumerable<Mod> compatible)
        {
            try { return RewardService.Validate(Snapshot(),regionId,depth,compatible); }
            catch(Exception e) { return new List<string>{e.Message}; }
        }
    }
}
