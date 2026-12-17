using System.Linq;
using NOEMA.Dive;
using NOEMA.Combat;
using UnityEngine.UIElements;

namespace NOEMA.Presentation
{
    internal sealed partial class PagePreviewPresenter
    {
        static readonly string[] NodeNames={"普通冲突","高危冲突","意识事件","修复","重构","深层核心"};
        void BindMap(VisualElement root,VisualElement content)
        {
            Wire(root,content,"legacy-action","原版地图",legacy);
            var active=session.ActiveExpedition;
            if(active==null || session.GameplayPage!="DiveMap") return;
            var nodes=root.Q<VisualElement>("map-nodes");
            var detail=root.Q<VisualElement>("node-detail");
            if(nodes==null || detail==null) return;
            var run=active.Run;
            SetLabel(root,content,"depth-status",$"深度 {active.Depth} / 首领 {active.Sector*7+7} · 最深 {active.BestDepth}");
            SetLabel(root,content,"team-status",string.Join(" / ",active.Builds.Select((b,i)=>b.AiId+" "+active.Hp[i]+"/"+b.MaxHp)));
            string selected=null;
            void Refresh()
            {
                nodes.Clear(); detail.Clear();
                for(int layer=0;layer<7;layer++)
                {
                    var column=new VisualElement(); column.AddToClassList("route-column");
                    column.Add(new Label("LAYER "+(active.Sector*7+layer+1)));
                    foreach(var suffix in new[]{"a","b"})
                    {
                        var node=run.Domain.Find(layer+suffix);
                        if(node==null) continue;
                        var status=run.Cleared.Contains(node.Id)?"已完成":run.CanEnter(node.Id)?"可进入":"未开放";
                        var button=new Button(()=>{selected=node.Id;Refresh();}){text=NodeNames[(int)node.Type]+"\n"+status};
                        button.AddToClassList("route-node");
                        button.EnableInClassList("selected",selected==node.Id);
                        button.EnableInClassList("available",run.CanEnter(node.Id));
                        column.Add(button);
                    }
                    nodes.Add(column);
                }
                var chosen=run.Domain.Find(selected);
                if(chosen==null){detail.Add(new Label("选择节点查看路线"));return;}
                detail.Add(new Label(NodeNames[(int)chosen.Type]+" · "+chosen.Id));
                detail.Add(new Label("后续节点："+string.Join(" / ",chosen.Next)));
                var enter=new Button(()=>{
                    if(router.Busy || session.ActiveExpedition!=active) return;
                    if(session.ExecutePageCommand("DiveMap",chosen.Id)) OpenGameplayPreview();
                    else SetLabel(root,content,"command-status","节点不可进入");
                }){text="进入节点"};
                enter.SetEnabled(run.CanEnter(chosen.Id)); detail.Add(enter);
            }
            Refresh();
        }
        void BindRewards(VisualElement root,VisualElement content)
        {
            Wire(root,content,"legacy-action","原版奖励",legacy);
            var active=session.ActiveExpedition;
            if(active==null || session.GameplayPage!="Rewards") return;
            var options=root.Q<VisualElement>("reward-options");
            var recipients=root.Q<VisualElement>("reward-recipients");
            if(options==null || recipients==null) return;
            var footer=root.Q<VisualElement>("reward-footer")??recipients;
            Button collectAction=null;
            if(active.Record.version==3)root.Q<Button>("legacy-action")?.SetEnabled(false);
            Chip selected=null; int owner=-1; bool random=active.Modern;
            var discard=new System.Collections.Generic.HashSet<string>();
            void Execute(string command)
            {
                if(router.Busy || session.ActiveExpedition!=active) return;
                if(session.ExecutePageCommand("Rewards",command)) OpenGameplayPreview();
                else SetLabel(root,content,"command-status","奖励操作不可用");
            }
            void Refresh()
            {
                collectAction?.RemoveFromHierarchy();collectAction=null;
                options.Clear(); recipients.Clear();
                if(active.Modern && active.Record.version!=3) Add(options,random?"切换至旧版奖励":"切换至随机 MOD 奖励",()=>{random=!random;owner=-1;selected=null;Refresh();});
                foreach(var offer in active.Offers)
                {
                    var item=offer;
                    var button=new Button(()=>{selected=item;owner=-1;discard.Clear();Refresh();}){text=item.Name+"\nLv."+item.Level+" · "+item.GB+" GB · "+item.Watts+" W"};
                    if(random) {var m=active.ProceduralOffer(active.Offers.IndexOf(item));if(m==null){button.text="暂无兼容奖励";button.SetEnabled(false);}else{button.text=ProceduralSummary(m);StyleProcedural(button,m);}}
                    button.EnableInClassList("selected",selected==item); options.Add(button);
                }
                int index=active.Offers.IndexOf(selected);
                SetLabel(root,content,"reward-detail",index<0?"选择一个 MOD":selected.Name+" · 归档不会自动搭载");
                if(index<0)return;
                if(random)
                {
                    var m=active.ProceduralOffer(index);
                    if(m==null){SetLabel(root,content,"reward-detail","暂无兼容奖励，请选择其他模块或旧版奖励");return;}
                    SetLabel(root,content,"reward-detail",ProceduralSummary(m));
                    if(active.Record.version==3)
                    {
                        foreach(var slot in active.Record.deployment.slots)
                        {
                            var target=slot.legacySlot;
                            Add(recipients,slot.aiId,()=>{owner=target;discard.Clear();Refresh();});
                        }
                        if(owner<0)return;
                        var binding=active.Record.deployment.slots.First(s=>s.legacySlot==owner);
                        var ai=profileManager.Snapshot()?.ais.Find(a=>a.id==binding.aiId);
                        if(ai==null)return;
                        var ids=discard.ToArray();
                        long projected=ai.Storage+m.gb-ai.inventory.Where(x=>discard.Contains(x.id)).Sum(x=>(long)x.gb);
                        recipients.Add(new Label("永久库存 "+projected+"/"+ai.Capacity+" GB"));
                        var tiles=new VisualElement();tiles.AddToClassList("tiles");recipients.Add(tiles);
                        foreach(var item in ai.inventory)
                        {
                            var id=item.id;
                            var b=new Button(()=>{if(!discard.Add(id))discard.Remove(id);Refresh();}){text=ProceduralSummary(item)};
                            b.AddToClassList("inventory-tile");StyleProcedural(b,item);b.EnableInClassList("selected",discard.Contains(id));tiles.Add(b);
                        }
                        bool previewOk=profileManager.PreviewDiscard(binding.aiId,ids,out var impacts);
                        if(previewOk)foreach(var impact in impacts)
                        {
                            recipients.Add(new Label(impact.PresetName));
                            var row=new VisualElement();row.AddToClassList("inventory-compare");recipients.Add(row);
                            foreach(bool after in new[]{false,true})
                            {
                                var side=new VisualElement();side.AddToClassList("inventory-compare-side");row.Add(side);
                                side.Add(new Label(after?"删除后":"删除前"));
                                side.Add(InstructionCardView.Create(after?impact.After:impact.Before,binding.aiId,false,after?impact.AfterSlots:impact.BeforeSlots));
                            }
                        }
                        var next=active.PreviewRewardExchange(owner,index,ids,out var reason);
                        var collect=new Button(()=>{
                            if(router.Busy || session.ActiveExpedition!=active)return;
                            if(!profileManager.CollectDiveReward(binding.aiId,m,ids))
                            {SetLabel(root,content,"command-status",profileManager.Error);return;}
                            var encoded=string.Join(",",ids.Select(id=>System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(id)).Replace('+','-').Replace('/','_')));
                            Execute("procedural/"+owner+"/exchange/"+index+"/"+encoded);
                        }){text=ids.Length==0?"确认收纳":"确认永久抛弃并收纳"};
                        collect.SetEnabled(previewOk && projected<=ai.Capacity && next!=null);collectAction=collect;footer.Add(collect);
                        if(next==null)recipients.Add(new Label(reason));
                        return;
                    }
                    for(int i=0;i<active.Builds.Length;i++)
                    {
                        int target=i;var build=active.Builds[i];
                        var next=ProceduralReward.Archive(build,active.ProceduralInventory(i),m,out string reason);
                        var b=new Button(()=>{owner=target;Refresh();}){text=build.AiId+" · "+(next==null?reason:"可归档")};
                        b.SetEnabled(next!=null);b.EnableInClassList("selected",owner==i);recipients.Add(b);
                    }
                    if(owner>=0 && owner<active.Builds.Length && ProceduralReward.Archive(active.Builds[owner],active.ProceduralInventory(owner),m,out _)!=null) Add(recipients,"确认 MOD 归档",()=>Execute("procedural/"+owner+"/claim/"+index));
                    return;
                }
                if(!active.Modern){Add(recipients,"确认收取",()=>Execute("take"+index));return;}
                for(int i=0;i<active.Builds.Length;i++)
                {
                    int target=i; var b=active.Builds[i]; var reason=active.ArchiveBlock(index,i);
                    var button=new Button(()=>{owner=target;Refresh();}){text=b.AiId+"\n"+b.Storage+" → "+(b.Storage+selected.GB)+"/"+b.Capacity+" GB\n"+(reason!=""?reason:b.Permitted(selected.Type)?Loadout.Effect(selected,i):"可归档，当前架构不可搭载")};
                    button.SetEnabled(reason==""); button.EnableInClassList("selected",owner==i); recipients.Add(button);
                }
                var confirm=new Button(()=>{
                    int current=active.Offers.IndexOf(selected);
                    if(active.ArchiveBlock(current,owner)=="") Execute("claim/"+current+"/"+owner);
                }){text="确认归档"};
                confirm.SetEnabled(active.ArchiveBlock(index,owner)==""); recipients.Add(confirm);
                if(active.Builds.All(b=>b.Storage+selected.GB>b.Capacity))
                    Add(recipients,"回收为 40 数据",()=>Execute("recycle"));
            }
            Refresh();
        }
    }
}
