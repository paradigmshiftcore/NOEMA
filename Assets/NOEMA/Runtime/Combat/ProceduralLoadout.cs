using System;
using System.Collections.Generic;
using System.Linq;
namespace NOEMA.Combat
{
    [Serializable] internal sealed class ProceduralMount
    {
        public string instanceId;
        public int cardId;
    }
    [Serializable] internal sealed class ProceduralLoadoutSnapshot
    {
        public int version=1;
        public int aiCapacity;
        public ProceduralModInstance[] inventory=Array.Empty<ProceduralModInstance>();
        public ProceduralMount[] mounts=Array.Empty<ProceduralMount>();
    }
    // Detached loadout: caller must authorize phase and persist accepted snapshots.
    internal static class ProceduralLoadout
    {
        internal static string Validate(Loadout build,ProceduralLoadoutSnapshot state,bool allowAdapters=false)
        {
            if(build==null || state==null || state.version!=1 || state.inventory==null || state.mounts==null)return "配置无效";
            var items=new Dictionary<string,ProceduralModInstance>();
            long storage=build.Storage,power=build.Power;
            foreach(var m in state.inventory)
            {
                if(ProceduralModValidator.Validate(m)!="" || m.ownerId!=build.AiId || items.ContainsKey(m.id))return "库存实例无效";
                items.Add(m.id,m);storage+=m.gb;
            }
            if(state.aiCapacity<0)return "存储参数无效";
            if(storage>(state.aiCapacity>0?state.aiCapacity:build.Capacity))return "存储不足";
            var used=new HashSet<string>();
            foreach(var mount in state.mounts)
            {
                if(mount==null || string.IsNullOrEmpty(mount.instanceId) || !items.TryGetValue(mount.instanceId,out var m) || !used.Add(m.id))return "搭载实例无效";
                if(mount.cardId<0 || mount.cardId>=build.Native.Length || build.Removed(mount.cardId))return "原生指令无效";
                power+=m.watts;
            }
            if(power>build.Supply)return "供电不足";
            foreach(var group in state.mounts.GroupBy(m=>m.cardId))
            {
                if(build.Live.Any(c=>c.Target==group.Key))return "暂不支持旧版与随机 MOD 混搭";
                if(ProceduralCardCompiler.Compile(build.NativeCard(group.Key),build.AiId,group.Select(m=>items[m.instanceId]),out string error,build.Supply-build.Power,allowAdapters)==null)return error;
            }
            return "";
        }
        internal static List<Card> CompileDeck(Loadout build,ProceduralLoadoutSnapshot state,out string error,bool allowAdapters=false)
        {
            error=Validate(build,state,allowAdapters);if(error!="")return null;
            var deck=build.Deck();
            foreach(var group in state.mounts.GroupBy(m=>m.cardId))
            {
                var card=ProceduralCardCompiler.Compile(build.NativeCard(group.Key),build.AiId,group.Select(m=>state.inventory.First(i=>i.id==m.instanceId)),out error,build.Supply-build.Power,allowAdapters);
                if(card==null)return null;
                int index=deck.FindIndex(c=>c.Id==group.Key);if(index<0){error="指令不存在";return null;}
                deck[index]=card;
            }
            return deck;
        }
        internal static ProceduralLoadoutSnapshot Mount(Loadout build,ProceduralLoadoutSnapshot state,string id,int cardId,out string error,bool allowAdapters=false)
        {
            error=Validate(build,state,allowAdapters);
            // An invalid combination may be repaired by removing a mount, but never by adding one.
            if(error!="" && (cardId!=-1 || build==null || state==null || state.version!=1 || state.inventory==null || state.mounts==null || state.inventory.Any(m=>m==null) || state.mounts.Any(m=>m==null)))return null;
            if(cardId>=0 && state.mounts.Any(m=>m.instanceId==id))
            {error="请先从原指令卸载 MOD";return null;}
            var next=new ProceduralLoadoutSnapshot{aiCapacity=state.aiCapacity,inventory=Array.ConvertAll(state.inventory,m=>m.Copy()),mounts=state.mounts.Where(m=>m.instanceId!=id).Select(m=>new ProceduralMount{instanceId=m.instanceId,cardId=m.cardId}).ToArray()};
            if(!next.inventory.Any(m=>m.id==id)){error="实例不存在";return null;}
            if(cardId!=-1)next.mounts=next.mounts.Concat(new[]{new ProceduralMount{instanceId=id,cardId=cardId}}).ToArray();
            error=Validate(build,next,allowAdapters);return error==""?next:null;
        }
    }
}
