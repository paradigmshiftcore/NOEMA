using System;
using System.Linq;
using NOEMA.Dive;
using NOEMA.Combat;
using UnityEngine.UIElements;

namespace NOEMA.Presentation
{
    internal sealed partial class PagePreviewPresenter
    {
        readonly DivePanel session;
        readonly PageSceneRouter router;
        readonly Action legacy;
        readonly PlayerProfileManager profileManager=new PlayerProfileManager();
        string aiId,frameId,modOwner;
        int modSerial;
        string frameTab="frame";
        string instructionReturn="InstructionEditor";
        internal PagePreviewPresenter(DivePanel session,PageSceneRouter router,Action legacy)
        { this.session=session; this.router=router; this.legacy=legacy; }
        internal void Bind(PageSceneLayout layout)
        {
            var root=layout.Root;
            if(root==null) return;
            var content=root.Q<VisualElement>("content");
            if(content==null) return;
            var nav=root.Q<VisualElement>("navigation") ?? content;
            var rows=root.Q<VisualElement>("rows") ?? content;
            Wire(root,nav,"home","首页",()=>{if(router.Busy)return; session.LeavePageSession();router.Open("Home");});
            Wire(root,nav,"back","返回",()=>{if(layout.PageId=="InstructionDetail"){var destination=instructionReturn;instructionReturn="InstructionEditor";router.Open(destination);}else if(layout.PageId=="InstructionEditor" && session.ActiveExpedition!=null)router.Open(session.GameplayPage);else if(session.ActiveExpedition==null)router.Back();});
            root.Q<Button>("back")?.SetEnabled(session.ActiveExpedition==null || layout.PageId=="InstructionEditor" || layout.PageId=="InstructionDetail");
            Wire(root,nav,"legacy","返回原版游戏",legacy);
            var saved=session.SavedExpedition;
            switch(layout.PageId)
            {
                case "Home":
                    var homeProfile=profileManager.Snapshot();
                    SetLabel(root,content,"profile-status",homeProfile==null?"玩家档案读取失败："+profileManager.Error:$"持有机体 {homeProfile.frames.Count} / AI {homeProfile.ais.Count}");
                    Wire(root,content,"open-FrameCatalog","机体管理",()=>router.Open("FrameCatalog"));
                    foreach(var id in new[]{"DiveSetup","AIArchive","MODArchive","Research","Settings","Region"})
                    { var target=id; Wire(root,content,"open-"+id,id,()=>router.Open(target)); }

                    break;
                case "InstructionDetail":
                    BindInstructionDetail(root,content); break;
                case "InstructionEditor":
                    BindInstructions(root,content); break;
                case "ProtocolCatalog":
                    BindProtocols(rows); break;
                case "DiveSetup":
                    BindSetup(root,content);
                    break;
                case "Region":
                    foreach(var region in new[]{"NULL / 空白","ECHO / 残响","DISORDER / 失序","SUBCONSCIOUS / 潜识","REFLECTION / 镜相","BEYOND / 彼端"})
                        rows.Add(new Label(region+" · 候选区域"));
                    break;
                case "Settings":
                    var slider=root.Q<Slider>("volume");
                    if(slider==null){slider=new Slider(0,1);content.Add(slider);}
                    slider.SetValueWithoutNotify(session.MasterVolume);
                    slider.RegisterValueChangedCallback(e=>session.ChangeMasterVolume(e.newValue));
                    Wire(root,content,"mute","静音",()=>{session.ChangeMasterVolume(0);slider.SetValueWithoutNotify(0);});
                    Wire(root,content,"reset-volume","恢复默认",()=>{session.ChangeMasterVolume(1);slider.SetValueWithoutNotify(1);});
                    break;
                case "Recompilation": case "Enhancement": case "Evolution": case "Salvage":
                    BindModOperation(layout.PageId,root,content); break;
                case "Research":
                    Wire(root,content,"open-Recompilation","再编译实验室",()=>{modOwner=null;proceduralDetailId=null;router.Open("Recompilation");});
                    Wire(root,content,"open-FrameCatalog","查看机体图鉴",()=>router.Open("FrameCatalog"));
                    break;
                case "Items":
                    Wire(root,content,"open-MODArchive","查看 MOD 归档",()=>router.Open("MODArchive"));
                    break;
                case "AIArchive":
                    foreach(var row in HomeRoster.Read(saved))
                    {
                        var id=row.AiId;
                        Add(rows,id+" / "+row.FrameId+" / "+row.Storage+" / "+row.Capacity+" GB",()=>{aiId=id;router.Open("AIDetail");});
                    }
                    if(saved==null) rows.Add(new Label("尚无个人档案"));
                    break;
                case "AIDetail":
                    Detail(root,content,"AI 档案","请选择 AI");
                    foreach(var row in HomeRoster.Read(saved))
                        if(row.AiId==aiId)
                        {
                            Detail(root,content,row.AiId,"绑定机体："+row.FrameId+"\n归档模块："+row.ArchivedCount+"\n存储："+row.Storage+"/"+row.Capacity+" GB\n攻击加成："+row.AttackBonus+"%");
                            var id=row.FrameId;
                            Add(content,"查看绑定机体",()=>{frameId=id;router.Open("FrameDetail");});
                            if(saved!=null) Add(content,"指令档案",()=>{instructionOwner=Array.FindIndex(saved.Builds,b=>b.AiId==aiId);if(instructionOwner<0)return;instructionCard=0;router.Open("InstructionEditor");});
                            break;
                        }
                    break;
                case "FrameCatalog":
                    foreach(var frame in FrameCatalog.All())
                    {
                        var id=frame.Id;
                        var tile=new Button(()=>{if(!router.Busy){frameId=id;router.Open("FrameDetail");}}){text=frame.Name+" / "+id+"\n"+frame.Mechanism+"\n"+(frame.DemoPlayable?"深潜可用":"尚未开放")};
                        tile.AddToClassList("tile");
                        var catalogProfile=profileManager.Snapshot();
                        if(catalogProfile!=null) tile.text+=catalogProfile.frames.Any(f=>f.definitionId==id)?"\n已持有":"\n未持有";
                        foreach(var row in HomeRoster.Read(saved))
                            if(row.FrameId==id) tile.text+="\nAI："+row.AiId;
                        rows.Add(tile);
                    }
                    break;
                case "FrameDetail":
                    var tabIds=new[]{"frame","ai","cards","mods","build","archive"};
                    void SelectFrameTab(string selected)
                    {
                        foreach(var tab in tabIds)
                        {
                            var pane=root.Q<VisualElement>("pane-"+tab);
                            if(pane!=null) pane.style.display=tab==selected?DisplayStyle.Flex:DisplayStyle.None;
                            root.Q<Button>("tab-"+tab)?.EnableInClassList("selected",tab==selected);
                        }
                    }
                    foreach(var tab in tabIds)
                    {
                        var target=tab;
                        var button=root.Q<Button>("tab-"+target);
                        if(button!=null) button.clicked+=()=>{frameTab=target;SelectFrameTab(target);};
                    }
                    var selector=root.Q<VisualElement>("frame-selector");
                    var bindings=root.Q<VisualElement>("frame-bindings");
                    var cardGrid=root.Q<VisualElement>("frame-cards");
                    var modGrid=root.Q<VisualElement>("frame-mods");
                    var buildPanel=root.Q<VisualElement>("frame-build");
                    void RefreshFrame()
                    {
                    bindings?.Clear();cardGrid?.Clear();modGrid?.Clear();buildPanel?.Clear();
                    SetLabel(root,content,"frame-stats","暂无机体构筑数据");
                    Detail(root,content,"Frame 图鉴","请选择机体");
                    foreach(var frame in FrameCatalog.All())
                        if(frame.Id==frameId)
                        {
                            Detail(root,content,frame.Name+" / "+frame.Id,frame.Mechanism+"\n"+(frame.DemoPlayable?"当前深潜可用":"尚未开放正式深潜"));
                            SetLabel(root,content,"frame-archive",frame.Name+" / "+frame.Id+"\n"+frame.Mechanism);
                            bool hasBinding=false;
                            foreach(var row in HomeRoster.Read(saved))
                            {
                                if(row.FrameId!=frame.Id) continue;
                                hasBinding=true;
                                var owner=row.AiId;
                                (bindings??content).Add(new Label("绑定 AI："+owner+" / "+row.Storage+"/"+row.Capacity+" GB"));
                                Add(bindings??content,"查看 AI 档案 · "+owner,()=>{aiId=owner;router.Open("AIDetail");});
                                if(saved!=null)
                                    Add(bindings??content,"查看指令卡牌 · "+owner,()=>{
                                        var index=Array.FindIndex(saved.Builds,b=>b.AiId==owner);
                                        if(index<0)return;
                                        instructionOwner=index;
                                        instructionCard=0;
                                        router.Open("InstructionEditor");
                                    });
                                if(saved==null || !saved.Modern) continue;
                                int buildIndex=Array.FindIndex(saved.Builds,b=>b.AiId==owner);
                                if(buildIndex<0) continue;
                                var build=saved.Builds[buildIndex];
                                SetLabel(root,content,"frame-stats","完整度 "+build.MaxHp+" INT / 供电 "+build.Power+"/"+build.Supply+" W / 存储 "+build.Storage+"/"+build.Capacity+" GB");
                                if(buildPanel!=null)
                                {
                                    buildPanel.Add(new Label("当前构筑 / "+owner));
                                    buildPanel.Add(new Label("供电 "+build.Power+"/"+build.Supply+" W / 存储 "+build.Storage+"/"+build.Capacity+" GB"));
                                    Add(buildPanel,"查看指令构筑",()=>{if(router.Busy)return;instructionOwner=buildIndex;instructionCard=0;router.Open("InstructionEditor");});
                                }
                                if(modGrid!=null)
                                    foreach(var chip in build.Owned)
                                    {
                                        var serial=chip.Serial;
                                        Add(modGrid,chip.Name+" / Lv."+chip.Level+" / "+chip.GB+" GB / "+chip.Watts+" W"+(chip.Equipped?" / 已搭载":""),()=>{if(router.Busy)return;proceduralDetailId=null;modOwner=owner;modSerial=serial;router.Open("MODDetail");});
                                    }
                                var state=saved.ProceduralInventory(buildIndex);
                                int storage=build.Storage+state.inventory.Sum(m=>m.gb);
                                int power=build.Power+state.inventory.Where(m=>state.mounts.Any(x=>x.instanceId==m.id)).Sum(m=>m.watts);
                                SetLabel(root,content,"frame-stats",$"完整度 {build.MaxHp} INT / 供电 {power}/{build.Supply} W / 存储 {storage}/{build.Capacity} GB");
                                if(buildPanel!=null) buildPanel.Add(new Label($"含随机 MOD：{storage}/{build.Capacity} GB · {power}/{build.Supply} W"));
                                if(modGrid!=null)
                                    foreach(var item in state.inventory.OrderByDescending(m=>m.rarity).ThenByDescending(m=>m.level))
                                    {
                                        var mod=item;
                                        var mounted=state.mounts.Any(x=>x.instanceId==mod.id);
                                        var button=new Button(()=>{if(router.Busy)return;proceduralDetailId=mod.id;proceduralDetailOwner=buildIndex;router.Open("MODDetail");}){text=ProceduralSummary(mod)+(mounted?" / 已搭载":" / 未搭载")};
                                        button.AddToClassList("tile");StyleProcedural(button,mod);modGrid.Add(button);
                                    }
                                var deck=ProceduralLoadout.CompileDeck(build,state,out string reason);
                                if(deck==null && buildPanel!=null) buildPanel.Add(new Label("构筑检查："+reason));
                                for(int i=0;i<build.Native.Length;i++)
                                {
                                    int cardIndex=i;
                                    var card=deck?.Find(c=>c.Id==cardIndex)??build.Compile(cardIndex);
                                    var tile=new Button(()=>{if(router.Busy)return;instructionOwner=buildIndex;instructionCard=cardIndex;instructionReturn="FrameDetail";router.Open("InstructionDetail");});
                                    tile.text=InstructionCardView.DisplayName(card)+" / "+card.Cost+" Wh"+(build.Removed(cardIndex)?" / 已剔除":"");
                                    tile.AddToClassList("tile");
                                    (cardGrid??content).Add(tile);
                                }
                            }
                            if(!hasBinding) (bindings??content).Add(new Label("当前没有可读取的 AI 绑定"));
                            break;
                        }
                    if(bindings!=null)
                    {
                        var candidates=new VisualElement();candidates.AddToClassList("panel");bindings.Add(candidates);
                        Add(bindings,"查看可选 AI",()=>{
                            candidates.Clear();
                            candidates.Add(new Label("AI 选择 / 兼容性预览"));
                            var profile=profileManager.Snapshot();
                            if(profile==null)candidates.Add(new Label("玩家档案读取失败："+profileManager.Error));
                            else foreach(var owned in profile.ais)
                            {
                                var assigned=profile.bindings.Find(b=>b.aiId==owned.id);
                                if(saved!=null && saved.Modern && saved.Finished)
                                {
                                    int legacyIndex=Array.FindIndex(saved.Builds,b=>b.AiId==owned.definitionId);
                                    if(legacyIndex>=0)
                                    {
                                        var importOwner=owned.id;
                                        Add(candidates,"导入旧 MOD 库存 · "+owned.definitionId,()=>{
                                            var run=session.SavedExpedition;
                                            bool locked=session.ActiveExpedition!=null || run!=saved || !saved.Finished;
                                            if(profileManager.ImportLegacyInventory(importOwner,saved.ProceduralInventory(legacyIndex),locked))RefreshFrame();
                                            else candidates.Add(new Label(profileManager.Error));
                                        });
                                    }
                                }
                                candidates.Add(new Label("持有 AI："+owned.definitionId+" / 局外绑定："+(assigned?.frameId??"未绑定")));
                                var target=profile.frames.Find(f=>f.definitionId==frameId);
                                if(target==null)continue;
                                var ownerId=owned.id;
                                var targetId=target.id;
                                foreach(var preset in profile.presets.Where(p=>p.aiId==ownerId && p.frameId==targetId))
                                {
                                    var presetId=preset.id;
                                    var check=PresetCompiler.Validate(profile,preset);
                                    bool occupied=profile.bindings.Any(b=>b.frameId==targetId && b.aiId!=ownerId);
                                    var status=new Label(occupied?"目标机体已占用":check==""?"构筑兼容":check);
                                    candidates.Add(status);
                                    var transfer=new Button(()=>{
                                        var run=session.SavedExpedition;
                                        bool locked=session.ActiveExpedition!=null || (run!=null && !run.Finished);
                                        if(profileManager.Transfer(ownerId,targetId,presetId,locked))RefreshFrame();
                                        else status.text=profileManager.Error;
                                    }){text="启用构筑 · "+preset.name};
                                    transfer.SetEnabled(!occupied && check=="");candidates.Add(transfer);
                                }
                                if(assigned!=null && assigned.frameId==targetId)
                                    Add(candidates,"解绑 · "+ownerId,()=>{
                                        var run=session.SavedExpedition;
                                        bool locked=session.ActiveExpedition!=null || (run!=null && !run.Finished);
                                        if(profileManager.Unbind(targetId,locked))RefreshFrame();
                                        else candidates.Add(new Label(profileManager.Error));
                                    });
                            }
                            foreach(var candidate in HomeRoster.Read(saved))
                            {
                                var id=candidate.AiId;
                                var reason=HomeRoster.BindingBlock(saved,frameId,id);
                                Add(candidates,id+" / "+candidate.FrameId+" / "+reason,()=>{if(router.Busy)return;aiId=id;router.Open("AIDetail");});
                            }
                            if(HomeRoster.Read(saved).Length==0)candidates.Add(new Label("暂无深潜构筑档案"));
                            candidates.Add(new Label("局外绑定可编辑；深潜战斗仍使用原有配置。"));
                        });
                    }
                    if(cardGrid!=null && cardGrid.childCount==0) cardGrid.Add(new Label("暂无可读取的指令卡牌"));
                    if(modGrid!=null && modGrid.childCount==0) modGrid.Add(new Label("暂无已归档 MOD"));
                    if(buildPanel!=null)
                    {
                        buildPanel.Add(new Label("局外构筑预设（尚未接入战斗）"));
                        var profile=profileManager.Snapshot();
                        if(profile==null)buildPanel.Add(new Label(profileManager.Error));
                        else
                        {
                            foreach(var ownedFrame in profile.frames.Where(f=>f.definitionId==frameId))
                            {
                                var instanceId=ownedFrame.id;
                                foreach(var preset in profile.presets.Where(p=>p.frameId==instanceId))
                                {
                                    buildPanel.Add(new Label(preset.name+" / "+preset.aiId+" / MOD "+preset.mounts.Count));
                                    var editor=new VisualElement();buildPanel.Add(editor);
                                    Add(buildPanel,"编辑搭载 · "+preset.name,()=>{
                                        editor.Clear();
                                        var latest=profileManager.Snapshot();
                                        var selected=latest?.presets.Find(p=>p.id==preset.id);
                                        if(selected==null)return;
                                        var baseline=PresetCompiler.Baseline(latest,selected);
                                        if(baseline==null){editor.Add(new Label("机体尚未开放"));return;}
                                        var state=PresetCompiler.State(latest,selected,baseline);
                                        editor.Add(new Label($"存储 {state.inventory.Sum(m=>m.gb)}/{baseline.Capacity} GB / 供电 {baseline.Power+state.inventory.Where(m=>state.mounts.Any(x=>x.instanceId==m.id)).Sum(m=>m.watts)}/{baseline.Supply} W"));
                                        var detail=new VisualElement();detail.AddToClassList("preset-mod-detail");detail.style.display=DisplayStyle.None;
                                        var grid=new VisualElement();grid.AddToClassList("preset-card-grid");editor.Add(grid);
                                        var currentDeck=ProceduralLoadout.CompileDeck(baseline,state,out var deckError,true);
                                        if(currentDeck==null)editor.Add(new Label(deckError));
                                        for(int i=0;i<baseline.Native.Length;i++)
                                        {
                                            int cardId=i;
                                            var native=baseline.NativeCard(cardId);
                                            var shown=currentDeck?.Find(c=>c.Id==cardId)??native;
                                            var tile=new Button(()=>{
                                                detail.Clear();grid.style.display=DisplayStyle.None;detail.style.display=DisplayStyle.Flex;
                                                Add(detail,"返回卡组",()=>{detail.style.display=DisplayStyle.None;grid.style.display=DisplayStyle.Flex;});
                                                var columns=new VisualElement();columns.AddToClassList("preset-mod-columns");detail.Add(columns);
                                                var left=new VisualElement();left.AddToClassList("preset-mod-left");columns.Add(left);
                                                var right=new VisualElement();right.AddToClassList("preset-mod-right");columns.Add(right);
                                                var previewHost=new VisualElement();left.Add(previewHost);
                                                var deck=ProceduralLoadout.CompileDeck(baseline,state,out var error,true);
                                                var compiled=deck?.Find(c=>c.Id==cardId)??native;
                                                var mode=new Label("当前指令");left.Insert(0,mode);
                                                void ShowCard(Card card,int slots)
                                                {
                                                    previewHost.Clear();
                                                    previewHost.Add(InstructionCardView.Create(card,selected.aiId,false,slots));
                                                    previewHost.Add(new Label(card.Effects){style={whiteSpace=WhiteSpace.Normal}});
                                                }
                                                int mountedCount=state.mounts.Count(m=>m.cardId==cardId);
                                                ShowCard(compiled,mountedCount);
                                                right.Add(new Label("可搭载 MOD"));
                                                var modGrid=new VisualElement();modGrid.AddToClassList("preset-mod-grid");right.Add(modGrid);
                                                var status=new Label(error);status.style.whiteSpace=WhiteSpace.Normal;right.Add(status);
                                                var powerLabel=new Label();right.Add(powerLabel);
                                                long Power(ProceduralLoadoutSnapshot snapshot)=>baseline.Power+snapshot.inventory.Where(m=>snapshot.mounts.Any(x=>x.instanceId==m.id)).Sum(m=>(long)m.watts);
                                                powerLabel.text=$"供电 {Power(state)}/{baseline.Supply} W";
                                                string pending=null;
                                                var confirm=new Button(()=>{
                                                    if(pending==null)return;
                                                    var run=session.SavedExpedition;
                                                    bool locked=session.ActiveExpedition!=null || (run!=null && !run.Finished);
                                                    if(profileManager.MountPreset(selected.id,pending,cardId,locked))RefreshFrame();
                                                    else status.text=profileManager.Error;
                                                }){text="确认搭载"};
                                                confirm.SetEnabled(false);
                                                int available=0;
                                                foreach(var mod in state.inventory)
                                                {
                                                    var candidate=profileManager.Snapshot();
                                                    var reason=PresetCompiler.TryMount(candidate,selected.id,mod.id,cardId);
                                                    if(reason!="")continue;
                                                    var proposed=candidate.presets.Find(p=>p.id==selected.id);
                                                    var proposedState=PresetCompiler.State(candidate,proposed,baseline);
                                                    var preview=ProceduralLoadout.CompileDeck(baseline,proposedState,out var previewError,true);
                                                    var proposedCard=preview?.Find(c=>c.Id==cardId);
                                                    if(proposedCard==null)continue;
                                                    available++;
                                                    var modTile=new Button();
                                                    modTile.AddToClassList("preset-mod-tile");
                                                    modTile.Add(new Label(ProceduralSummary(mod)));
                                                    modTile.clicked+=()=>{
                                                        pending=mod.id;
                                                        foreach(var child in modGrid.Children())child.EnableInClassList("selected",child==modTile);
                                                        mode.text="改造预览";
                                                        ShowCard(proposedCard,proposedState.mounts.Count(m=>m.cardId==cardId));
                                                        status.text=ProceduralSummary(mod);
                                                        powerLabel.text=$"预计供电 {Power(proposedState)}/{baseline.Supply} W";
                                                        confirm.SetEnabled(!state.mounts.Any(m=>m.instanceId==mod.id && m.cardId==cardId));
                                                    };
                                                    modGrid.Add(modTile);
                                                }
                                                if(available==0)right.Add(new Label("暂无可搭载 MOD"));
                                                Add(right,"取消预览",()=>{
                                                    pending=null;mode.text="当前指令";ShowCard(compiled,mountedCount);
                                                    foreach(var child in modGrid.Children())child.RemoveFromClassList("selected");
                                                    status.text=error;powerLabel.text=$"供电 {Power(state)}/{baseline.Supply} W";confirm.SetEnabled(false);
                                                });
                                                right.Add(confirm);
                                                foreach(var mount in state.mounts.Where(m=>m.cardId==cardId))
                                                {
                                                    var id=mount.instanceId;
                                                    var installed=state.inventory.First(m=>m.id==id);
                                                    Add(left,"卸载 · "+ProceduralSummary(installed),()=>{
                                                        var run=session.SavedExpedition;
                                                        bool locked=session.ActiveExpedition!=null || (run!=null && !run.Finished);
                                                        if(profileManager.MountPreset(selected.id,id,-1,locked))RefreshFrame();
                                                        else status.text=profileManager.Error;
                                                    });
                                                }
                                            });
                                            tile.AddToClassList("preset-card-tile");
                                            tile.Add(new Label(InstructionCardView.DisplayName(shown)));
                                            var art=new VisualElement();art.AddToClassList("preset-card-art");tile.Add(art);
                                            var effects=new Label(shown.Effects);effects.AddToClassList("preset-card-effects");tile.Add(effects);
                                            tile.Add(new Label("MOD "+state.mounts.Count(m=>m.cardId==cardId)));
                                            grid.Add(tile);
                                        }
                                        editor.Add(detail);
                                    });
                                }
                                foreach(var ownedAi in profile.ais)
                                {
                                    var ownerId=ownedAi.id;
                                    var nameField=new TextField(ownerId+" 构筑名称");
                                    buildPanel.Add(nameField);
                                    var status=new Label();
                                    Add(buildPanel,"新建构筑 · "+ownerId,()=>{
                                        if(router.Busy)return;
                                        var latest=session.SavedExpedition;
                                        bool locked=session.ActiveExpedition!=null || (latest!=null && !latest.Finished);
                                        if(profileManager.CreatePreset(ownerId,instanceId,nameField.value,locked))RefreshFrame();
                                        else status.text=profileManager.Error;
                                    });
                                    buildPanel.Add(status);
                                }
                            }
                            if(!profile.frames.Any(f=>f.definitionId==frameId))buildPanel.Add(new Label("尚未持有此机体"));
                        }
                    }
                    if(selector!=null)
                    {
                        selector.Clear();
                        foreach(var entry in FrameCatalog.All())
                        {
                            var id=entry.Id;
                            var button=new Button(()=>{if(router.Busy)return;frameId=id;RefreshFrame();}){text=entry.Name};
                            button.EnableInClassList("selected",id==frameId);
                            selector.Add(button);
                        }
                    }
                    SelectFrameTab(frameTab);
                    }
                    if(!FrameCatalog.All().Any(f=>f.Id==frameId)) frameId=FrameCatalog.All().First().Id;
                    RefreshFrame();
                    break;
                case "MODArchive":
                    if(saved!=null && saved.Modern) BindProceduralArchive(content,saved);
                    Wire(root,content,"open-ProtocolCatalog","协议家族图鉴",()=>router.Open("ProtocolCatalog"));
                    if(saved!=null && saved.Modern)
                        foreach(var build in saved.Builds)
                        {
                            var owner=build.AiId;
                            rows.Add(new Label(owner));
                            foreach(var chip in build.Owned)
                                if(chip.Serial>=8)
                                {
                                    var serial=chip.Serial;
                                    Add(rows,ProtocolFamilies.Name(chip.Type)+" / "+chip.Name+" / Lv."+chip.Level+" / "+chip.GB+" GB",()=>{proceduralDetailId=null;modOwner=owner;modSerial=serial;router.Open("MODDetail");});
                                }
                        }
                    else rows.Add(new Label("尚无归档"));
                    break;
                case "MODDetail":
                    var procedural=SelectedProcedural();
                    if(procedural!=null){BindProceduralDetail(content,procedural);break;}
                    foreach(var id in new[]{"Enhancement","Evolution","Recompilation","Salvage"}) {var target=id;Add(content,ModOperationName(target)+" · 规则预览",()=>router.Open(target));}
                    Detail(root,content,"MOD 详情","请选择模块");
                    if(saved!=null && saved.Modern)
                        foreach(var build in saved.Builds)
                            if(build.AiId==modOwner)
                                foreach(var chip in build.Owned)
                                    if(chip.Serial==modSerial)
                                        Detail(root,content,chip.Name,"所属 AI："+modOwner+"\n实例："+chip.Serial+"\n等级："+chip.Level+"\n存储："+chip.GB+" GB\n功耗："+chip.Watts+" W\n"+(chip.Equipped?"已搭载":"未搭载"));
                    break;
                case "Workshop":
                case "Reconstruction":
                    BindWorkshop(layout.PageId,root,content);
                    break;
                case "Encounter":
                case "Restoration":
                case "BossGate":
                    BindNode(layout.PageId,root,content);
                    break;
                case "Battle":
                    BindBattle(root,content);
                    break;
                case "Report":
                    BindReport(root,content);
                    break;
                case "DiveMap":
                    BindMap(root,content);
                    break;
                case "Rewards":
                    BindRewards(root,content);
                    break;
                case "Guide":
                    foreach(var id in new[]{"DiveMap","Battle","Rewards","Encounter","Restoration","Reconstruction","Report","BossGate"})
                    { var target=id; Add(content,target+" · 布局预览",()=>router.Open(target)); }
                    Wire(root,content,"legacy-action","返回原版游戏",legacy);
                    break;
                default: content.Add(new Label("布局预览：正式功能尚未迁移")); break;
            }
        }
        void BindNode(string page,VisualElement root,VisualElement content)
        {
            Wire(root,content,"legacy-action","返回现有游戏",legacy);
            var active=session.ActiveExpedition;
            if(active==null || session.GameplayPage!=page)
            { SetLabel(root,content,"command-status","当前没有对应的活动节点"); return; }
            var options=root.Q<VisualElement>(page=="Encounter"?"event-options":page=="Restoration"?"repair-options":"boss-options") ?? content;
            void Refresh()
            {
                options.Clear();
                void Command(string label,string command,bool enabled=true)
                {
                    var button=new Button(()=>{
                        if(router.Busy)return;
                        if(!session.ExecutePageCommand(page,command))
                        { SetLabel(root,content,"command-status","当前操作不可用"); return; }
                        if(session.GameplayPage!=page) OpenGameplayPreview();
                        else Refresh();
                    }){text=label};
                    button.SetEnabled(enabled); options.Add(button);
                }
                if(page=="Encounter")
                {
                    Command("获得护盾","barrier");
                    Command("消耗 80 完整度获取奖励","salvage",active.Hp[active.Lead]>80);
                }
                else if(page=="Restoration")
                {
                    for(int i=0;i<2;i++)
                    {
                        int max=active.Builds[i].MaxHp;
                        Command((i==0?"白夜":"艾吉斯")+" "+active.Hp[i]+"/"+max+" · 修复","fix"+i,!active.Repaired && active.Hp[i]<max);
                    }
                    Command("离开修复节点","leave");
                }
                else
                {
                    Command("继续深入","deeper");
                    Command("结束深潜并回归","return");
                }
            }
            Refresh();
        }
        void OpenGameplayPreview()
        {
            if(router.CurrentPage!=session.GameplayPage && !router.Open(session.GameplayPage)) legacy();
        }
        void BindSetup(VisualElement root,VisualElement content)
        {
            var team=root.Q<VisualElement>("deployment-team");
            var saves=root.Q<VisualElement>("deployment-saves");
            var list=root.Q<VisualElement>("save-list");
            var deckHost=root.Q<VisualElement>("save-deck");
            var saveStatus=root.Q<Label>("save-status");
            var use=root.Q<Button>("save-use");
            bool Locked()=>session.ActiveExpedition!=null || session.HasUnfinishedDive;
            void RefreshSaveLabels()
            {
                var profile=profileManager.Snapshot();
                foreach(var pair in new[]{("REI-07","rei-save"),("AEGIS-01","aegis-save")})
                {
                    var frame=profile?.frames.Find(f=>f.definitionId==pair.Item1);
                    var binding=profile?.bindings.Find(b=>b.frameId==frame?.id);
                    var preset=profile?.presets.Find(p=>p.id==binding?.presetId);
                    var button=root.Q<Button>(pair.Item2);
                    if(button!=null)button.text="当前存档 / "+(preset?.name??"未选择")+" · 切换";
                }
            }
            string chosen=null, chosenAi=null, chosenFrame=null;
            void OpenSaves(string definition,string preferredPreset=null)
            {
                if(team==null || saves==null || list==null || deckHost==null || use==null)return;
                team.style.display=DisplayStyle.None;saves.style.display=DisplayStyle.Flex;
                list.Clear();deckHost.Clear();use.SetEnabled(false);chosen=null;
                var profile=profileManager.Snapshot();
                var frame=profile?.frames.Find(f=>f.definitionId==definition);
                var binding=profile?.bindings.Find(b=>b.frameId==frame?.id);
                if(binding==null){saveStatus.text="请先在机体管理绑定 AI";return;}
                chosenAi=binding.aiId;chosenFrame=binding.frameId;
                void Preview(BuildPreset preset)
                {
                    chosen=preset.id;deckHost.Clear();
                    var baseline=PresetCompiler.Baseline(profile,preset);
                    if(baseline==null){saveStatus.text="机体尚未开放";use.SetEnabled(false);return;}
                    var state=PresetCompiler.State(profile,preset,baseline);
                    var cards=ProceduralLoadout.CompileDeck(baseline,state,out var error,true);
                    saveStatus.text=error==""?"构筑有效 · 战斗接入尚未完成":error;
                    use.SetEnabled(cards!=null && !Locked());
                    if(cards==null)return;
                    deckHost.Add(new Label(preset.name));
                    var grid=new VisualElement();grid.AddToClassList("preset-card-grid");deckHost.Add(grid);
                    foreach(var card in cards)
                    {
                        var tile=InstructionCardView.Create(card,preset.aiId,false,state.mounts.Count(m=>m.cardId==card.Id));
                        tile.AddToClassList("deployment-deck-card");grid.Add(tile);
                    }
                    var edit=new Button(()=>BeginEdit(preset.id)){text="修改存档"};
                    edit.SetEnabled(!Locked());deckHost.Add(edit);
                }
                void BeginEdit(string presetId)
                {
                    var draft=profileManager.Snapshot();
                    var preset=draft?.presets.Find(p=>p.id==presetId);
                    if(preset==null || Locked())return;
                    var baseline=PresetCompiler.Baseline(draft,preset);
                    if(baseline==null)return;
                    list.SetEnabled(false);use.SetEnabled(false);
                    var returnButton=root.Q<Button>("save-return");
                    returnButton?.SetEnabled(false);
                    void Exit()
                    {
                        list.SetEnabled(true);returnButton?.SetEnabled(true);
                        OpenSaves(definition,presetId);
                    }
                    void ShowGrid()
                    {
                        deckHost.Clear();
                        var state=PresetCompiler.State(draft,preset,baseline);
                        var cards=ProceduralLoadout.CompileDeck(baseline,state,out var error,true);
                        saveStatus.text=error==""?"修改存档 · 尚未保存":error;
                        deckHost.Add(new Label("修改存档 / "+preset.name));
                        var grid=new VisualElement();grid.AddToClassList("preset-card-grid");deckHost.Add(grid);
                        if(cards!=null)foreach(var card in cards)
                        {
                            int id=card.Id;
                            var tile=new Button(()=>ShowCard(id));tile.AddToClassList("deployment-deck-card");
                            tile.Add(InstructionCardView.Create(card,preset.aiId,false,state.mounts.Count(m=>m.cardId==id)));grid.Add(tile);
                        }
                        Add(deckHost,"取消修改",Exit);
                        var save=new Button(()=>{
                            if(profileManager.SavePresetMounts(presetId,preset.mounts.ToArray(),Locked()))Exit();
                            else saveStatus.text=profileManager.Error;
                        }){text="保存并返回"};
                        save.SetEnabled(cards!=null);deckHost.Add(save);
                    }
                    void ShowCard(int id)
                    {
                        deckHost.Clear();
                        var state=PresetCompiler.State(draft,preset,baseline);
                        var cards=ProceduralLoadout.CompileDeck(baseline,state,out var error,true);
                        var card=cards?.Find(c=>c.Id==id);
                        if(card==null){ShowGrid();return;}
                        var columns=new VisualElement();columns.AddToClassList("preset-mod-columns");deckHost.Add(columns);
                        var left=new VisualElement();left.AddToClassList("preset-mod-left");columns.Add(left);
                        var right=new VisualElement();right.AddToClassList("preset-mod-right");columns.Add(right);
                        var preview=new VisualElement();left.Add(preview);
                        void Render(Card c,int count){preview.Clear();preview.Add(InstructionCardView.Create(c,preset.aiId,false,count));}
                        Render(card,state.mounts.Count(m=>m.cardId==id));
                        right.Add(new Label("可搭载 MOD"));
                        var modGrid=new VisualElement();modGrid.AddToClassList("preset-mod-grid");right.Add(modGrid);
                        PlayerProfile pending=null;
                        var confirm=new Button(()=>{
                            if(pending==null)return;
                            preset.mounts=pending.presets.Find(p=>p.id==presetId).mounts;
                            ShowGrid();
                        }){text="确认搭载"};confirm.SetEnabled(false);
                        foreach(var mod in state.inventory)
                        {
                            var candidate=UnityEngine.JsonUtility.FromJson<PlayerProfile>(UnityEngine.JsonUtility.ToJson(draft));
                            if(PresetCompiler.TryMount(candidate,presetId,mod.id,id)!="")continue;
                            var proposed=candidate.presets.Find(p=>p.id==presetId);
                            var proposedState=PresetCompiler.State(candidate,proposed,baseline);
                            var proposedDeck=ProceduralLoadout.CompileDeck(baseline,proposedState,out var reason,true);
                            var proposedCard=proposedDeck?.Find(c=>c.Id==id);
                            if(proposedCard==null)continue;
                            var tile=new Button(()=>{pending=candidate;Render(proposedCard,proposedState.mounts.Count(m=>m.cardId==id));confirm.SetEnabled(true);}){text=ProceduralSummary(mod)};
                            tile.AddToClassList("preset-mod-tile");modGrid.Add(tile);
                        }
                        foreach(var mount in state.mounts.Where(m=>m.cardId==id))
                        {
                            var modId=mount.instanceId;
                            Add(left,"卸载 · "+ProceduralSummary(state.inventory.First(m=>m.id==modId)),()=>{
                                preset.mounts.RemoveAll(m=>m.instanceId==modId);ShowCard(id);
                            });
                        }
                        right.Add(confirm);Add(right,"返回卡组",ShowGrid);
                    }
                    ShowGrid();
                }
                var options=profile.presets.Where(p=>p.aiId==binding.aiId && p.frameId==binding.frameId).ToArray();
                foreach(var preset in options)Add(list,preset.name,()=>Preview(preset));
                var initial=options.FirstOrDefault(p=>p.id==preferredPreset)??options.FirstOrDefault(p=>p.id==binding.presetId)??options.FirstOrDefault();
                if(initial!=null)Preview(initial);else saveStatus.text="暂无构筑，请先在机体管理创建";
            }
            Wire(root,content,"rei-save","白夜存档",()=>OpenSaves("REI-07"));
            Wire(root,content,"aegis-save","艾吉斯存档",()=>OpenSaves("AEGIS-01"));
            if(saves!=null)
            {
                Wire(root,saves,"save-return","返回队伍",()=>{saves.style.display=DisplayStyle.None;team.style.display=DisplayStyle.Flex;RefreshSaveLabels();});
                Wire(root,saves,"save-use","使用此存档",()=>{
                    if(chosen==null)return;
                    if(profileManager.Transfer(chosenAi,chosenFrame,chosen,Locked()))
                    {saves.style.display=DisplayStyle.None;team.style.display=DisplayStyle.Flex;RefreshSaveLabels();}
                    else saveStatus.text=profileManager.Error;
                });
            }
            RefreshSaveLabels();
            if(team!=null)
            {
                var validation=new Label("出战构筑尚未检查");
                validation.style.whiteSpace=WhiteSpace.Normal;
                team.Add(validation);
                Add(team,"检查出战构筑",()=>{
                    if(!profileManager.CaptureDeployment(out var deployment))
                    {validation.text=profileManager.Error;return;}
                    validation.text="出战快照验证通过 · "+string.Join(" / ",deployment.slots.Select(slot=>slot.aiId+" · "+slot.loadout.mounts.Length+" MOD"))+"\n实际深潜启动接入尚未完成";
                });
            }
            int pilot=session.SetupLead;
            bool branch=session.SetupBranches;
            uint seed=session.SetupSeed;
            var confirm=root.Q<VisualElement>("overwrite-confirm");
            void Refresh()
            {
                SetLabel(root,content,"seed-value",seed.ToString());
                SetLabel(root,content,"session-status",session.HasUnfinishedDive?"已有未完成深潜":"准备就绪");
                root.Q<Button>("pilot-rei")?.EnableInClassList("selected",pilot==0);
                root.Q<Button>("pilot-aegis")?.EnableInClassList("selected",pilot==1);
                root.Q<Button>("fixed-route")?.EnableInClassList("selected",!branch);
                root.Q<Button>("branch-route")?.EnableInClassList("selected",branch);
            }
            void Start(bool confirmed)
            {
                if(router.Busy) return;
                session.ConfigureDive(pilot,branch,seed);
                if(session.StartFromPage(confirmed)) OpenGameplayPreview();
            }
            Wire(root,content,"pilot-rei","白夜",()=>{pilot=0;Refresh();});
            Wire(root,content,"pilot-aegis","艾吉斯",()=>{pilot=1;Refresh();});
            Wire(root,content,"fixed-route","固定路线",()=>{branch=false;Refresh();});
            Wire(root,content,"branch-route","种子分支",()=>{branch=true;Refresh();});
            Wire(root,content,"next-seed","更换种子",()=>{seed=unchecked(seed+1);Refresh();});
            Wire(root,content,"resume-dive","继续深潜",()=>{if(!router.Busy && session.ResumeFromPage()) OpenGameplayPreview();});
            root.Q<Button>("resume-dive")?.SetEnabled(session.SavedExpedition!=null);
            Wire(root,content,"new-dive","新深潜",()=>{
                if(!session.HasUnfinishedDive) Start(false);
                else if(confirm!=null) confirm.style.display=DisplayStyle.Flex;
            });
            if(confirm!=null)
            {
                Wire(root,confirm,"confirm-new","确认新深潜",()=>Start(true));
                Wire(root,confirm,"cancel-new","取消",()=>confirm.style.display=DisplayStyle.None);
            }
            Wire(root,content,"open-Region","区域图鉴",()=>router.Open("Region"));
            Refresh();
        }
        static void Detail(VisualElement root,VisualElement parent,string title,string body)
        {
            SetLabel(root,parent,"detail-title",title);
            SetLabel(root,parent,"detail-body",body);
        }
        static void SetLabel(VisualElement root,VisualElement parent,string name,string value)
        {
            var label=root.Q<Label>(name);
            if(label==null){label=new Label{name=name};parent.Add(label);}
            label.text=value;
        }
        static void Wire(VisualElement root,VisualElement parent,string name,string label,Action action)
        {
            var button=root.Q<Button>(name);
            if(button!=null) button.clicked+=action;
            else Add(parent,label,action);
        }
        static void Add(VisualElement parent,string label,Action action)
        {
            var button=new Button(action){text=label};
            button.AddToClassList("row-card");
            parent.Add(button);
        }
    }
}
