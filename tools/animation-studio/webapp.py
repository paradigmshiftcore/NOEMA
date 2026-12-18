"""Local-only editor API. No cloud uploads or generation."""
import json
import os
from pathlib import Path
from tempfile import TemporaryDirectory
from fastapi import FastAPI, UploadFile, File, HTTPException
from fastapi.responses import HTMLResponse
from pydantic import BaseModel
from studio import extract,retarget
from parts import Observation
from reconstruction import requests
from loopqa import inspect

app=FastAPI(title="NOEMA Animation Studio")
MAX_BYTES=100*1024*1024

@app.get("/",response_class=HTMLResponse)
def index():
    return Path(__file__).with_name("editor.html").read_text(encoding="utf-8")

@app.post("/api/extract")
def extract_video(video:UploadFile=File(...)):
    model=os.environ.get("NOEMA_POSE_MODEL")
    if not model or not Path(model).is_file():
        raise HTTPException(503,"Set NOEMA_POSE_MODEL to a local Pose Landmarker .task file")
    with TemporaryDirectory() as d:
        p=Path(d)/"input.mp4"
        size=0
        with p.open("wb") as f:
            while chunk:=video.file.read(1024*1024):
                size+=len(chunk)
                if size>MAX_BYTES: raise HTTPException(413,"Video exceeds 100 MiB")
                f.write(chunk)
        try: return extract(p,model)
        except (ValueError,RuntimeError) as e: raise HTTPException(422,str(e)) from e

class RetargetInput(BaseModel):
    motion:dict
    rig:dict
    mapping:dict[str,tuple[int,int]]
    name:str="idle"

@app.post("/api/retarget")
def convert(data:RetargetInput):
    try:
        if any(min(pair)<0 or max(pair)>32 for pair in data.mapping.values()):
            raise ValueError("Landmark indices must be 0–32")
        rig,qa=retarget(data.motion,data.rig,data.mapping,data.name)
        tracks=rig["animations"][data.name]["bones"]
        qa["rotation_endpoint_diagnostics"]={k:inspect(v["rotate"]) for k,v in tracks.items() if len(v["rotate"])>=3}
        return {"rig":rig,"qa":qa}
    except (ValueError,KeyError,TypeError,IndexError) as e:
        raise HTTPException(422,str(e)) from e

class PlanInput(BaseModel):
    observations:list[dict]
    inputs:dict

@app.post("/api/plan")
def plan(data:PlanInput):
    try: return {"requests":requests([Observation(**o) for o in data.observations],data.inputs)}
    except (ValueError,KeyError,TypeError) as e: raise HTTPException(422,str(e)) from e
