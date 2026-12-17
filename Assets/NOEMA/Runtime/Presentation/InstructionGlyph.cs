using UnityEngine;
using UnityEngine.UIElements;
namespace NOEMA.Presentation
{
    internal sealed class InstructionGlyph : VisualElement
    {
        readonly int code;
        readonly int variant;
        internal InstructionGlyph(int code,int variant)
        {
            this.code=code;this.variant=variant;
            style.height=150;style.flexShrink=0;pickingMode=PickingMode.Ignore;
            generateVisualContent+=Draw;
        }
        void Draw(MeshGenerationContext context)
        {
            float scale=Mathf.Min(contentRect.width,contentRect.height)/180f;
            if(scale<=0)return;
            var center=contentRect.center;
            var pen=context.painter2D;
            pen.lineWidth=1.2f;
            Vector2 P(float x,float y)=>center+new Vector2(x,y)*scale;
            void Circle(float radius,Color color)
            {
                pen.strokeColor=color;pen.BeginPath();pen.Arc(center,radius*scale,0,360);pen.Stroke();
            }
            void Path(params Vector2[] points)
            {
                if(points.Length<2)return;
                pen.BeginPath();pen.MoveTo(points[0]);for(int i=1;i<points.Length;i++)pen.LineTo(points[i]);pen.Stroke();
            }
            var ink=new Color32(169,198,219,255);
            Circle(72,new Color32(75,100,120,255));Circle(57,new Color32(94,119,139,255));
            pen.strokeColor=ink;
            int spokes=code==22?6:code==0?3:code==1?8:3+code%5;
            for(int i=0;i<spokes;i++)
            {
                float angle=(i*360f/spokes+variant*11f)*Mathf.Deg2Rad;
                Vector2 R(float x,float y)=>P(x*Mathf.Cos(angle)-y*Mathf.Sin(angle),x*Mathf.Sin(angle)+y*Mathf.Cos(angle));
                if(code==0||code==1||code==2||code==22)
                {
                    Path(R(0,-77),R(6,-49),R(0,-25),R(-6,-49),R(0,-77));Path(R(-11,-48),R(11,-48));
                }
                else Path(R(-12,-58),R(0,-73),R(12,-58),R(0,-30),R(-12,-58));
            }
            Path(P(0,-24),P(24,0),P(0,24),P(-24,0),P(0,-24));
            Circle(10,ink);
        }
    }
}
