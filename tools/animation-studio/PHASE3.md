# Phase 3: local web editor
Install with python -m pip install -r requirements-web.txt.
Set NOEMA_POSE_MODEL to an absolute path to a downloaded MediaPipe Pose Landmarker task model.
Run from this directory: python -m uvicorn webapp:app --host 127.0.0.1 --port 8765
Open http://127.0.0.1:8765.
Import a local video and extract landmarks, or load existing motion JSON. Import a matching unconstrained Spine 4.2 rig and edit bone mapping. Download rotation-only JSON and inspect endpoint diagnostics. The reconstruction panel creates requests, not images.
Use only on loopback; no authentication, job queue, production upload protection, or cloud provider. The overlay is a pose diagnostic, not a Spine runtime preview. Video timing assumes constant FPS. Imported motion must correspond to the same source video and dimensions. No manual keyframe editing yet. No actual character assets committed.
