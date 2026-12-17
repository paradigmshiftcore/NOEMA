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
        // Until combat accepts independent bindings, expose candidates without mutating the journal.
        internal static string BindingBlock(Expedition session,string frameId,string aiId)
        {
            var frame=FrameCatalog.Find(frameId);
            if(frame==null) return "未知机体";
            var candidate=Read(session).FirstOrDefault(a=>a.AiId==aiId);
            if(candidate==null) return "AI 尚未归档";
            if(candidate.FrameId==frameId) return "当前绑定";
            if(!frame.DemoPlayable) return "机体尚未开放正式深潜";
            if(candidate.InExpedition) return "AI 正在深潜";
            if(Read(session).Any(a=>a.FrameId==frameId)) return "目标机体已有绑定；交换尚未支持";
            return "战斗与存档仍使用固定机体槽位，暂不可更换";
        }

        internal static HomeAiSummary[] Read(Expedition session)
        {
            if(session==null || !session.Modern) return Array.Empty<HomeAiSummary>();
            return session.Builds.Select((b,i)=>new HomeAiSummary(
                b.AiId,i==0?"REI-07":"AEGIS-01",b.Capacity,
                b.Storage+session.ProceduralInventory(i).inventory.Sum(m=>m.gb),b.AttackBonus,
                b.Owned.Count(c=>c.Serial>=8)+session.ProceduralInventory(i).inventory.Count,!session.Finished && !session.Preparing)).ToArray();
        }
    }
}
