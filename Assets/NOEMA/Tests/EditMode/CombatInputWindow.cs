using System;
using System.IO;
using NUnit.Framework;

using UnityEngine;
using NOEMA.Dive;
using NOEMA.Presentation;

namespace NOEMA.Tests
{
    internal sealed class CombatInputWindow
    {
        internal DivePanel Panel;
        
        internal void Pointer(EventType type,int x,int y)
        {
            Panel.HandleBattle(new Event {type=type,mousePosition=new Vector2(x,y),button=0},type);
        }
        internal void Drag(int x,int y,int endX,int endY)
        {
            Pointer(EventType.MouseDown,x,y);
            Pointer(EventType.MouseDrag,(x+endX)/2,(y+endY)/2);
            Pointer(EventType.MouseUp,endX,endY);
        }
    }
    internal class CombatInputTests
    {
        [Test]
        public void DragAcrossBothHandsAndTargets()
        {
            var file=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".save");
            var window=new CombatInputWindow();
            try
            {
                var run=new Expedition(42,false,0);
                run.Act("0a");
                window.Panel=new DivePanel(42,new SaveSlot(file));
                window.Panel.AttachTestRun(run);
                
                
                window.Drag(700,620,80,155);
                Assert.AreEqual(1,run.Fight.Active);
                Assert.AreEqual(150,run.Fight.Team[0].Shield);
                window.Drag(70,610,980,210);
                Assert.AreEqual(3,run.Fight.Energy);
                window.Drag(70,610,480,235);
                Assert.AreEqual(0,run.Fight.Active);
                Assert.AreEqual(3,run.Fight.Front.Resource);
                window.Drag(132,610,80,155);
                Assert.AreEqual(2,run.Fight.Energy);
                window.Drag(132,610,480,235);
                Assert.AreEqual(195,run.Fight.Enemy);
                Assert.AreEqual(0,run.Fight.Energy);
            }
            finally {  File.Delete(file); File.Delete(file+".bak"); }
        }
    }
}



