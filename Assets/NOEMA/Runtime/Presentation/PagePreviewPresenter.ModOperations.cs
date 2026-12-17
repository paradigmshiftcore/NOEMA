using NOEMA.Combat;
using UnityEngine.UIElements;
namespace NOEMA.Presentation
{
    internal sealed partial class PagePreviewPresenter
    {
        static string ModOperationName(string page)
        {
            switch(page){case "Enhancement":return "强化";case "Evolution":return "成熟与演化";case "Salvage":return "分解";default:return "再编译";}
        }
        void BindModOperation(string page,VisualElement root,VisualElement content)
        {
            var options=root.Q<VisualElement>("options")??content;
            var saved=session.SavedExpedition;
            var selected=SelectedProcedural();
            string instance=selected==null?"未选择实例 · 规则预览":ProceduralSummary(selected);
            if(selected==null && saved!=null && saved.Modern && modOwner!=null)
                foreach(var build in saved.Builds)
                    if(build.AiId==modOwner)
                        foreach(var chip in build.Owned)
                            if(chip.Serial==modSerial && chip.Serial>=8)
                                instance=chip.Name+" · "+modOwner+" · Lv."+chip.Level+"\n现有实例尚无随机品质数据";
            SetLabel(root,content,"instance",instance);
            SetLabel(root,content,"status","规则预览：不扣费、不修改实例。正式交易尚未开放。");
            if(page=="Enhancement")
            {
                if(selected!=null)options.Add(new Label(selected.level>=10?"已达到最高等级":"下一等级费用："+ProceduralModRules.UpgradeCost(selected.level)+" DATA"));
                for(int i=0;i<10;i++) options.Add(new Label("Lv."+i+" → "+(i+1)+" · "+ProceduralModRules.UpgradeCost(i)+" DATA · 累计 +"+ProceduralModRules.GrowthPercent(i+1)+"%"));
            }
            else if(page=="Evolution")
            {
                var slider=new Slider("成熟度",0,100); options.Add(slider);
                var label=new Label();options.Add(label);
                void Refresh(int m){var w=ProceduralModRules.QualityWeights(m);label.text="成熟度 "+m+"%\nT1–T5："+string.Join(" / ",System.Array.ConvertAll(w,x=>(x/100f).ToString("0.##")+"%"));}
                slider.RegisterValueChangedCallback(e=>Refresh((int)e.newValue));Refresh(selected==null?0:selected.maturity);slider.SetValueWithoutNotify(selected==null?0:selected.maturity);
            }
            else if(page=="Salvage")
                options.Add(new Label("分解后不可恢复。正式材料账本及确认事务尚未开放。"));
            else
            {
                options.Add(new Label("随机重写 / 指定重写 / 定向重写 / 扩展 / 数值校准"));
                var sample=new VisualElement();sample.AddToClassList("panel");options.Add(sample);
                uint seed=1;
                ProceduralLabSession lab=null;
                void Reset()
                {
                    var m=selected!=null?selected.Copy():ProceduralModGenerator.Generate("preview",seed,true);
                    if(selected==null)m.ownerId="AI-07";lab=new ProceduralLabSession(m,2000);
                }
                void Preview()
                {
                    sample.Clear();
                    var m=lab.Current;
                    sample.Add(new Label("模拟实验室 · "+lab.Data+" DATA · Lv."+m.level));
                    var columns=new VisualElement();columns.AddToClassList("editor-columns");sample.Add(columns);
                    void Show(ProceduralModInstance item,string title)
                    {
                        var panel=new VisualElement();panel.AddToClassList("panel");columns.Add(panel);
                        panel.Add(new Label(title+" · "+ProceduralModRules.Name(item.rarity)));
                        panel.Add(new Label(item.familyId+" · "+ProceduralAbilityCatalog.Find(item.coreId).Label));
                        panel.Add(new Label(item.gb+" GB / "+item.watts+" W"));
                        for(int i=0;i<item.affixes.Length;i++)
                        {
                            int index=i;var affix=item.affixes[i];
                            string label=ProceduralAbilityCatalog.Find(affix.abilityId).Label+" · T"+affix.tier+" · "+affix.value;
                            if(title=="当前" && lab.Candidate==null)
                                panel.Add(new Button(()=>{lab.BeginRewrite(index);Preview();}){text=label+" · 重写"});
                            else panel.Add(new Label(label));
                        }
                    }
                    Show(m,"当前");
                    var candidate=lab.Candidate;
                    if(candidate!=null)
                    {
                        Show(candidate,"候选");
                        sample.Add(new Button(()=>{lab.Resolve(false);Preview();}){text="保留原词缀（不退模拟费用）"});
                        sample.Add(new Button(()=>{lab.Resolve(true);Preview();}){text="确认替换"});
                    }
                    else
                    {
                        sample.Add(new Label("下次重写 "+ProceduralModRules.RewriteCost(m.rarity,m.attempts)+" DATA"));
                        sample.Add(new Button(()=>{lab.BeginRewrite(-1);Preview();}){text="尝试新增词缀"});
                        sample.Add(new Button(()=>{lab.Upgrade();Preview();}){text="尝试强化"});
                        sample.Add(new Button(()=>{seed=unchecked(seed+1);Reset();Preview();}){text="重置模拟"});
                    }
                    sample.Add(new Label("仅内存模拟；不修改正式库存。"));
                }
                Reset();Preview();
                for(int i=0;i<6;i++)
                {
                    var rarity=(ModRarity)i;
                    var label=new Label(ProceduralModRules.Name(rarity)+" · 扩展 +"+ProceduralModRules.ExtraSlots(rarity)+" · 初始/最终预算 "+ProceduralModRules.InitialBudget(rarity)+"/"+ProceduralModRules.FinalBudget(rarity)+" · 首次重写 "+ProceduralModRules.RewriteCost(rarity,0)+" DATA");
                    if(UnityEngine.ColorUtility.TryParseHtmlString(ProceduralModRules.Color(rarity),out var color))label.style.color=color;
                    options.Add(label);
                }
            }
        }
    }
}
