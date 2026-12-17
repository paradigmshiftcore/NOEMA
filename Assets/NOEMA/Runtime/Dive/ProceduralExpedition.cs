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
            return ProceduralReward.Offer(Record.id,Depth*3+index,Record.seed);
        }
        internal ProceduralLoadoutSnapshot ProceduralInventory(int owner)
        {
            var s=procedural[owner];
            return new ProceduralLoadoutSnapshot{inventory=Array.ConvertAll(s.inventory,m=>m.Copy()),mounts=Array.ConvertAll(s.mounts,m=>new ProceduralMount{instanceId=m.instanceId,cardId=m.cardId})};
        }
        bool ProceduralCommand(string cmd)
        {
            var a=cmd.Split('/');
            if(!Modern || a.Length!=4 || !int.TryParse(a[1],out int owner) || owner<0 || owner>=Builds.Length || !int.TryParse(a[3],out int index))return false;
            if(a[2]=="claim")
            {
                if(Fight!=null || Offers.Count==0)return false;
                var next=ProceduralReward.Archive(Builds[owner],procedural[owner],ProceduralOffer(index),out string error);
                Message=error;
                if(next==null || !Run.Resolve(Run.Current.Id,true))return false;
                procedural[owner]=next;Offers.Clear();return true;
            }
            if(!(Preparing || At(Kind.Rebuild)) || Fight!=null || Offers.Count!=0)return false;
            if(a[2]!="off" && !int.TryParse(a[2],out _))return false;
            int card=a[2]=="off"?-1:int.Parse(a[2]);
            if(index<0 || index>=procedural[owner].inventory.Length)return false;
            var result=ProceduralLoadout.Mount(Builds[owner],procedural[owner],procedural[owner].inventory[index].id,card,out string reason);
            Message=reason;if(result==null)return false;
            procedural[owner]=result;return true;
        }
        bool TryProceduralDecks(out List<Card>[] decks)
        {
            decks=null;
            if(!Modern)return true;
            var result=new List<Card>[2];
            for(int i=0;i<2;i++)
            {
                result[i]=ProceduralLoadout.CompileDeck(Builds[i],procedural[i],out string error);
                if(result[i]==null){Message=error;return false;}
            }
            decks=result;return true;
        }
    }
}
