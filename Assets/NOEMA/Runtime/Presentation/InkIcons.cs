using UnityEngine;

namespace NOEMA.Presentation
{
    internal sealed partial class DivePanel
    {
        enum Symbol { Pause, Core, Blade, Shield, Bolt, Cards, Heat, Flask, Module, Arrow, Heal, Info, Gear, Power }
        // 24-unit line icons. Each group of four numbers is one stroke.
        static readonly int[][] strokes={
            new[]{7,3,7,21,17,3,17,21},
            new[]{12,1,23,12,23,12,12,23,12,23,1,12,1,12,12,1,12,8,12,16,9,12,15,12},
            new[]{4,20,19,5,8,13,16,5,16,5,22,2,22,2,19,9,19,9,11,16,4,11,13,20},
            new[]{2,5,12,2,12,2,22,5,22,5,20,15,20,15,12,22,12,22,4,15,4,15,2,5,12,5,12,18},
            new[]{14,1,4,14,4,14,12,14,12,14,9,23,9,23,21,9,21,9,13,9,13,9,14,1},
            new[]{2,6,2,21,2,21,16,21,6,2,21,2,21,2,21,17,21,17,6,17,6,17,6,2},
            new[]{12,1,9,9,9,9,6,6,6,6,3,15,3,15,6,21,6,21,16,22,16,22,21,15,21,15,12,1,12,12,12,19},
            new[]{7,2,17,2,9,2,9,10,9,10,2,21,2,21,22,21,22,21,15,10,15,10,15,2,6,15,18,15},
            new[]{6,6,18,6,18,6,18,18,18,18,6,18,6,18,6,6,12,1,12,9,12,15,12,23,1,12,9,12,15,12,23,12},
            new[]{4,4,12,12,12,12,4,20,12,4,20,12,20,12,12,20},
            new[]{12,3,12,21,3,12,21,12},
            new[]{12,3,12,6,12,9,12,21,9,9,12,9,8,21,16,21},
            new[]{12,0,12,5,12,19,12,24,0,12,5,12,19,12,24,12,3,3,7,7,17,17,21,21,3,21,7,17,17,7,21,3,6,6,18,6,18,6,18,18,18,18,6,18,6,18,6,6},
            new[]{12,1,12,13,7,5,3,9,3,9,3,17,3,17,8,22,8,22,16,22,16,22,21,17,21,17,21,9,21,9,17,5}
        };

        // Rotate in design coordinates before applying the viewport and any parent card transform.
        internal static Matrix4x4 LocalRotation(Matrix4x4 parent, Vector2 pivot, float degrees)
        {
            return parent * Matrix4x4.TRS(pivot, Quaternion.Euler(0,0,degrees), Vector3.one)
                * Matrix4x4.Translate(-pivot);
        }

        static void Icon(Symbol icon,float x,float y,float size,Color tint)
        {
            var path=strokes[(int)icon];
            var old=GUI.matrix;
            float unit=size/24;
            float width=Mathf.Max(1.3f,unit*(icon==Symbol.Pause || icon==Symbol.Heal?4:2));
            for(int i=0;i<path.Length;i+=4)
            {
                var a=new Vector2(x+path[i]*unit,y+path[i+1]*unit);
                var d=new Vector2(path[i+2]-path[i],path[i+3]-path[i+1])*unit;
                GUI.matrix=LocalRotation(old,a,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg);
                Box(a.x-width*.35f,a.y-width/2,d.magnitude+width*.7f,width,tint);
                GUI.matrix=old;
            }
        }
    }
}
