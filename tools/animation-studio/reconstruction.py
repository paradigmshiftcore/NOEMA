"""Explicit local generation requests. No provider is implicitly invoked."""
from dataclasses import dataclass,asdict
from parts import Observation,Action,decide

@dataclass(frozen=True)
class Request:
    part_id:str
    action:str
    reference:str
    mask:str
    target_angle:float
    target_pixels:int
    preserve_unmasked:bool=True

def requests(observations, inputs):
    result=[]
    for o in observations:
        action=decide(o)
        if action not in (Action.COMPLETE,Action.GENERATE): continue
        data=inputs[o.part_id]
        if not data.get("reference") or not data.get("mask"):
            raise ValueError("Local generation requires reference and explicit mask")
        pixels=int(data.get("target_pixels",2048))
        if pixels<=0: raise ValueError("Invalid resolution")
        result.append(asdict(Request(o.part_id,action.value,data["reference"],data["mask"],float(data["target_angle"]),pixels)))
    return result

def weapon_tip(handle,visible_blade,projected_length,width,height):
    """Extrapolate straight blade from annotated points, not a detector.
    Length must come from calibrated projected geometry, not physical length.
    """
    import math
    dx=visible_blade[0]-handle[0]; dy=visible_blade[1]-handle[1]
    norm=math.hypot(dx,dy)
    if norm<=0 or projected_length<norm or width<=0 or height<=0:
        raise ValueError("Invalid blade geometry")
    tip=(handle[0]+dx/norm*projected_length,handle[1]+dy/norm*projected_length)
    return {"tip":tip,"outside":not(0<=tip[0]<width and 0<=tip[1]<height),"inferred":True}
