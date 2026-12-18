# NOEMA Animation Studio — initial prototype
Python 3.11 CLI for extracting MediaPipe pose landmarks from MP4 and retargeting projected segment angles to an existing simple Spine 4.2 skeleton. Part-level reconstruction decision module is independent; it does not generate artwork yet.

Install: python -m pip install -r requirements.txt

Download a compatible Pose Landmarker .task model from https://ai.google.dev/edge/mediapipe/solutions/vision/pose_landmarker

    python studio.py extract input.mp4 pose_landmarker_full.task motion.json
    python studio.py retarget motion.json rig.json mapping.json output.json --name idle

Mapping example: {"upper_arm_r":[12,14],"forearm_r":[14,16]}. Indices refer to MediaPipe landmarks. Rig bones must be parent-first and point along local +X; calibration is manual. Use an unconstrained unit-scale rig. Output preserves existing rig data and adds rotation timelines; existing animation of same name is replaced in output only. Missing observations hold previous rotation and are counted in QA report. No loop correction, weapon tracking, image reconstruction, atlas generation, or Spine editor validation yet. Anime rear-view detection may fail. Run tests with python -m unittest discover -v. Do not upload source art or video to the public repository.
