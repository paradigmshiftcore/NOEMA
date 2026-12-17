using System;
using System.IO;
using NUnit.Framework;

using UnityEngine;
using NOEMA.Dive;
using NOEMA.Combat;
using System.Collections.Generic;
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
        public void IconStrokeStaysAnchoredInScaledViewport()
        {
            var viewport=Matrix4x4.TRS(new Vector3(110,0,0),Quaternion.identity,Vector3.one*(1316f/720));
            var pivot=new Vector3(1027,223,0);
            var matrix=DivePanel.LocalRotation(viewport,pivot,90);
            var expected=viewport.MultiplyPoint3x4(pivot+Vector3.up*16);
            Assert.Less(Vector3.Distance(expected,matrix.MultiplyPoint3x4(pivot+Vector3.right*16)),.001f);
        }

        [Test]
        public void LayeredArtRequiresExplicitTextureMapping()
        {
            const string key="Battle/Characters/Rei";
            var library=ScriptableObject.CreateInstance<ArtLibrary>();
            var texture=new Texture2D(1,1);
            try
            {
                var provider=new ArtProvider(library);
                Assert.IsNull(provider.Get<Texture2D>(key,"Library/"+key));
                typeof(ArtLibrary).GetField("entries",System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                    .SetValue(library,new[]{new ArtLibrary.Entry{key=key,asset=texture}});
                Assert.AreSame(texture,provider.Get<Texture2D>(key,"Library/"+key));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(texture);
                UnityEngine.Object.DestroyImmediate(library);
            }
        }

        [Test]
        public void PreviewUsesLiveCastRulesWithoutConsumingHandOrTrace()
        {
            var b=new Battle(42,1000,20,0,980,1000,new HashSet<Mod>{Mod.Echo,Mod.Boost});
            var c=b.Front.Hand[0];
            b.Front.Field=true;
            var future=b.Preview(0,c,0);
            Assert.AreEqual(6,future.Front.Resource);
            Assert.AreEqual(0,b.Front.Resource);
            Assert.AreEqual(0,b.Trace.Count);
            Assert.AreEqual(4,b.Energy);
            Assert.IsTrue(b.Play(c.Id));
            b.Front.AttackBonus=20;
            var release=b.Front.Hand[0];
            future=b.Preview(0,release,2);
            Assert.AreEqual(622,future.Enemy);
            Assert.AreEqual(1000,b.Enemy);
            Assert.IsTrue(b.Play(release.Id));
            Assert.AreEqual(b.Enemy,future.Enemy);
            Assert.AreEqual(b.Front.Heat,future.Front.Heat);
            var shield=b.Preview(1,b.Team[1].Hand[0],0);
            Assert.AreEqual(152,shield.Team[0].Shield);
            Assert.AreEqual(0,b.Team[0].Shield);
            Assert.AreEqual(0,b.Active);
            Assert.IsTrue(b.Swap());
            Assert.IsTrue(b.Play(b.Front.Hand[0].Id,0));
            Assert.AreEqual(b.Team[0].Shield,shield.Team[0].Shield);
        }

        [Test]
        public void PreviewCapsRepairAndDamageAndRejectsInvalidTargets()
        {
            var b=new Battle(42,40,10,1,981,1000,new HashSet<Mod>());
            b.Front.Resource=75;
            var repair=new Card(98,9,false,false,false,false);
            b.Front.Hand.Add(repair);
            Assert.IsNull(b.Preview(1,repair,1));
            var next=b.Preview(1,repair,0);
            Assert.AreEqual(1000,next.Team[0].Hp);
            Assert.AreEqual(25,next.Front.Resource);
            Assert.AreEqual(75,b.Front.Resource);
            Assert.AreEqual(981,b.Team[0].Hp);
            var counter=b.Front.Hand[1];
            Assert.AreEqual(0,b.Preview(1,counter,2).Enemy);
            Assert.AreEqual(40,b.Enemy);
        }

        [Test]
        public void CameraTravelsLaterallyAndFanUsesRotatedHitBoxes()
        {
            Assert.Greater(ShoulderStage.Rail(0).x-ShoulderStage.Rail(1).x,2);
            Assert.Less(ShoulderStage.Rail(.5f).z,ShoulderStage.Rail(0).z);
            var left=new Rect(335,510,82,190);
            Assert.IsTrue(DivePanel.InCard(left,left.center));
            Assert.IsFalse(DivePanel.InCard(left,new Vector2(336,511)));
        }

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
                
                
                void DragFirst(int who,int x,int y)
                {
                    var r=window.Panel.HandRect(who,0,run.Fight.Team[who].Hand.Count);
                    window.Drag((int)r.center.x,(int)r.center.y,x,y);
                }
                DragFirst(1,90,515);
                Assert.AreEqual(1,run.Fight.Active);
                Assert.AreEqual(150,run.Fight.Team[0].Shield);
                DragFirst(0,980,210);
                Assert.AreEqual(3,run.Fight.Energy);
                DragFirst(0,480,235);
                Assert.AreEqual(0,run.Fight.Active);
                Assert.AreEqual(3,run.Fight.Front.Resource);
                DragFirst(0,90,515);
                Assert.AreEqual(2,run.Fight.Energy);
                DragFirst(0,480,235);
                Assert.AreEqual(195,run.Fight.Enemy);
                Assert.AreEqual(0,run.Fight.Energy);
            }
            finally {  File.Delete(file); File.Delete(file+".bak"); }
        }
    }
}
