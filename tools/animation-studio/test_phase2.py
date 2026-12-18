import tempfile
import unittest
from pathlib import Path
from library import Asset,Library
from reconstruction import requests,weapon_tip
from parts import Observation
from loopqa import close,inspect

class Phase2(unittest.TestCase):
    def test_library(self):
        with tempfile.TemporaryDirectory() as d:
            p=Path(d)/"arm.png"; p.touch()
            lib=Library(Path(d)/"assets.db")
            lib.add(Asset("a","rei","arm",359,"grip",str(p),0,0,True))
            self.assertEqual(lib.find("rei","arm",1,"grip").asset_id,"a")
            self.assertIsNone(lib.find("rei","head",1,"grip"))
    def test_local(self):
        r=requests([Observation("head",1),Observation("arm",1,changed=True)],{"arm":{"reference":"arm.png","mask":"mask.png","target_angle":45}})
        self.assertEqual(len(r),1)
        self.assertEqual(r[0]["part_id"],"arm")
    def test_tip(self):
        self.assertTrue(weapon_tip((5,5),(8,5),10,10,10)["outside"])
    def test_loop(self):
        keys=[{"time":i/10,"value":i/10} for i in range(11)]
        out,report=close(keys)
        self.assertAlmostEqual(report["angle_gap_deg"],0)
        self.assertLess(report["velocity_gap_deg_s"],inspect(keys)["velocity_gap_deg_s"]+1)
