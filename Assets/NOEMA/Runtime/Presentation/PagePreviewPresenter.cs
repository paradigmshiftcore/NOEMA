using System;
using UnityEngine.UIElements;

namespace NOEMA.Presentation
{
    internal sealed class PagePreviewPresenter
    {
        readonly DivePanel session;
        readonly PageSceneRouter router;
        readonly Action legacy;
        internal PagePreviewPresenter(DivePanel session,PageSceneRouter router,Action legacy)
        { this.session=session; this.router=router; this.legacy=legacy; }
        internal void Bind(PageSceneLayout layout)
        {
            var root=layout.Root;
            if(root==null) return;
            var content=root.Q<VisualElement>("content");
            if(content==null) return;
            var nav=root.Q<VisualElement>("navigation") ?? content;
            Add(nav,"首页",()=>router.Open("Home"));
            Add(nav,"返回",()=>router.Back());
            Add(nav,"返回原版游戏",legacy);
            var saved=session.SavedExpedition;
            switch(layout.PageId)
            {
                case "Home":
                    foreach(var id in new[]{"DiveSetup","AIArchive","FrameCatalog","MODArchive","Research","Items","Settings","Region"})
                    { var target=id; Add(content,target,()=>router.Open(target)); }
                    break;
                case "AIArchive":
                    foreach(var row in HomeRoster.Read(saved))
                        content.Add(new Label(row.AiId+" / "+row.FrameId+" / "+row.Storage+" / "+row.Capacity+" GB"));
                    if(saved==null) content.Add(new Label("尚无个人档案"));
                    break;
                case "FrameCatalog":
                    foreach(var frame in FrameCatalog.All())
                        content.Add(new Label(frame.Name+" / "+frame.Id+" / "+frame.Mechanism));
                    break;
                case "MODArchive":
                    if(saved!=null && saved.Modern)
                        foreach(var build in saved.Builds)
                        {
                            content.Add(new Label(build.AiId));
                            foreach(var chip in build.Owned)
                                if(chip.Serial>=8) content.Add(new Label(chip.Name+" / Lv."+chip.Level+" / "+chip.GB+" GB"));
                        }
                    else content.Add(new Label("尚无归档"));
                    break;
                default: content.Add(new Label("布局预览：正式功能尚未迁移")); break;
            }
        }
        static void Add(VisualElement parent,string label,Action action)
        { parent.Add(new Button(action){text=label}); }
    }
}
