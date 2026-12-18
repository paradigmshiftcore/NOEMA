"""Conservative part-level reconstruction planner; no fake image generation."""
from dataclasses import dataclass
from enum import Enum

class Action(str,Enum):
    REUSE="reuse"
    TRANSFORM="transform"
    DEFORM="deform"
    EXISTING_VIEW="existing_view"
    COMPLETE="complete_missing_surface"
    GENERATE="generate_local_view"
    REVIEW="manual_review"

@dataclass(frozen=True)
class Observation:
    part_id:str
    confidence:float
    changed:bool=False
    missing_surface:bool=False
    planar:bool=False
    mesh_sufficient:bool=False
    compatible_view:str|None=None

def decide(o:Observation):
    if o.confidence<.6: return Action.REVIEW
    if o.missing_surface: return Action.COMPLETE
    if not o.changed: return Action.REUSE
    if o.planar: return Action.TRANSFORM
    if o.mesh_sufficient: return Action.DEFORM
    if o.compatible_view: return Action.EXISTING_VIEW
    return Action.GENERATE

def plan(observations):
    return {o.part_id:decide(o).value for o in observations}
