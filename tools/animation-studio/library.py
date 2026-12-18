"""Local approved attachment catalog. Assets remain outside Git."""
import sqlite3
import math
from pathlib import Path
from contextlib import closing
from dataclasses import dataclass, asdict

@dataclass(frozen=True)
class Asset:
    asset_id:str
    character:str
    part:str
    angle:float
    pose:str
    path:str
    pivot_x:float
    pivot_y:float
    approved:bool=False

class Library:
    def __init__(self, db):
        self.db=str(db)
        with closing(sqlite3.connect(self.db)) as c, c:
            c.execute("""CREATE TABLE IF NOT EXISTS assets (
                asset_id TEXT PRIMARY KEY, character TEXT NOT NULL,
                part TEXT NOT NULL, angle REAL NOT NULL, pose TEXT NOT NULL,
                path TEXT NOT NULL, pivot_x REAL NOT NULL, pivot_y REAL NOT NULL,
                approved INTEGER NOT NULL CHECK(approved IN (0,1)))""")
    def add(self,a):
        if not Path(a.path).is_file(): raise FileNotFoundError(a.path)
        if not all(math.isfinite(x) for x in (a.angle,a.pivot_x,a.pivot_y)):
            raise ValueError("Nonfinite geometry")
        with closing(sqlite3.connect(self.db)) as c,c:
            c.execute("INSERT INTO assets VALUES (?,?,?,?,?,?,?,?,?)",tuple(asdict(a).values()))
    def find(self,character,part,angle,pose,tolerance=12):
        with closing(sqlite3.connect(self.db)) as c:
            rows=c.execute("SELECT * FROM assets WHERE character=? AND part=? AND pose=? AND approved=1",(character,part,pose)).fetchall()
        candidates=[Asset(*r) for r in rows if Path(r[5]).is_file()]
        distance=lambda a:abs((a.angle-angle+180)%360-180)
        return min((a for a in candidates if distance(a)<=tolerance),key=lambda a:(distance(a),a.asset_id),default=None)
