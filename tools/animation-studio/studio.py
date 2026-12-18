"""NOEMA motion prototype. Python 3.11; Spine 4.2 rotation timelines."""
import argparse
import json
import math
from pathlib import Path

def angle(a,b):
    return math.degrees(math.atan2(a[1]-b[1], b[0]-a[0]))

def wrap(x):
    return (x+180)%360-180

def extract(video, model):
    import cv2
    import mediapipe as mp
    from mediapipe.tasks import python
    from mediapipe.tasks.python import vision
    cap=cv2.VideoCapture(str(video))
    fps=cap.get(cv2.CAP_PROP_FPS)
    if not cap.isOpened() or fps<=0:
        cap.release()
        raise ValueError("Unreadable video or invalid FPS")
    frames=[]
    opts=vision.PoseLandmarkerOptions(base_options=python.BaseOptions(model_asset_path=str(model)),running_mode=vision.RunningMode.VIDEO)
    try:
        with vision.PoseLandmarker.create_from_options(opts) as detector:
            while True:
                ok,img=cap.read()
                if not ok: break
                t=len(frames)/fps
                h,w=img.shape[:2]
                rgb=cv2.cvtColor(img,cv2.COLOR_BGR2RGB)
                result=detector.detect_for_video(mp.Image(image_format=mp.ImageFormat.SRGB,data=rgb),round(t*1000))
                points=[[p.x*w,p.y*h,p.visibility,p.z*w] for p in result.pose_landmarks[0]] if result.pose_landmarks else []
                frames.append({"time":t,"points":points})
    finally:
        cap.release()
    if not frames: raise ValueError("No decoded frames")
    return {"fps":fps,"frames":frames}

def retarget(motion, rig, mapping, name, alpha=.35, confidence=.6):
    if not 0<alpha<=1: raise ValueError("alpha must be in (0,1]")
    bones={b["name"]:b for b in rig["bones"]}
    if set(mapping)-bones.keys(): raise ValueError("Unknown mapped bone")
    # Mapping uses absolute projected segment angles; parent must also be mapped
    # or remain in its setup pose. Only ordinary transform inheritance supported.
    if any(b.get("inherit","normal")!="normal" or b.get("transform","normal")!="normal" or b.get("scaleX",1)!=1 or b.get("scaleY",1)!=1 or b.get("shearX",0)!=0 or b.get("shearY",0)!=0 for b in bones.values()):
        raise ValueError("Prototype requires normal inheritance, unit scale and zero shear")
    if any(rig.get(k) for k in ("ik","transform","path","physics")):
        raise ValueError("Constrained rigs require a dedicated solver")
    tracks={k:[] for k in mapping}
    prev={}
    missing={k:0 for k in mapping}
    for frame in motion["frames"]:
        world={}
        for k,b in bones.items():
            parent=world.get(b.get("parent"),0)
            rest=b.get("rotation",0)
            local=rest
            if k in mapping:
                i,j=mapping[k]
                p=frame["points"]
                if len(p)>max(i,j) and min(p[i][2],p[j][2])>=confidence and math.dist(p[i][:2],p[j][:2])>1:
                    target=wrap(angle(p[i],p[j])-parent-rest)
                    old=prev.get(k,target)
                    delta=old+alpha*wrap(target-old)
                else:
                    missing[k]+=1
                    delta=prev.get(k,0)
                prev[k]=delta
                local+=delta
                tracks[k].append({"time":frame["time"],"value":delta})
            world[k]=parent+local
    if any(n==len(motion["frames"]) for n in missing.values()):
        raise ValueError("At least one mapped bone has no reliable observations")
    rig.setdefault("animations",{})[name]={"bones":{k:{"rotate":v} for k,v in tracks.items()}}
    return rig,{"missing_frames":missing,"frame_count":len(motion["frames"]),"loop_validated":False}

def main():
    p=argparse.ArgumentParser()
    sub=p.add_subparsers(dest="cmd",required=True)
    e=sub.add_parser("extract")
    for key in ("video","model","output"): e.add_argument(key,type=Path)
    r=sub.add_parser("retarget")
    for key in ("motion","rig","mapping","output"): r.add_argument(key,type=Path)
    r.add_argument("--name",default="idle")
    a=p.parse_args()
    if a.cmd=="extract": result=extract(a.video,a.model)
    else:
        load=lambda x:json.loads(x.read_text(encoding="utf-8"))
        result,report=retarget(load(a.motion),load(a.rig),load(a.mapping),a.name)
        a.output.with_suffix(".qa.json").write_text(json.dumps(report,indent=2))
    a.output.write_text(json.dumps(result,indent=2),encoding="utf-8")

if __name__=="__main__": main()
