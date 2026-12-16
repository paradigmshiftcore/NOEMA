using UnityEngine;
using UnityEditor;
using NOEMA.Combat;
using NOEMA.Dive;

namespace NOEMA.Editor
{
    /// <summary>在独立试算会话中检查推荐指令组合，无需启动场景。</summary>
    public sealed class BuildPreview : EditorWindow
    {
        int who, profile;
        Vector2 scroll;
        Expedition session;

        [MenuItem("Tools/NOEMA/机体构筑预览")]
        static void Open()=>GetWindow<BuildPreview>("机体构筑预览");

        void Refresh()
        {
            session=new Expedition(42,false,who);
            session.Act("prepare");
            if(profile!=0) session.Act($"build/{who}/profile/{profile}");
            session.Act($"build/{who}/preset/1");
        }

        void OnGUI()
        {
            EditorGUI.BeginChangeCheck();
            who=GUILayout.Toolbar(who,new[]{"白夜","艾吉斯"});
            profile=GUILayout.Toolbar(profile,Loadout.Profiles);
            if(EditorGUI.EndChangeCheck() || session==null || GUILayout.Button("重新加载推荐组合")) Refresh();
            var b=session.Builds[who];
            EditorGUILayout.HelpBox($"试算不会写入存档    {b.Storage}/{b.Capacity} GB    {b.Power}/{b.Supply} W",MessageType.Info);
            scroll=EditorGUILayout.BeginScrollView(scroll);
            foreach(var c in b.Owned)
            {
                EditorGUILayout.LabelField(c.Name+"    "+Loadout.Effect(c,who),EditorStyles.boldLabel);
                if(c.Equipped)
                {
                    if(GUILayout.Button("卸载")) session.Act($"build/{who}/off/{c.Serial}");
                }
                else for(int i=0;i<8;i++)
                {
                    if(b.Check(c,i)!="") continue;
                    if(GUILayout.Button(c.Type==Mod.Regen?"全局搭载":$"搭载至 {i+1} · {b.NativeCard(i).Name}"))
                        session.Act($"build/{who}/{i}/{c.Serial}");
                    if(c.Type==Mod.Regen) break;
                }
            }
            EditorGUILayout.Space();
            foreach(var card in b.Deck())
                EditorGUILayout.HelpBox($"#{card.Id}   {card.Name}    {card.Cost} Wh    {card.Heat}°C\n{card.Description}",MessageType.None);
            EditorGUILayout.EndScrollView();
        }
    }
}

