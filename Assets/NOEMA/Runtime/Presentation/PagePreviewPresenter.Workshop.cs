using NOEMA.Dive;
using UnityEngine.UIElements;

namespace NOEMA.Presentation
{
    internal sealed partial class PagePreviewPresenter
    {
        void BindWorkshop(string page,VisualElement root,VisualElement content)
        {
            Wire(root,content,"legacy-action","完整整备操作",legacy);
            var active=session.ActiveExpedition;
            if(active==null || !active.Modern || session.GameplayPage!=page)return;
            var summary=root.Q<VisualElement>("build-summary");
            var modules=root.Q<VisualElement>("module-options");
            if(summary==null || modules==null)return;
            int owner=active.Lead;
            void Execute(string cmd)
            {
                if(router.Busy || session.ActiveExpedition!=active)return;
                bool ok=session.ExecutePageCommand(page,cmd);
                SetLabel(root,content,"command-status",ok?active.Message??"已保存":active.Message??"操作不可用");
                if(ok && session.GameplayPage!=page)OpenGameplayPreview();
                else Refresh();
            }
            void Refresh()
            {
                summary.Clear();modules.Clear();
                SetLabel(root,content,"materials","数据 "+active.Data+" / 组件 "+active.Parts);
                for(int i=0;i<active.Builds.Length;i++)
                {
                    int target=i;var b=active.Builds[i];
                    var button=new Button(()=>{owner=target;Refresh();}){text=b.AiId+(active.Lead==i?" · 首发":"")+"\n存储 "+b.Storage+"/"+b.Capacity+" GB\n供电 "+b.Power+"/"+b.Supply+" W"};
                    button.EnableInClassList("selected",owner==i);summary.Add(button);
                }
                var build=active.Builds[owner];
                if(page=="Workshop")
                {
                    if(owner==0)Add(modules,build.EternalField?"恢复无限剑域（旧版）":"启用永恒剑域（机制构筑）",()=>Execute("procedural/0/field/"+(build.EternalField?0:1)));
                    Add(modules,"推荐搭载",()=>Execute("build/"+owner+"/preset/1"));
                    Add(modules,"恢复原始牌组",()=>Execute("build/"+owner+"/preset/0"));
                }
                Add(modules,"编辑指令与搭载 MOD",()=>{instructionOwner=owner;instructionCard=0;router.Open("InstructionEditor");});
                if(page=="Reconstruction")
                {
                    Add(modules,"硬件改造与意识培养",legacy);
                }
                foreach(var chip in build.Owned)
                {
                    var item=chip;
                    var row=new VisualElement();row.AddToClassList("panel");
                    row.Add(new Label(item.Name+" · Lv."+item.Level+" · "+item.GB+" GB / "+item.Watts+" W"+(item.Equipped?" · 已搭载":"")));
                    if(item.Type!=NOEMA.Combat.Mod.Regen)continue;
                    if(item.Equipped)Add(row,"卸载",()=>Execute("build/"+owner+"/off/"+item.Serial));
                    if(!item.Equipped && build.Check(item,0)=="")Add(row,"搭载全局 MOD",()=>Execute("build/"+owner+"/0/"+item.Serial));
                    if(page=="Reconstruction")
                    {
                        if(!item.Structural && item.Level<10)Add(row,"强化 · "+item.Cost+" 数据 / "+item.Rate+"%",()=>Execute("build/"+owner+"/up/"+item.Serial));
                        if(item.GB>1 && !(item.Serial<8 && build.TrialExempt))Add(row,"压缩 · 40 数据",()=>Execute("build/"+owner+"/zip/"+item.Serial));
                        if(item.Watts>1)Add(row,"优化 · 50 数据",()=>Execute("build/"+owner+"/opt/"+item.Serial));
                    }
                    modules.Add(row);
                }
            }
            Wire(root,content,"change-lead","切换首发",()=>Execute("lead"));
            Wire(root,content,"finish-workshop",page=="Workshop"?"完成整备并出发":"离开重构节点",()=>Execute(page=="Workshop"?"deploy":"leave"));
            Refresh();
        }
    }
}
