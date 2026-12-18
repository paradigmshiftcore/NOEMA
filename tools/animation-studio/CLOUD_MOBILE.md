# Mobile-first cloud animation studio
Goal: user supplies character illustration and motion video from a phone; no personal computer or local Spine editor required. This is a roadmap, not a deployed service.
## Architecture
Responsive authenticated web client; private object storage with signed uploads; durable job database and queue; GPU worker for pose, segmentation, masked high-resolution reconstruction and multi-view parts; CPU worker for rigging and export; browser Spine Web Runtime matching exported skeleton version and license. Keep assets private despite public source repo. No secrets in Git. Never expose existing unauthenticated local FastAPI app publicly.
## Workflow
Upload illustration and video, select loop/action, submit job, track progress, review uncertain reconstructed regions, preview original alongside actual skeletal render, submit natural-language targeted corrections, download ZIP containing JSON/atlas/PNG and QA report. Preserve unaffected parts, reconstruct cropped sword and hidden surfaces, generate only required new views. Maintain versioned reusable character library. Support phone touch controls, zoom, scrub, playback speed, loop and transparent background.
## Native project
Editable .spine export is conditional on a licensed compatible Spine editor/CLI running on a supported worker OS and verified import/save workflow. Do not claim JSON is a .spine file. Runtime preview requires applicable Spine runtime license. No need for user to open editor if server workflow is licensed and validated.
## Deployment gates
Authentication and per-user access checks, signed private storage, upload limits, queue cancellation/retries, GPU budget limits, no public asset URLs, retention/deletion controls, model licensing, real render validation. Frontend may use Vercel; long GPU jobs must run on separate workers, not synchronous serverless requests. Choose provider and budget before provisioning paid resources.
## Acceptance
From a mobile browser upload both files, close browser, reopen and recover job, review actual skeleton render, request a local correction, download valid assets, verify in matching Spine runtime. Report unsupported poses and inferred art instead of pretending success.
