using System;
using UnityEngine.UIElements;

namespace NOEMA.Presentation
{
    internal sealed class PagePreviewPresenter
    {
        readonly DivePanel session;
        readonly PageSceneRouter router;
        readonly Action legacy;
        string aiId,frameId,modOwner;
        int modSerial;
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
            Wire(root,nav,"home","首页",()=>router.Open("Home"));
            Wire(root,nav,"back","返回",()=>router.Back());
            Wire(root,nav,"legacy","返回原版游戏",legacy);
            var saved=session.SavedExpedition;
            switch(layout.PageId)
            {
                case "Home":
                    foreach(var id in new[]{"DiveSetup","AIArchive","FrameCatalog","MODArchive","Research","Items","Settings","Region"})
                    { var target=id; Wire(root,content,"open-"+id,id,()=>router.Open(target)); }
                    Add(content,"核心玩法布局预览",()=>router.Open("Guide"));
                    break;
                case "DiveSetup":
                    SetLabel(root,content,"session-status",saved==null?"尚无存档，进入深潜准备创建档案":"已有存档，可在深潜准备继续或开始新路线");
                    Wire(root,content,"continue-legacy","进入现有深潜准备",()=>{session.OpenLegacySetup();legacy();});
                    Wire(root,content,"open-Region","区域图鉴",()=>router.Open("Region"));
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
                case "Research":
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
                            break;
                        }
                    break;
                case "FrameCatalog":
                    foreach(var frame in FrameCatalog.All())
                    {
                        var id=frame.Id;
                        Add(rows,frame.Name+" / "+id+" / "+frame.Mechanism,()=>{frameId=id;router.Open("FrameDetail");});
                    }
                    break;
                case "FrameDetail":
                    Detail(root,content,"Frame 图鉴","请选择机体");
                    foreach(var frame in FrameCatalog.All())
                        if(frame.Id==frameId)
                        { Detail(root,content,frame.Name+" / "+frame.Id,frame.Mechanism+"\n"+(frame.DemoPlayable?"当前深潜可用":"尚未开放正式深潜")); break; }
                    break;
                case "MODArchive":
                    if(saved!=null && saved.Modern)
                        foreach(var build in saved.Builds)
                        {
                            var owner=build.AiId;
                            rows.Add(new Label(owner));
                            foreach(var chip in build.Owned)
                                if(chip.Serial>=8)
                                {
                                    var serial=chip.Serial;
                                    Add(rows,chip.Name+" / Lv."+chip.Level+" / "+chip.GB+" GB",()=>{modOwner=owner;modSerial=serial;router.Open("MODDetail");});
                                }
                        }
                    else rows.Add(new Label("尚无归档"));
                    break;
                case "MODDetail":
                    Detail(root,content,"MOD 详情","请选择模块");
                    if(saved!=null && saved.Modern)
                        foreach(var build in saved.Builds)
                            if(build.AiId==modOwner)
                                foreach(var chip in build.Owned)
                                    if(chip.Serial==modSerial)
                                        Detail(root,content,chip.Name,"所属 AI："+modOwner+"\n实例："+chip.Serial+"\n等级："+chip.Level+"\n存储："+chip.GB+" GB\n功耗："+chip.Watts+" W\n"+(chip.Equipped?"已搭载":"未搭载"));
                    break;
                case "DiveMap":
                case "Battle":
                case "Rewards":
                case "Encounter":
                case "Restoration":
                case "Reconstruction":
                case "Report":
                case "BossGate":
                    content.Add(new Label("布局预览：当前玩法仍由原版游戏执行。"));
                    Wire(root,content,"legacy-action","返回现有游戏",legacy);
                    if(layout.PageId=="DiveMap") SetLabel(root,content,"depth-status",saved==null?"尚无深潜记录":"存档深度："+saved.Depth+" / 最深："+saved.BestDepth);
                    break;
                case "Guide":
                    foreach(var id in new[]{"DiveMap","Battle","Rewards","Encounter","Restoration","Reconstruction","Report","BossGate"})
                    { var target=id; Add(content,target+" · 布局预览",()=>router.Open(target)); }
                    Wire(root,content,"legacy-action","返回原版游戏",legacy);
                    break;
                default: content.Add(new Label("布局预览：正式功能尚未迁移")); break;
            }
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
