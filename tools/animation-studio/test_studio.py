import unittest
from studio import retarget,wrap
from parts import Observation,plan
class Tests(unittest.TestCase):
    def test_wrap(self):
        self.assertEqual(wrap(181),-179)
    def test_selective(self):
        self.assertEqual(plan([Observation("head",1),Observation("arm",1,changed=True)]),{"head":"reuse","arm":"generate_local_view"})
    def test_missing_sword(self):
        self.assertEqual(plan([Observation("sword",1,missing_surface=True)])["sword"],"complete_missing_surface")
    def test_rotation(self):
        rig={"bones":[{"name":"root"},{"name":"arm","parent":"root"}]}
        motion={"frames":[{"time":0,"points":[[0,0,1],[0,-10,1]]}]}
        out,qa=retarget(motion,rig,{"arm":[0,1]},"idle")
        self.assertEqual(out["animations"]["idle"]["bones"]["arm"]["rotate"][0]["value"],90)
        self.assertEqual(qa["missing_frames"]["arm"],0)
if __name__=="__main__": unittest.main()
