using System.Linq;
using NOEMA.Combat;
using UnityEngine.UIElements;
namespace NOEMA.Presentation
{
    internal sealed partial class PagePreviewPresenter
    {
        void BindInstructionDetail(VisualElement root,VisualElement content)
        {
            var active=session.ActiveExpedition;
            var expedition=active??session.SavedExpedition;
            var preview=root.Q<VisualElement>("card-preview");
            var mods=root.Q<VisualElement>("compatible-mods");
            if(expedition==null || !expedition.Modern || preview==null || mods==null)return;
            if(instructionOwner<0 || instructionOwner>=expedition.Builds.Length)return;
            var build=expedition.Builds[instructionOwner];
            if(instructionCard<0 || instructionCard>=build.Native.Length)return;
            string selected=null,family="全部";
            bool compatibleOnly=true;
            var filters=new VisualElement();content.Insert(0,filters);
            var choices=new System.Collections.Generic.List<string>{"全部"};choices.AddRange(ProtocolFamilies.Ids);
            var dropdown=new DropdownField("家族",choices,0);filters.Add(dropdown);
            var toggle=new Toggle("仅显示可搭载或卸载"){value=true};filters.Add(toggle);
            dropdown.RegisterValueChangedCallback(e=>{family=e.newValue;selected=null;Refresh();});
            toggle.RegisterValueChangedCallback(e=>{compatibleOnly=e.newValue;selected=null;Refresh();});
            bool Editable()=>active!=null && session.ActiveExpedition==active && (session.GameplayPage=="Workshop" || session.GameplayPage=="Reconstruction");
            void Refresh()
            {
                preview.Clear();mods.Clear();
                preview.style.flexShrink=0;
                mods.style.flexGrow=1;
                var state=expedition.ProceduralInventory(instructionOwner);
                var deck=ProceduralLoadout.CompileDeck(build,state,out string error);
                var current=deck?.Find(c=>c.Id==instructionCard);
                SetLabel(root,content,"budget",build.AiId+" · "+(build.Storage+state.inventory.Sum(m=>m.gb))+"/"+build.Capacity+" GB");
                var nativeFold=new Foldout{text="查看原生指令",value=false};
                nativeFold.Add(InstructionCardView.Create(build.NativeCard(instructionCard),build.AiId,false,0));preview.Add(nativeFold);
                if(current==null)
                {
                    preview.Add(new Label("当前不可用："+error));
                    foreach(var entry in state.mounts)
                    {
                        string id=entry.instanceId;
                        if(ProceduralLoadout.Mount(build,state,id,-1,out _)==null)continue;
                        var repair=new Button(()=>{
                            if(!Editable() || router.Busy)return;
                            var latest=expedition.ProceduralInventory(instructionOwner);
                            int index=System.Array.FindIndex(latest.inventory,x=>x.id==id);
                            if(index>=0 && ProceduralLoadout.Mount(build,latest,id,-1,out _)!=null)
                                session.ExecutePageCommand(session.GameplayPage,"procedural/"+instructionOwner+"/off/"+index);
                            Refresh();
                        }){text="恢复配置：卸载 "+id};
                        repair.SetEnabled(Editable());preview.Add(repair);
                    }
                    return;
                }
                preview.Add(new Label("当前配置"));
                var sockets=new VisualElement();sockets.style.flexDirection=FlexDirection.Row;
                var mounted=state.mounts.Where(x=>x.cardId==instructionCard).ToArray();
                for(int slot=0;slot<2;slot++)
                {
                    string id=slot<mounted.Length?mounted[slot].instanceId:null;
                    var item=state.inventory.FirstOrDefault(x=>x.id==id);
                    var socket=new Button(()=>{selected=id;family="全部";dropdown.SetValueWithoutNotify(family);compatibleOnly=true;toggle.SetValueWithoutNotify(true);Refresh();}){text=item==null?"＋ 空插槽":ProceduralSummary(item)};
                    socket.style.flexGrow=1;socket.style.minWidth=0;socket.style.whiteSpace=WhiteSpace.Normal;if(item!=null)StyleProcedural(socket,item);sockets.Add(socket);
                }
                preview.Add(sockets);
                preview.Add(InstructionCardView.Create(current,build.AiId,false,state.mounts.Count(x=>x.cardId==instructionCard)));
                if(!Editable())preview.Add(new Label("只读：仅整备或重构节点可编辑"));
                foreach(var m in state.inventory)
                {
                    var item=m;
                    var mount=state.mounts.FirstOrDefault(x=>x.instanceId==item.id);
                    int target=mount!=null && mount.cardId==instructionCard?-1:instructionCard;
                    var next=ProceduralLoadout.Mount(build,state,item.id,target,out string block);
                    if(family!="全部" && item.familyId!=family)continue;
                    if(compatibleOnly && next==null)continue;
                    var b=new Button(()=>{selected=item.id;Refresh();}){text=ProceduralSummary(item)+"\n"+(next==null?block:target<0?"可卸载":mount==null?"可搭载":"从指令 "+mount.cardId+" 转移")};
                    StyleProcedural(b,item);b.EnableInClassList("selected",selected==item.id);mods.Add(b);
                    if(selected!=item.id)continue;
                    Add(preview,"查看 MOD 详情",()=>{if(router.Busy)return;proceduralDetailId=item.id;proceduralDetailOwner=instructionOwner;router.Open("MODDetail");});
                    if(next==null)continue;
                    var candidate=ProceduralLoadout.CompileDeck(build,next,out string reason)?.Find(c=>c.Id==instructionCard);
                    if(candidate==null){preview.Add(new Label(reason));continue;}
                    preview.Add(new Label("改造后预览"));
                    preview.Add(new Label(target<0?"卸载后效果":"搭载后效果"));
                    preview.Add(InstructionCardView.Create(candidate,build.AiId,false,next.mounts.Count(x=>x.cardId==instructionCard)));
                    int power=build.Power+next.inventory.Where(x=>next.mounts.Any(y=>y.instanceId==x.id)).Sum(x=>x.watts);
                    preview.Add(new Label("改造后供电 "+power+"/"+build.Supply+" W"));
                    preview.Add(new Label("电量 "+current.Cost+" → "+candidate.Cost+" Wh · 温度 "+current.Heat+" → "+candidate.Heat+"°C"));
                    var confirm=new Button(()=>{
                        if(!Editable() || router.Busy)return;
                        var latest=expedition.ProceduralInventory(instructionOwner);
                        int index=System.Array.FindIndex(latest.inventory,x=>x.id==item.id);
                        if(index<0 || ProceduralLoadout.Mount(build,latest,item.id,target,out _)==null){Refresh();return;}
                        bool ok=session.ExecutePageCommand(session.GameplayPage,"procedural/"+instructionOwner+"/"+(target<0?"off":target.ToString())+"/"+index);
                        SetLabel(root,content,"command-status",ok?"配置已更新":"操作不可用");selected=null;Refresh();
                    }){text=target<0?"确认卸载":"确认搭载"};
                    confirm.SetEnabled(Editable());preview.Add(confirm);
                }
                if(mods.childCount==0)mods.Add(new Label("没有符合筛选条件的 MOD"));
            }
            Refresh();
        }
    }
}
