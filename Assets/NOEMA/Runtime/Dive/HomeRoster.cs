using System;
using System.Linq;
using NOEMA.Combat;

namespace NOEMA.Dive
{
    // Read-only projection; the expedition remains the sole owner of saved state.
    internal sealed class HomeAiSummary
    {
        internal readonly string AiId, FrameId;
        internal readonly int Capacity, Storage, AttackBonus, ArchivedCount;
        internal readonly bool InExpedition;
        internal HomeAiSummary(string aiId,string frameId,int capacity,int storage,
            int attackBonus,int archivedCount,bool inExpedition)
        {
            AiId=aiId; FrameId=frameId; Capacity=capacity; Storage=storage;
            AttackBonus=attackBonus; ArchivedCount=archivedCount; InExpedition=inExpedition;
        }
    }

    internal static class HomeRoster
    {
        internal static HomeAiSummary[] Read(Expedition session)
        {
            if(session==null || !session.Modern) return Array.Empty<HomeAiSummary>();
            return session.Builds.Select((b,i)=>new HomeAiSummary(
                b.AiId,i==0?"REI-07":"AEGIS-01",b.Capacity,
                b.Owned.Where(c=>c.Serial>=8).Sum(c=>c.GB),b.AttackBonus,
                b.Owned.Count(c=>c.Serial>=8),!session.Finished && !session.Preparing)).ToArray();
        }
    }
}
