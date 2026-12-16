using System;
using System.Collections.Generic;
using System.Linq;
using NOEMA.Combat;
using UnityEditor;
using UnityEngine;

namespace NOEMA.Editor
{
    /// <summary>独立战斗调试窗口，不修改场景、资产或正式存档。</summary>
    public sealed class BattleSandbox : EditorWindow
    {
        int seed=42, enemyHp=5000, attack=200, lead;
        bool boost, echo, cool, power;
        int testFrame;
        Battle battle;
        Func<Battle> factory;
        readonly List<string> commands=new List<string>();
        Vector2 scroll;
        string filter="", notice="";
        int target=Battle.EnemyTarget;
        bool history=true, showInstructions;

        [MenuItem("Tools/NOEMA/Battle Sandbox")]
        static void Open()=>GetWindow<BattleSandbox>("Battle Sandbox");

        void StartBattle()
        {
            uint s=unchecked((uint)seed);
            int hp=Math.Max(1,enemyHp), damage=Math.Max(0,attack), front=lead;
            var mods=new HashSet<Mod>();
            if(boost) mods.Add(Mod.Boost);
            if(echo) mods.Add(Mod.Echo);
            if(cool) mods.Add(Mod.Cool);
            if(power) mods.Add(Mod.Power);
            bool nyx=testFrame==1, mirror=testFrame==2, iris=testFrame==3, vera=testFrame==4;
            factory=()=>new Battle(s,hp,damage,front,1000,1000,new HashSet<Mod>(mods),testNyx:nyx,testEcho:mirror,testIris:iris,testVera:vera);
            battle=factory();
            commands.Clear();
            notice="已创建独立测试战斗";
        }

        void Act(string command)
        {
            if(battle.Execute(command)) { commands.Add(command); notice="已执行 "+command; }
            else notice="指令被拒绝："+command;
        }

        static string Signature(Battle b)
        {
            var events=b.History.SelectMany(g=>g).Select(e=>$"{e.Id}/{e.Parent}/{e.Turn}/{e.Actor}/{e.Target}/{e.Kind}/{e.Source}/{e.Amount}/{e.Depth}");
            var pilots=b.Team.Select(p=>$"{p.Hp}/{p.Heat}/{p.Shield}/{p.Resource}/{p.LockedUntil}/{p.Refunds}/{p.Generated}/{p.Recursive}/{p.Field}/"+
                string.Join(";",new[]{p.Hand,p.Draw,p.Discard,p.Exhaust}.Select(pile=>string.Join(",",pile.Select(c=>c.Id)))));
            return $"{b.Enemy}/{b.Turn}/{b.Active}/{b.Energy}/{b.Hits}/{b.TraceTruncated}/{b.HistoryTruncated}|"+
                string.Join("|",pilots)+"|"+string.Join("|",events)+"|"+
                string.Join(";",b.PendingPredictions.Select(p=>$"{p.Id}/{p.Source}/{p.Target}/{p.DueTurn}/{p.Damage}"))+"|"+
                string.Join(";",b.Memories.Select(m=>$"{m.Source}/{m.Operation}/{m.Target}/{m.Amount}"))+$"|{b.Erosion}/{b.Replication}/{b.Obstruction}|"+string.Join(";",b.ThermalSamples.Select(s=>$"{s.Turn}/{s.Before}/{s.After}"));
        }

        void Replay()
        {
            var replay=factory();
            foreach(string command in commands)
                if(!replay.Execute(command)) { notice="重放失败："+command; return; }
            notice=Signature(replay)==Signature(battle)?"重放一致（当前状态及保留事件）":"重放不一致";
        }

        void OnGUI()
        {
            scroll=EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.LabelField("NOEMA / Battle Sandbox",EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("独立测试配置；修改参数后点击新建战斗。不会保存到正式游戏。",MessageType.Info);
            seed=EditorGUILayout.IntField(new GUIContent("Seed","确定性随机种子（32位）"),seed);
            enemyHp=EditorGUILayout.IntField(new GUIContent("敌人完整度","INT，至少1"),enemyHp);
            attack=EditorGUILayout.IntField(new GUIContent("敌人基础攻击","INT，至少0"),attack);
            testFrame=EditorGUILayout.Popup("第二机体（独立测试）",testFrame,new[]{"艾吉斯","妮克斯","艾可","伊莉丝","薇拉"});
            lead=EditorGUILayout.Popup("初始前排",lead,new[]{"白夜",new[]{"艾吉斯","妮克斯","艾可","伊莉丝","薇拉"}[testFrame]});
            boost=EditorGUILayout.Toggle("数量增幅",boost);
            echo=EditorGUILayout.Toggle("递归释放",echo);
            cool=EditorGUILayout.Toggle("热优化",cool);
            power=EditorGUILayout.Toggle("能源回收",power);
            if(GUILayout.Button("新建战斗")) StartBattle();
            if(battle!=null)
            {
                EditorGUILayout.Space();
                EditorGUILayout.LabelField($"回合 {battle.Turn} | 电量 {battle.Energy} Wh | 敌人 {battle.Enemy}/{battle.MaxHp} INT");
                EditorGUILayout.LabelField($"前排 {battle.Active} | 敌方意图 {battle.Intent} | 已执行 {commands.Count} 条指令");
                foreach(var sample in battle.ThermalSamples)
                    EditorGUILayout.LabelField($"热记录 T{sample.Turn}: {sample.Before} → {sample.After} °C");
                foreach(var prediction in battle.PendingPredictions)
                    EditorGUILayout.LabelField($"预测 #{prediction.Id} / T{prediction.DueTurn} / {prediction.Damage}");
                if(battle.Team.Any(p=>p.Frame.Mechanism==NativeMechanism.Infection))
                    EditorGUILayout.LabelField($"感染：侵蚀 {battle.Erosion} / 复制 {battle.Replication} / 阻塞 {battle.Obstruction} / {battle.Infection}");
                foreach(var memory in battle.Memories)
                    EditorGUILayout.LabelField($"记忆 {memory.Source} / {memory.Operation} / {memory.Amount}");
                showInstructions=EditorGUILayout.Toggle("四阶段指令预览",showInstructions);
                foreach(var p in battle.Team)
                {
                    EditorGUILayout.LabelField(p.Frame.Name,EditorStyles.boldLabel);
                    EditorGUILayout.LabelField($"INT {p.Hp}/{p.MaxHp} | 温度 {p.Heat}/{p.Limit} °C | 盾 {p.Shield} | 资源 {p.Resource}/{p.ResourceMax}");
                    EditorGUILayout.LabelField($"手牌 {p.Hand.Count} / 抽牌 {p.Draw.Count} / 弃牌 {p.Discard.Count} / 消耗 {p.Exhaust.Count}");
                    foreach(var c in p.Hand)
                    {
                        EditorGUILayout.LabelField($"#{c.Id} {c.Name} ({c.Cost} Wh)");
                        if(showInstructions)
                            foreach(var step in InstructionCompiler.Describe(c))
                                EditorGUILayout.LabelField("    "+step.Stage+" / "+step.Operation+" / "+step.Source,EditorStyles.wordWrappedLabel);
                    }
                }
                target=EditorGUILayout.Popup("出牌目标",target,new[]{battle.Team[0].Frame.Name,battle.Team[1].Frame.Name,"敌人"});
                using(new EditorGUI.DisabledScope(battle.Over))
                {
                    foreach(var c in battle.Front.Hand.ToArray())
                    {
                        string block=battle.Block(c);
                        using(new EditorGUI.DisabledScope(block!="" || !battle.Accepts(c,target)))
                            if(GUILayout.Button($"执行 #{c.Id} {c.Name} {block}")) Act($"cast/{c.Id}/{target}");
                    }
                    if(GUILayout.Button("切换前排")) Act("swap");
                    if(GUILayout.Button("结束回合")) Act("end");
                }
                if(GUILayout.Button("验证确定性重放")) Replay();
                EditorGUILayout.HelpBox(notice,MessageType.None);
                history=EditorGUILayout.Toggle("显示保留历史",history);
                filter=EditorGUILayout.TextField("事件/来源筛选",filter);
                EditorGUILayout.LabelField($"最近命令 {battle.Trace.Count}/{Battle.TraceBudget} 条 | 历史 {battle.History.Count()}/{Battle.HistoryCommands} 组");
                if(battle.TraceTruncated || battle.HistoryTruncated)
                    EditorGUILayout.HelpBox("诊断记录已截断或淘汰，不代表效果未执行。",MessageType.Warning);
                var groups=history?battle.History:new[]{battle.Trace};
                foreach(var group in groups)
                {
                    if(group.Count==0) continue;
                    EditorGUILayout.LabelField($"命令 #{group[0].Id} / {group[0].Kind}",EditorStyles.boldLabel);
                    foreach(var e in group)
                    {
                        if(filter.Length>0 && e.Source.IndexOf(filter,StringComparison.OrdinalIgnoreCase)<0 &&
                            e.Kind.IndexOf(filter,StringComparison.OrdinalIgnoreCase)<0) continue;
                        EditorGUILayout.LabelField(new string(' ',e.Depth*3)+$"#{e.Id} ← {e.Parent} | T{e.Turn} | {e.Kind} | {e.Actor}→{e.Target} | {e.Amount} | {e.Source}",EditorStyles.wordWrappedLabel);
                    }
                }
            }
            EditorGUILayout.EndScrollView();
        }
    }
}
