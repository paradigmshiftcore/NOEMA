using System;
using System.Collections.Generic;
using UnityEngine;

namespace NOEMA.Combat
{
    [CreateAssetMenu(menuName="NOEMA/Card Library",fileName="CardLibrary")]
    public sealed class CardLibraryAsset : ScriptableObject
    {
        [SerializeField, Tooltip("卡牌定义列表；定义键必须唯一。")]
        internal List<CardDefinition> definitions=new List<CardDefinition>();

        internal CardCatalog BuildCatalog()
        {
            var catalog=new CardCatalog();
            if(definitions==null) throw new InvalidOperationException("缺少卡牌列表");
            foreach(var definition in definitions)
                if(!catalog.Add(definition)) throw new InvalidOperationException("空定义或重复卡牌键");
            return catalog;
        }
    }
}
