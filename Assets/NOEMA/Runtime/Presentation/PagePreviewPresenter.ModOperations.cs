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
            string instance="未选择实例 · 规则预览";
            if(saved!=null && saved.Modern && modOwner!=null)
                foreach(var build in saved.Builds)
                    if(build.AiId==modOwner)
                        foreach(var chip in build.Owned)
                            if(chip.Serial==modSerial && chip.Serial>=8)
                                instance=chip.Name+" · "+modOwner+" · Lv."+chip.Level+"\n现有实例尚无随机品质数据";
            SetLabel(root,content,"instance",instance);
            SetLabel(root,content,"status","规则预览：不扣费、不修改实例。正式交易尚未开放。");
            if(page=="Enhancement")
            {
                for(int i=0;i<10;i++) options.Add(new Label("Lv."+i+" → "+(i+1)+" · "+ProceduralModRules.UpgradeCost(i)+" DATA · 累计 +"+ProceduralModRules.GrowthPercent(i+1)+"%"));
            }
            else if(page=="Evolution")
            {
                var slider=new Slider("成熟度",0,100); options.Add(slider);
                var label=new Label();options.Add(label);
                void Refresh(int m){var w=ProceduralModRules.QualityWeights(m);label.text="成熟度 "+m+"%\nT1–T5："+string.Join(" / ",System.Array.ConvertAll(w,x=>(x/100f).ToString("0.##")+"%"));}
                slider.RegisterValueChangedCallback(e=>Refresh((int)e.newValue));Refresh(0);
            }
            else if(page=="Salvage")
                options.Add(new Label("分解后不可恢复。正式材料账本及确认事务尚未开放。"));
            else
            {
                options.Add(new Label("随机重写 / 指定重写 / 定向重写 / 扩展 / 数值校准"));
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
