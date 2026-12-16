using System;
using System.Collections.Generic;
using UnityEngine;

namespace NOEMA.Combat
{
    [CreateAssetMenu(menuName="NOEMA/Frame Deck",fileName="FrameDeck")]
    public sealed class FrameDeckAsset : ScriptableObject
    {
        [SerializeField,Tooltip("机体稳定ID")] internal string frameKey;
        [SerializeField,Tooltip("原生指令库")] internal CardLibraryAsset library;
        [SerializeField,Tooltip("原生槽位定义键；当前演示版固定八槽")] internal List<string> slots=new List<string>();

        internal Loadout CreateLoadout(int owner)
        {
            if(string.IsNullOrWhiteSpace(frameKey) || library==null || slots==null || slots.Count!=8 || owner<0 || owner>1)
                throw new InvalidOperationException("无效机体牌组定义");
            var catalog=library.BuildCatalog();
            var loadout=new Loadout(owner,new List<Chip>());
            for(int i=0;i<slots.Count;i++)
                if(!loadout.BindDefinition(i,catalog,slots[i])) throw new InvalidOperationException("无效槽位："+i);
            if(!loadout.Deck().Exists(Battle.Attack)) throw new InvalidOperationException("至少需要一张攻击指令");
            return loadout;
        }
    }
}
