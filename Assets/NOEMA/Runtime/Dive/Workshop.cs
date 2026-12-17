using NOEMA.Combat;
using NOEMA.Core;

namespace NOEMA.Dive
{
    internal sealed partial class Expedition
    {
        internal readonly Loadout[] Builds;
        internal bool Preparing {get;private set;}
        internal bool Modern {get;private set;}
        internal int Data {get;private set;}
        internal int Parts {get;private set;}
        int attempts;
        internal string Message {get;private set;}
        internal IRandomSource TestRoll;

        internal Battle CreatePractice()
        {
            if(!Modern || !(Preparing || At(Kind.Rebuild))) return null;
            return new Battle(Run.Domain.Seed,900,120,Lead,Builds[0].MaxHp,Builds[1].MaxHp,
                new System.Collections.Generic.HashSet<Mod>(),0,Builds);
        }

        bool Prepare()
        {
            Preparing=Modern=true;
            Data=200;
            if(Record.version==3)
            {
                foreach(var slot in Record.deployment.slots)
                    procedural[slot.legacySlot]=slot.loadout;
                FirstReward=0;
                Preparing=false;
                return true;
            }
            for(int who=0;who<2;who++)
                foreach(var mod in new[]{Mod.Boost,Mod.Echo,Mod.Copy,Mod.Trim})
                    Chips.Add(new Chip(mod){Serial=Chips.Count,Owner=who,Stored=true});
            RestoreProfiles();
            return true;
        }

        bool Edit(string cmd,out bool ok)
        {
            ok=false;
            Message="";
            if(Preparing && cmd=="lead") { Lead=1-Lead; ok=true; return true; }
            if(Preparing && cmd=="deploy") { Preparing=false; ok=true; return true; }
            var args=cmd.Split('/');
            if(args.Length!=4 || args[0]!="build") return false;
            if(!int.TryParse(args[1],out int who) || who<0 || who>1 || !int.TryParse(args[3],out int arg)) return true;
            var b=Builds[who];
            // Conservative guard until legacy edits share a single transactional budget.
            if(procedural[who].inventory.Length>0 && args[2]!="first" && args[2]!="train" && args[2]!="hardware" && args[2]!="off")
            { Message="随机库存启用期间暂限旧版配置修改"; return true; }
            if(args[2]=="profile" && Preparing)
            {
                ok=b.SelectProfile(arg);
                Message="试用配置已切换，点击推荐搭载或手动选择指令";
                return true;
            }
            if(args[2]=="preset" && Preparing && (arg==0 || arg==1))
            {
                foreach(var c in b.Owned) { c.Target=-1; c.Equipped=false; }
                if(arg==1)
                {
                    int[] targets=b.Profile==2?new[]{0,who==0?0:5,who==0?6:3}:
                        b.Profile==3?new[]{0,1,who==0?6:4}:
                        new[]{0,1,who==0?0:5};
                    for(int i=0;i<3;i++)
                    {
                        var part=Chips[who*4+i];
                        part.Target=targets[i];
                        part.Equipped=true;
                    }
                }
                Message=arg==1?"已装入当前角色的推荐组合，可继续调整":"已恢复原始牌组";
                ok=true;
                return true;
            }
            if(args[2]=="tune")
            {
                ok=b.Tune(arg);
                Message=ok?"机体改造已生效":"无法切换，请先降低搭载功耗";
                return true;
            }
            if(args[2]=="first")
            {
                ok=b.Prioritize(arg);
                Message=ok?"起手顺序已更新":"该牌不可用";
                return true;
            }
            if(args[2]=="hardware")
            {
                if(!At(Kind.Rebuild) || Parts<40 || !b.UpgradeHardware(arg)) return true;
                Parts-=40;
                Message="硬件升级完成，当前完整度不变";
                ok=true;
                return true;
            }
            if(args[2]=="train")
            {
                if(!At(Kind.Rebuild)) return true;
                int price=arg==0?60:80;
                if(Data<price) { Message="数据不足"; return true; }
                if(!b.Train(arg)) { Message="已达本局培养上限"; return true; }
                Data-=price;
                Message="培养成功，当前角色属性已更新";
                ok=true;
                return true;
            }
            if(arg<0 || arg>=Chips.Count) return true;
            var chip=Chips[arg];
            if(args[2]=="archive")
            {
                if(!b.Permitted(chip.Type)) { Message="当前架构不兼容，请查看另一名角色"; return true; }
                if(!At(Kind.Rebuild) || chip.Stored || b.Storage+chip.GB>b.Capacity) { Message="容量不足或已归档"; return true; }
                chip.Stored=true;
                chip.Owner=who;
                ok=true;
                Message="已归档，搭载后才会生效";
                return true;
            }
            if(!chip.Stored || chip.Owner!=who) return true;
            if(args[2]=="opt" || args[2]=="zip")
            {
                if(!At(Kind.Rebuild)) return true;
                bool optimize=args[2]=="opt";
                if(!optimize && chip.Serial<8 && b.TrialExempt) return true;
                int price=optimize?50:40;
                if(Data<price) { Message="数据不足"; return true; }
                if(optimize && chip.Watts<=1 || !optimize && chip.GB<=1) { Message="已达下限"; return true; }
                if(optimize) chip.Optimized+=System.Math.Min(3,chip.Watts-1);
                else chip.Compressed++;
                Data-=price;
                Message=optimize?$"优化完成，实例功耗 {chip.Watts} W":$"压缩完成，实例占用 {chip.GB} GB";
                ok=true;
                return true;
            }
            if(args[2]=="off")
            {
                if(!chip.Equipped) return true;
                chip.Equipped=false;
                chip.Target=-1;
                Message="已卸载，原生指令已恢复";
                ok=true;
                return true;
            }
            if(args[2]=="up")
            {
                if(!At(Kind.Rebuild) || chip.Structural || chip.Level>=10) return true;
                if(Data<chip.Cost) { Message="数据不足"; return true; }
                if(chip.Equipped && b.Power+1>b.Supply) { Message="强化会超出供电上限，请先卸载"; return true; }
                int roll=(TestRoll??new SeedStream(Run.Domain.Seed+((uint)attempts+1)*7919u)).Next(100);
                attempts++;
                Data-=chip.Cost;
                if(roll<chip.Rate)
                {
                    chip.Level++;
                    chip.Pity=0;
                    Message="强化成功，已升至 Lv."+chip.Level;
                }
                else
                {
                    chip.Pity+=5;
                    Message="强化失败，等级保留，下次成功率 +5%";
                }
                ok=true;
                return true;
            }
            if(!int.TryParse(args[2],out int id) || id<0 || id>=8) return true;
            Message=b.Check(chip,id);
            if(Message!="") return true;
            chip.Target=chip.Type==Mod.Regen?-1:id;
            chip.Equipped=true;
            Message=chip.Name+" 已搭载";
            ok=true;
            return true;
        }
    }
}








