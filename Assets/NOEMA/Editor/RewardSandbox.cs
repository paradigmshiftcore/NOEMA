using System;
using System.Collections.Generic;
using System.Linq;
using NOEMA.Combat;
using NOEMA.Dive;
using UnityEditor;
using UnityEngine;

namespace NOEMA.Editor
{
    /// <summary>区域掉落测试窗口，仅使用临时规则，不修改正式存档或掉落配置。</summary>
    public sealed class RewardSandbox : EditorWindow
    {
        sealed class Row
        {
            internal Mod Type;
            internal string Region="*";
            internal int Depth;
            internal bool Selected;
        }
        readonly List<Row> rows=new List<Row>();
        readonly HashSet<Mod> compatible=new HashSet<Mod>();
        readonly HashSet<Mod> owned=new HashSet<Mod>();
        string region="NULL", filter="", report="";
        RegionRewardDefinition definition;
        int seed=42, depth;
        bool modern=true;
        Vector2 scroll;

        [MenuItem("Tools/NOEMA/Reward Sandbox")]
        static void Open()=>GetWindow<RewardSandbox>("Reward Sandbox");

        void OnEnable()
        {
            if(rows.Count!=0) return;
            foreach(Mod type in Enum.GetValues(typeof(Mod)))
            {
                rows.Add(new Row{Type=type});
                compatible.Add(type);
            }
        }

        void Preview()
        {
            try
            {
                var rules=rows.Select(r=>new RewardRule(r.Type,r.Region,r.Depth)).ToArray();
                var issues=RewardService.Validate(rules,region,depth,compatible);
                var eligible=RewardService.Eligible(rules,region,depth,compatible);
                report="候选池："+string.Join(", ",eligible);
                if(issues.Count>0) { report+="\n"+string.Join("\n",issues); return; }
                var rewards=RewardService.GenerateGated(unchecked((uint)seed),modern,rules,region,depth,compatible,owned);
                report+="\n"+string.Join("\n",rewards.Select(c=>c.Name+" / Roll "+c.Roll));
            }
            catch(Exception e) { report=e.Message; }
        }

        Expedition testRun;
        bool modernRoute=true;
        void StartTestRun()
        {
            try
            {
                var policy=new RegionRunPolicy{regionId=region,rules=rows.Select(r=>new RegionRuleRecord{
                    type=r.Type,region=r.Region,minimumDepth=r.Depth}).ToArray()};
                var candidate=modernRoute?Expedition.Begin(unchecked((uint)seed),false,0,null,policy):
                    new Expedition(unchecked((uint)seed),false,0);
                if(!modernRoute) candidate.ConfigureTestRegion(policy);
                testRun=candidate;
                report="已建立独立测试路线，不写入正式存档。";
            }
            catch(Exception e) { report=e.Message; }
        }

        void RunCommand(string command)
        {
            report=testRun.Act(command)?"已执行 "+command:"拒绝 "+command;
        }

        string command="";
        void OnGUI()
        {
            scroll=EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.HelpBox("临时测试规则，* 表示通用区域。默认全部通用并非正式区域设计。",MessageType.Info);
            definition=(RegionRewardDefinition)EditorGUILayout.ObjectField("配置资产",definition,typeof(RegionRewardDefinition),false);
            if(definition!=null && GUILayout.Button("读取资产到临时规则"))
            {
                try
                {
                    var snapshot=definition.Snapshot();
                    rows.Clear();
                    region=definition.RegionId;
                    rows.AddRange(snapshot.Select(r=>new Row{Type=r.Type,Region=r.Region,Depth=r.MinimumDepth}));
                    report="已读取配置；编辑临时规则不会修改资产。";
                }
                catch(Exception e) { report=e.Message; }
            }
            region=EditorGUILayout.TextField("区域 ID",region);
            depth=EditorGUILayout.IntField(new GUIContent("深度","非负整数"),depth);
            seed=EditorGUILayout.IntField("Seed",seed);
            modern=EditorGUILayout.Toggle("强化 Roll",modern);
            filter=EditorGUILayout.TextField("筛选 MOD / 区域",filter);
            EditorGUILayout.BeginHorizontal();
            if(GUILayout.Button("New")) rows.Add(new Row());
            if(GUILayout.Button("Duplicate"))
                rows.AddRange(rows.Where(r=>r.Selected).Select(r=>new Row{Type=r.Type,Region=r.Region,Depth=r.Depth}).ToArray());
            if(GUILayout.Button("Delete") && rows.Any(r=>r.Selected) &&
                EditorUtility.DisplayDialog("删除临时规则","删除选中的测试规则？","删除","取消"))
                rows.RemoveAll(r=>r.Selected);
            EditorGUILayout.EndHorizontal();
            foreach(var row in rows)
            {
                if(filter.Length>0 && (row.Type+" "+row.Region).IndexOf(filter,StringComparison.OrdinalIgnoreCase)<0) continue;
                EditorGUILayout.BeginHorizontal();
                row.Selected=EditorGUILayout.Toggle(row.Selected,GUILayout.Width(20));
                row.Type=(Mod)EditorGUILayout.EnumPopup(row.Type);
                row.Region=EditorGUILayout.TextField(row.Region);
                row.Depth=EditorGUILayout.IntField(row.Depth);
                EditorGUILayout.EndHorizontal();
            }
            EditorGUILayout.LabelField("兼容 / 已拥有",EditorStyles.boldLabel);
            foreach(Mod type in Enum.GetValues(typeof(Mod)))
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField(type.ToString());
                if(EditorGUILayout.Toggle(compatible.Contains(type))) compatible.Add(type); else compatible.Remove(type);
                if(EditorGUILayout.Toggle(owned.Contains(type))) owned.Add(type); else owned.Remove(type);
                EditorGUILayout.EndHorizontal();
            }
            if(GUILayout.Button("Validate / Preview")) Preview();
            EditorGUILayout.Space();
            modernRoute=EditorGUILayout.Toggle("现代 AI 归档路线",modernRoute);
            if(GUILayout.Button("Start isolated region route")) StartTestRun();
            if(testRun!=null)
            {
                EditorGUILayout.LabelField("区域 "+testRun.RegionId+" / 深度 "+testRun.Depth+" / "+testRun.Run.Status);
                EditorGUILayout.LabelField("AI-07: "+testRun.RegionBestDepth("AI-07",testRun.RegionId)+
                    " / AI-01: "+testRun.RegionBestDepth("AI-01",testRun.RegionId));
                if(testRun.Fight!=null)
                {
                    var battle=testRun.Fight;
                    EditorGUILayout.LabelField("敌人 "+battle.Enemy+" / 电量 "+battle.Energy+" / 前排 "+battle.Active);
                    foreach(var card in battle.Front.Hand.ToArray())
                        using(new EditorGUI.DisabledScope(battle.Block(card)!=""))
                            if(GUILayout.Button("Play "+card.Id+" "+card.Name)) RunCommand("play"+card.Id);
                    if(GUILayout.Button("Swap")) RunCommand("swap");
                    if(GUILayout.Button("End turn")) RunCommand("end");
                }
                if(testRun.Preparing)
                {
                    if(GUILayout.Button("推荐搭载 AI-07")) RunCommand("build/0/preset/1");
                    if(GUILayout.Button("推荐搭载 AI-01")) RunCommand("build/1/preset/1");
                    if(GUILayout.Button("Deploy")) RunCommand("deploy");
                }
                for(int i=0;i<testRun.Offers.Count;i++)
                {
                    if(testRun.Modern)
                    {
                        bool claimed=false;
                        for(int owner=0;owner<2;owner++)
                            using(new EditorGUI.DisabledScope(testRun.ArchiveBlock(i,owner)!=""))
                                if(GUILayout.Button(testRun.Offers[i].Name+" → "+testRun.BoundAi(owner)))
                                { RunCommand("claim/"+i+"/"+owner); claimed=true; break; }
                        if(claimed) break;
                    }
                    else if(GUILayout.Button("Take "+testRun.Offers[i].Name)) { RunCommand("take"+i); break; }
                }
                if(testRun.Modern && testRun.Offers.Count>0 && GUILayout.Button("Recycle")) RunCommand("recycle");
                command=EditorGUILayout.TextField("路线指令",command);
                if(GUILayout.Button("Execute")) RunCommand(command);
            }
            EditorGUILayout.HelpBox(report,MessageType.None);
            EditorGUILayout.EndScrollView();
        }
    }
}
