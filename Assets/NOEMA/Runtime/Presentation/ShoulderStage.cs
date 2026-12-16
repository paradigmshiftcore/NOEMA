using UnityEngine;
using NOEMA.Combat;

namespace NOEMA.Presentation
{
    // Each root is a stationary world-space socket for the future Spine renderer.
    internal sealed class ShoulderStage
    {
        readonly GameObject root=new GameObject("NOEMA • Battle stage");
        readonly Camera lens;
        readonly RenderTexture output;
        readonly Transform[] slots=new Transform[2];
        readonly SpriteRenderer[] bodies=new SpriteRenderer[2], enemies=new SpriteRenderer[3];
        readonly System.Collections.Generic.List<Sprite> sprites=new System.Collections.Generic.List<Sprite>();
        readonly Vector3 enemyAnchor=new Vector3(6.45f,1.3f,9);
        readonly Transform petals;
        readonly Vector3[] offsets=new Vector3[2];
        float time;
        int lastFrame=-1;

        Transform Node(string name,Transform parent,Vector3 pos)
        {
            var go=new GameObject(name){layer=31};
            go.transform.SetParent(parent,false);
            go.transform.localPosition=pos;
            return go.transform;
        }

        SpriteRenderer Plane(string name,Transform parent,Texture2D image,Vector3 pos,float height,int cell=0,int count=1)
        {
            var mesh=Node(name,parent,pos).gameObject.AddComponent<SpriteRenderer>();
            if(image==null) return mesh;
            float w=image.width/(float)count;
            var sprite=Sprite.Create(image,new Rect(cell*w,0,w,image.height),new Vector2(.5f,.5f),
                image.height/height,0,SpriteMeshType.FullRect);
            sprites.Add(sprite);
            mesh.sprite=sprite;
            return mesh;
        }

        internal ShoulderStage(Texture2D background,Texture2D forms,Texture2D[] actors,Texture2D leaves,CharacterArtProfile[] profiles=null,BackgroundArtProfile scene=null)
        {
            root.transform.position=new Vector3(0,1000,0);
            lens=Node("Shoulder camera",root.transform,Vector3.zero).gameObject.AddComponent<Camera>();
            lens.enabled=false;
            lens.cullingMask=1<<31;
            lens.clearFlags=CameraClearFlags.SolidColor;
            lens.backgroundColor=new Color(.1f,.1f,.16f);
            lens.fieldOfView=45;
            lens.aspect=16f/9;
            lens.farClipPlane=80;
            output=new RenderTexture(1600,900,24){name="NOEMA • Stage"};
            lens.targetTexture=output;
            Plane("Horizon",root.transform,background,scene!=null?scene.position:new Vector3(4,-1.1f,34),scene!=null?Mathf.Max(.01f,scene.height):35).sortingOrder=-10;
            for(int i=0;i<3;i++)
                enemies[i]=Plane("Enemy "+i,root.transform,forms,enemyAnchor,4.7f+i*.86f,i,3);
            for(int i=0;i<2;i++)
            {
                slots[i]=Node(i==0?"REI-07":"AEGIS-01",root.transform,
                    i==0?new Vector3(0,-.62f,0):new Vector3(-2.15f,-.24f,.76f));
                var profile=profiles?[i];
                offsets[i]=profile!=null?profile.battleOffset:Vector3.zero;
                float height=profile!=null && profile.battleHeight>0?profile.battleHeight:(i==0?3.85f:3.14f);
                bodies[i]=Plane("Idle",slots[i],actors[i],offsets[i],height);
                bodies[i].sortingOrder=2;
            }
            var fg=Plane("Petals",root.transform,leaves,new Vector3(.5f,.92f,-1),4.9f);
            fg.sortingOrder=5;
            petals=fg.transform;
        }

        internal static Vector3 Rail(float t)=>new Vector3(.86f-2.04f*t,.08f+.12f*Mathf.Sin(t*Mathf.PI),
            -3.72f+.65f*t-.76f*Mathf.Sin(t*Mathf.PI));

        internal Texture Render(Battle b,int kind,float t,bool pause,float[] cast,float[] hit)
        {
            if(Time.frameCount==lastFrame) return output;
            lastFrame=Time.frameCount;
            if(!pause) time+=Time.unscaledDeltaTime;
            lens.transform.localPosition=Rail(t);
            lens.transform.localRotation=Quaternion.Euler(0,7.3f*t,0);
            for(int i=0;i<3;i++)
            {
                enemies[i].enabled=i==kind;
                enemies[i].transform.localPosition=enemyAnchor+Vector3.up*(.06f*Mathf.Sin(time*1.3f));
                enemies[i].color=hit[2]>Time.unscaledTime?new Color(1,.6f,.6f):Color.white;
            }
            for(int i=0;i<2;i++)
            {
                bodies[i].enabled=b.Team[i].Hp>0 && b.Team[i].Frame.DemoPlayable;
                float phase=Mathf.Clamp01((cast[i]-Time.unscaledTime)/.22f);
                float pulse=Mathf.Sin(phase*Mathf.PI);
                bodies[i].transform.localPosition=offsets[i]+new Vector3(0,.012f*Mathf.Sin(time*2.3f+i),0)+
                    new Vector3(.14f,.015f,.19f)*pulse;
                float away=Mathf.Abs(i-t);
                bodies[i].sortingOrder=away<.5f?3:2;
                Color tint=hit[i]>Time.unscaledTime?new Color(1,.72f,.72f):Color.white;
                tint.a=1-Mathf.SmoothStep(0,i==0?1:.65f,Mathf.InverseLerp(.4f,.96f,away));
                bodies[i].color=tint;
            }
            petals.localPosition=new Vector3(.45f+.18f*Mathf.Sin(time*.6f),.92f+.04f*Mathf.Cos(time),-1);
            lens.Render();
            return output;
        }

        internal void Dispose()
        {
            lens.targetTexture=null;
            output.Release();
            Object.Destroy(output);
            foreach(var sprite in sprites) Object.Destroy(sprite);
            Object.Destroy(root);
        }
    }
}
