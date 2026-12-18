# Phase 2 — local asset planning and rotation QA
library.py: SQLite approved attachment catalog with circular angle matching. Local files only; approval is explicit. Does not inspect artwork or validate mesh topology.
reconstruction.py: creates masked generation requests only for affected parts; no image provider connected. Weapon tip extrapolation requires manually supplied handle, blade point and projected length. Not automatic detection.
loopqa.py: rotation-only endpoint diagnostics and bounded cubic drift correction. Requires a true cycle endpoint; velocity is approximate after sampling. Not a full seamless-loop guarantee and not automatically applied to exports.
Run python -m unittest discover -v. Next integrate these modules into a UI and provider-backed workflow, add mask compositing that preserves unmasked pixels, validate actual Spine renders and test with local character assets.
