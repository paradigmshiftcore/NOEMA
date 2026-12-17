using System;
using System.Collections.Generic;
using NOEMA.Combat;
namespace NOEMA.Dive
{
    internal sealed partial class Expedition
    {
        readonly ProceduralLoadoutSnapshot[] procedural={new ProceduralLoadoutSnapshot(),new ProceduralLoadoutSnapshot()};
        internal ProceduralModInstance ProceduralOffer(int index)
        {
            if(!Modern || index<0 || index>=Offers.Count)return null;
            if(Builds[0].EternalField)
            {
                var cards=new List<Card>();
                foreach(var build in Builds)for(int id=0;id<build.Native.Length;id++)if(!build.Removed(id))cards.Add(build.NativeCard(id));
                return ProceduralReward.CompatibleOffer(Record.id,Depth*3+index,Record.seed,cards);
            }
            return ProceduralReward.Offer(Record.id,Depth*3+index,Record.seed);
        }
        internal ProceduralLoadoutSnapshot ProceduralInventory(int owner)
        {
            var s=procedural[owner];
            return new ProceduralLoadoutSnapshot{aiCapacity=s.aiCapacity,inventory=Array.ConvertAll(s.inventory,m=>m.Copy()),mounts=Array.ConvertAll(s.mounts,m=>new ProceduralMount{instanceId=m.instanceId,cardId=m.cardId})};
        }
        bool ProceduralCommand(string cmd)
        {
            var a=cmd.Split('/');
            if(!Modern || a.Length!=4 || !int.TryParse(a[1],out int owner) || owner<0 || owner>=Builds.Length || !int.TryParse(a[3],out int index))return false;
            if(a[2]=="claim")
            {
                if(Fight!=null || Offers.Count==0)return false;
                var next=ProceduralReward.Archive(Builds[owner],procedural[owner],ProceduralOffer(index),out string error,Record.version==3);
                Message=error;
                if(next==null || !Run.Resolve(Run.Current.Id,true))return false;
                procedural[owner]=next;Offers.Clear();return true;
            }
            if(!(Preparing || At(Kind.Rebuild)) || Fight!=null || Offers.Count!=0)return false;
            if(a[2]=="field")
            {
                if(!Preparing || owner!=0 || (index!=0 && index!=1) || procedural[owner].mounts.Length!=0)return false;
                bool changed=Builds[owner].SelectEternalField(index==1);
                Message=changed?"原生剑域配置已更新":"请先卸载剑域上的MOD";return changed;
            }
            if(a[2]=="upgrade")return UpgradeProcedural(owner,index);
            if(a[2]!="off" && !int.TryParse(a[2],out _))return false;
            int card=a[2]=="off"?-1:int.Parse(a[2]);
            if(index<0 || index>=procedural[owner].inventory.Length)return false;
            var result=ProceduralLoadout.Mount(Builds[owner],procedural[owner],procedural[owner].inventory[index].id,card,out string reason,Record.version==3);
            Message=reason;if(result==null)return false;
            procedural[owner]=result;return true;
        }
        internal string PreviewProceduralUpgrade(int owner,int index,out int cost)
        {
            cost=0;
            return UpgradeProposal(owner,index,out cost,out _) == null ? "强化不可用：阶段、材料或预算不足" : "";
        }
        ProceduralLoadoutSnapshot UpgradeProposal(int owner,int index,out int cost,out string reason)
        {
            cost=0;reason="强化不可用";
            if(!Modern || !At(Kind.Rebuild) || Fight!=null || Offers.Count!=0 || owner<0 || owner>=Builds.Length)return null;
            var state=ProceduralInventory(owner);
            if(index<0 || index>=state.inventory.Length)return null;
            var item=ProceduralGrowth.Upgrade(state.inventory[index],Data,out cost);
            if(item==null)return null;
            state.inventory[index]=item;
            reason=ProceduralLoadout.Validate(Builds[owner],state,Record.version==3);
            return reason==""?state:null;
        }
        bool UpgradeProcedural(int owner,int index)
        {
            var next=UpgradeProposal(owner,index,out int cost,out string reason);
            Message=reason;
            if(next==null)return false;
            Data-=cost;procedural[owner]=next;return true;
        }
        bool TryProceduralDecks(out List<Card>[] decks)
        {
            decks=null;
            if(!Modern)return true;
            var result=new List<Card>[2];
            for(int i=0;i<2;i++)
            {
                result[i]=ProceduralLoadout.CompileDeck(Builds[i],procedural[i],out string error,Record.version==3);
                if(result[i]==null){Message=error;return false;}
            }
            decks=result;return true;
        }
    }
}
