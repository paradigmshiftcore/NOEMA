using System.Linq;
using NOEMA.Combat;
using UnityEngine.UIElements;
namespace NOEMA.Presentation
{
    internal sealed partial class PagePreviewPresenter
    {
        void BindPermanentDiveCard(VisualElement root,VisualElement content,VisualElement preview,VisualElement mods)
        {
            var active=session.ActiveExpedition;
            var binding=active.Record.deployment.slots.First(s=>s.legacySlot==instructionOwner);
            bool Editable()=>session.ActiveExpedition==active && !router.Busy &&
                (session.GameplayPage=="Workshop" || session.GameplayPage=="Reconstruction" || session.GameplayPage=="Restoration");
            void Refresh()
            {
                preview.Clear();mods.Clear();
                var profile=profileManager.Snapshot();
                var preset=profile?.presets.Find(p=>p.id==binding.presetId);
                if(preset==null)return;
                var baseline=NOEMA.Dive.PresetCompiler.Baseline(profile,preset);
                var state=NOEMA.Dive.PresetCompiler.State(profile,preset,baseline);
                var card=ProceduralLoadout.CompileDeck(baseline,state,out _,true)?.Find(c=>c.Id==instructionCard);
                if(card==null)return;
                preview.Add(InstructionCardView.Create(card,binding.aiId,false,state.mounts.Count(m=>m.cardId==instructionCard)));
                foreach(var item in state.inventory)
                {
                    var id=item.id;
                    var mount=state.mounts.FirstOrDefault(m=>m.instanceId==id);
                    if(mount!=null && mount.cardId!=instructionCard)continue;
                    int target=mount==null?instructionCard:-1;
                    var candidate=UnityEngine.JsonUtility.FromJson<NOEMA.Dive.PlayerProfile>(UnityEngine.JsonUtility.ToJson(profile));
                    if(NOEMA.Dive.PresetCompiler.TryMount(candidate,preset.id,id,target)!="")continue;
                    var nextPreset=candidate.presets.Find(p=>p.id==preset.id);
                    var next=NOEMA.Dive.PresetCompiler.State(candidate,nextPreset,baseline);
                    var nextCard=ProceduralLoadout.CompileDeck(baseline,next,out _,true)?.Find(c=>c.Id==instructionCard);
                    if(nextCard==null)continue;
                    var b=new Button(()=>{
                        preview.Clear();
                        preview.Add(InstructionCardView.Create(nextCard,binding.aiId,false,next.mounts.Count(m=>m.cardId==instructionCard)));
                        Add(preview,"取消",Refresh);
                        Add(preview,"确认并保存",()=>{
                            if(!Editable())return;
                            if(ProceduralLoadout.Validate(active.Builds[instructionOwner],next,true)!="")return;
                            if(!profileManager.SavePresetMounts(preset.id,nextPreset.mounts.ToArray(),false))
                            {SetLabel(root,content,"command-status",profileManager.Error);return;}
                            var json=UnityEngine.JsonUtility.ToJson(next);
                            var encoded=System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(json)).Replace('+','-').Replace('/','_');
                            bool ok=session.ExecutePageCommand(session.GameplayPage,"procedural/"+instructionOwner+"/sync/"+encoded);
                            SetLabel(root,content,"command-status",ok?"永久构筑已保存":"永久构筑已保存，深渊同步失败");
                            Refresh();
                        });
                    }){text=(target<0?"卸载 · ":"搭载 · ")+ProceduralSummary(item)};
                    StyleProcedural(b,item);b.SetEnabled(Editable());mods.Add(b);
                }
            }
            Refresh();
        }
        void BindInstructionDetail(VisualElement root,VisualElement content)
        {
            var active=session.ActiveExpedition;
            var expedition=active??session.SavedExpedition;
            var preview=root.Q<VisualElement>("card-preview");
            var mods=root.Q<VisualElement>("compatible-mods");
            if(expedition==null || !expedition.Modern || preview==null || mods==null)return;
            if(instructionOwner<0 || instructionOwner>=expedition.Builds.Length)return;
            if(active!=null && active.Record.version==3)
            {
                BindPermanentDiveCard(root,content,preview,mods);
                return;
            }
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
