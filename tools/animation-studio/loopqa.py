"""Rotation-only loop diagnostics and optional cubic endpoint correction."""
import math
from studio import wrap

def unwrap(keys):
    if len(keys)<3: raise ValueError("Need at least three keys")
    t=[float(k["time"]) for k in keys]
    raw=[float(k["value"]) for k in keys]
    if not all(math.isfinite(x) for x in t+raw) or any(b<=a for a,b in zip(t,t[1:])):
        raise ValueError("Invalid timeline")
    v=[raw[0]]
    for a,b in zip(raw,raw[1:]): v.append(v[-1]+wrap(b-a))
    return t,v

def inspect(keys):
    t,v=unwrap(keys)
    start=(v[1]-v[0])/(t[1]-t[0])
    end=(v[-1]-v[-2])/(t[-1]-t[-2])
    return {"angle_gap_deg":abs(wrap(v[-1]-v[0])),"velocity_gap_deg_s":abs(end-start)}

def close(keys):
    """Correct endpoint angle and approximate velocity using cubic residual.
    Endpoint must represent the actual cycle boundary, not last sampled frame.
    Intended for small idle drift only; reject large corrections.
    """
    t,v=unwrap(keys)
    duration=t[-1]-t[0]
    gap=wrap(v[-1]-v[0])
    slope=(v[-1]-v[-2])/(t[-1]-t[-2])-(v[1]-v[0])/(t[1]-t[0])
    if abs(gap)>20 or abs(slope)*duration>90: raise ValueError("Large loop mismatch requires review")
    out=[]
    for k,x,y in zip(keys,t,v):
        u=(x-t[0])/duration
        correction=gap*(3*u*u-2*u*u*u)+slope*duration*(u*u*u-u*u)
        out.append({**k,"value":y-correction})
    return out,inspect(out)
