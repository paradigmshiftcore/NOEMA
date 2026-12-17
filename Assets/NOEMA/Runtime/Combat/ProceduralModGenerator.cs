using System;
using System.Collections.Generic;
namespace NOEMA.Combat
{
    // Local deterministic stream; never consumes the expedition RNG.
    internal sealed class ProceduralRandom
    {
        uint state;
        internal ProceduralRandom(uint seed){state=seed==0?0x9E3779B9u:seed;}
        internal int Next(int max)
        {
            if(max<=0)throw new ArgumentOutOfRangeException(nameof(max));
            uint bound=(uint)max, threshold=unchecked(0u-bound)%bound;
            uint x;
            do{state^=state<<13;state^=state>>17;state^=state<<5;x=state;}while(x<threshold);
            return (int)(x%bound);
        }
    }
    internal static class ProceduralModGenerator
    {
        internal static ProceduralModInstance Generate(string id,uint seed,bool numericOnly=false,Card native=null,bool mechanismCore=false)
        {
            if(string.IsNullOrWhiteSpace(id))throw new ArgumentException(nameof(id));
            var rng=new ProceduralRandom(seed);
            var rarity=ProceduralModRules.RollRarity(rng.Next(10000));
            var defs=ProceduralAbilityCatalog.All();
            var eligible=Array.FindAll(defs,d=>d.UnitCost<=ProceduralModRules.InitialBudget(rarity) && (!numericOnly || !d.Mechanism) && (!mechanismCore || d.Mechanism) && (native==null || CompatibleCore(native,d,rarity)));
            if(eligible.Length==0)return null;
            var core=eligible[rng.Next(eligible.Length)];
            var m=new ProceduralModInstance{id=id,seed=seed,rarity=rarity,coreId=core.Id,familyId=core.Family,maturity=rng.Next(31),budget=ProceduralModRules.InitialBudget(rarity)};
            ProceduralModValidator.Price(m);
            for(int i=0;i<ProceduralModRules.NativeSlots(rarity);i++)
            {
                var candidate=Choose(m,-1,false,rng,false,native);
                if(candidate==null)break;
                m=candidate;
            }
            for(int i=0;!numericOnly && i<ProceduralModRules.ExtensionSlots(rarity);i++)
            {
                var candidate=Choose(m,-1,false,rng,true,native);
                if(candidate==null)break;
                m=candidate;
            }
            return m;
        }
        static bool CompatibleCore(Card native,ProceduralAbility d,ModRarity rarity)
        {
            var m=new ProceduralModInstance{id="compatibility",ownerId="preview",coreId=d.Id,familyId=d.Family,rarity=rarity,budget=ProceduralModRules.InitialBudget(rarity)};
            ProceduralModValidator.Price(m);return Compatible(native,m);
        }
        static bool Compatible(Card native,ProceduralModInstance m)
        {
            var copy=m.Copy();copy.ownerId="preview";
            return ProceduralCardCompiler.Compile(native,"preview",new[]{copy},out _,int.MaxValue)!=null;
        }
        internal static ProceduralModInstance Choose(ProceduralModInstance original,int index,bool added,ProceduralRandom rng,bool extension=false,Card native=null)
        {
            if(ProceduralModValidator.Validate(original)!="" || index< -1 || index>=original.affixes.Length)return null;
            var weights=ProceduralModRules.QualityWeights(original.maturity);
            var candidates=new List<ProceduralModInstance>();var chances=new List<int>();int sum=0;
            foreach(var d in ProceduralAbilityCatalog.All())
            for(int tier=1;tier<=5;tier++)
            {
                if(d.Mechanism!=(index<0?extension:original.affixes[index].extension))continue;
                if(d.Mechanism && tier!=1)continue;
                var m=original.Copy();
                var list=new List<ProceduralAffix>(m.affixes);
                var a=new ProceduralAffix{abilityId=d.Id,tier=tier,value=ProceduralAbilityCatalog.Value(d,tier),extension=d.Mechanism,added=!d.Mechanism && (index<0?added:list[index].added)};
                if(index<0)list.Add(a);else
                {
                    if(list[index].abilityId==a.abilityId && list[index].tier==a.tier)continue;
                    list[index]=a;
                }
                m.affixes=list.ToArray();ProceduralModValidator.Price(m);
                if(ProceduralModValidator.Validate(m)!="" || (native!=null && !Compatible(native,m)))continue;
                candidates.Add(m);int weight=d.Mechanism?10000:weights[tier-1];
                chances.Add(weight);sum+=weight;
            }
            if(sum==0)return null;
            int roll=rng.Next(sum);
            for(int i=0;i<candidates.Count;i++){if(roll<chances[i])return candidates[i];roll-=chances[i];}
            return null;
        }
    }
}
