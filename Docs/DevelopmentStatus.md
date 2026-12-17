# V0.22 — Profile deployment and legacy inventory import (UNVERIFIED)

- Detached deployment capture validates two configured legacy frame slots and compiles candidate decks with adapters; not yet connected to expedition start or journal replay.
- Explicit completed-run procedural inventory import preserves IDs, rolls and levels, rejects cross-owner collisions and skips existing IDs. Home AI panel exposes import. Does not import mounts, legacy chips, or automatically settle rewards.
- Unity compilation and runtime verification remain pending. Next: locate actual run creation and replay paths, persist deployment and apply it consistently before first command.

## V0.21 cross-frame MOD design and preset foundation (UNVERIFIED)
- Approved design: AI owns MOD instances and immutable rolled values; Frame owns native instructions and resource mechanics; presets are keyed by owned AI and Frame IDs. Universal effects use existing compiler compatibility; adaptive effects require explicit authored mechanism adapters; exclusive effects reject incompatible cards. Never reroll or destroy MODs on switching. Preserve old mounts, restore chosen preset and revalidate card compatibility, storage, power and exclusive active usage before combat. No automatic fallback effect. Example names/numbers from design discussion are not production balance.
- Added shared procedural inventory to OwnedAI, BuildPreset with mount references, structural validation and transactional preset creation, FrameDetail build panel named preset creation with unfinished expedition lock. Existing journal inventory is not migrated. No adapter implementation, preset mount editing, active preset selection, or battle integration yet. Existing profile schema remains v1 with additive fields; old JSON loading needs Unity verification. No compile/tests.

## V0.21 player profile manager and home projection (UNVERIFIED)
- Added separate versioned owned-frame/AI profile and JSON persistence, plus transactional manager with detached snapshots, save-before-publish edits and caller-supplied expedition lock. HOME displays owned counts, FrameCatalog ownership, and frame AI candidates display profile bindings separately from expedition builds. No live binding buttons, startup-wide service, migration, preset or combat integration. Default profile is generated on read and persisted only on successful edit. Mobile file replacement and Unity compilation not verified.

## V0.21 explicit AI/frame identity foundation (UNVERIFIED)
- Added AiIdentity, AiCatalog and immutable FrameBinding. Loadout resolves AiId and FrameId from explicit legacy-default binding; HomeRoster reads that binding instead of duplicating slot-to-frame mapping. AI candidate browser exposes blockers and combined inventory totals. Existing two-slot native deck, resource rules, combat and journal remain unchanged. No independent owned instances, editable binding, persistence or new playable frames yet. No Unity compile or tests.

## V0.21 frame inventory integration (UNVERIFIED)
- Main is the development baseline. Frame tabs now include saved procedural MOD instances, rarity styling, mount status, combined storage/power budgets, compilation failure feedback and empty states. Card detail opened from FrameDetail returns to FrameDetail. Invalid AI lookup no longer falls back to another owner's deck. No new binding or save mutation; home remains read-only. No Unity compile or runtime verification. Remaining divergent feature branch not merged.

## V0.19 procedural instance detail routing (UNVERIFIED)
- Archive and instruction editor link to independent MODDetail using stable instance ID and owner index. Detail resolves latest snapshot and links enhancement/evolution/recompilation/salvage. Operation previews use selected instance, including actual level, maturity and detached rewrite simulation; no real charges or persistent mutation. Legacy selection clears procedural selection. Active-session back navigation and actual scene generation remain pending. No tests or compile.

## V0.19 reward page integration (UNVERIFIED)
- Modern independent Rewards page defaults to procedural offers, retains legacy fallback, resets selection when switching, guards null offers and validates recipient before displaying confirmation. Existing command and deterministic generation paths unchanged; mechanism preference still depends on expedition opt-in. Instruction detail improves wrapping and action labels. No tests, compile or scene generation.

## V0.19 loadout recovery and responsive hand (UNVERIFIED)
- Invalid mount combinations can be repaired by a single removal if the resulting snapshot validates; additions still require valid input. Detail page exposes valid recovery removals and collapses native reference. Multiple simultaneous invalid groups may still need explicit migration; command-layer recovery not verified. Battle separates owner status from wrapping card rows, shows permanent recursion, and uses denser compact cards with recursive pointer pass-through. No tests, compile or scene generation. Default reward entry unchanged.

## V0.19 build integration (UNVERIFIED)
- Compiler enforces one primary mechanism per card across registered native rewrites and field rewrites; relay, guard relay, spawn and routing remain extensions. Numeric affixes retain existing caps. Opt-in compatible rewards now prefer mechanism cores with a deterministic ordinary-core fallback; default numeric-only reward path unchanged for replay compatibility. Single-card detail exposes two selectable socket buttons and before/after energy and heat. Empty socket resets filters rather than assigning a physical slot. No tests or compile. Existing saved multi-primary builds may require migration; do not enable new rules on historical journals until compatibility is reviewed. Production reward entry remains opt-in.

## V0.19 typed Genesis derivatives (UNVERIFIED)
- Six new Genesis abilities generate native defense/cooling/strike/repair/impact cards with no inherited MODs. Existing shared per-owner spawn limiter retained; temporary cards may occupy a sixth hand slot, duplicate reserved IDs prevented. Field spawn also uses sixth slot. Thermal recovery now targets enemy; overflow repair accepts full-HP living allies. Cross-owner resource mismatch for REI-generated defense/cooling is acceptable because those native cards do not consume impact. Temporary repair still requires 50 impact. Values and overflow slot provisional. No tests or compile; reward entry unchanged.

## V0.19 advanced strike and recursion (UNVERIFIED)
- Five new definitions: strike.guard/future/relay, recovery.thermal, recursive.permanent. Permanent recursion is per pilot, once per turn on ordinary blade release, no stacking with half-retention; special release branches bypass it. Shield spending is not enemy absorption. Delayed strike uses bounded queue. Thermal recovery targeting/attack classification still needs integration review; reward entry unchanged. Values provisional; no tests or compile.

## V0.19 infinite field family completion (UNVERIFIED)
- Added recursive, thermal, energy and discard variants for code 4. Field state copied and reset per turn; energy uses actual native generation and existing refund cap; discard uses actual discarded hand count. Eight family directions now defined for code 4. Values provisional; no tests or compile. Production reward entry unchanged; generator already filters compatible cores. Full primary rewrite exclusivity remains pending.

## V0.19 concurrent timed programs and infinite field (UNVERIFIED)
- Distinct timed program kinds coexist; same kind refreshes two turns, deep copy of entries, independent expiry. Battle page displays timed summaries and shield response kind. Four code-4 variants guard/future/relay/spawn reuse existing systems; native field remains turn-limited and exhausts. Values provisional, relay/spawn may combine with field core, hand capacity applies. Remaining four families and permanent recursion pending. No tests or compile; reward pool unchanged.

## V0.19 timed programs (UNVERIFIED)
- Five timed abilities across recursion, repair, cooling and impact. Per-pilot single timed slot, latest installation replaces prior, two subsequent turn starts, copied with pilot. Discard checks actual turn-end discarded cards. Added bilingual timed and shield names and symmetric shield/utility compatibility. Values and shared-slot replacement provisional; not permanent programs, not yet shown in battle HUD. No tests or compile; reward pool unchanged.

## V0.19 shield response events (UNVERIFIED)
- Added per-pilot ShieldResponse state (one mode, latest arm replaces prior, copied with pilot). Five abilities across code 3/6: counter, break refund, carry. Enemy attack now subtracts actual absorbed shield before reset; surviving target counters for half absorption, break grants 1 Wh at next turn start, carry preserves half remaining shield. Existing enemy targeting unchanged. Shield responses expire at turn reset. Break refund shares next-turn shared refund count; legacy refund policy interaction pending. CHRONOS carry is an alternate direction to existing delayed defense, not a new family coverage. No tests or compile; names and reward pool pending.

## V0.19 AEGIS counter repair cooling (UNVERIFIED)
- Eight abilities: counter.guard/energy/relay, repair.retain/guard/future, cooling.guard/relay. Bounded queue now supports capped repair for living caster. Refund trace uses local source instead of mutating compiled card. Values provisional; repair still requires injured target and delayed repair targets caster. Relay variants reuse existing limiter; distinct relay display names pending. No tests or compile; production reward pool unchanged. Shield-hit/break event subsystem still pending.

## V0.19 recovery and AEGIS utility expansion (UNVERIFIED)
- Seven new abilities: recovery.retain/guard/energy/relay, defense.future, impact.future/guard. Reuses bounded delayed queue, shared refund policy and cooling relay. Utility modes mutually exclusive; relay remains extension. Values provisional, delayed shield targets caster. Reward pool unchanged. No tests or compile. Refund trace still uses legacy source for recovery.energy; full data-driven executor and final localization pending.

## V0.19 support rewrite expansion (UNVERIFIED)
- Six abilities added: release.spawn creates temporary blade generation via existing spawn limiter; recursive.guard +100 self shield, recursive.future +2 blades next turn, recursive.relay next other AI immediate attack +30%; aegis.refund returns one of three consumed blades, aegis.future schedules 100 self shield. Shared bounded queue supports shield payloads. Values provisional. Spawn is a temporary generation card rather than the originally proposed temporary attack; shared spawn limit and hand capacity remain. No tests or compile; reward pool unchanged.

## V0.19 delayed generation and convergence (UNVERIFIED)
- Shared bounded delayed queue supports resource payloads; generation.future schedules 3 blades next turn, capped by capacity and living owner. release.thermal spends up to 30 heat for +2 damage per degree; release.inverse uses missing blade capacity instead of consuming blades; release.relay arms next other AI immediate attack +30% once per turn. Thermal/inverse mutually exclusive with existing release transformations. Values provisional. Immediate attack relay excludes known non-immediate sandbox codes 13/16/17/18; remaining sandbox semantics need review. Dynamic bilingual names added. No tests or compile. Production reward availability not changed.

## V0.19 generation mechanism expansion (UNVERIFIED)
- Four code-0 generation cores: repeat +1 blade, thermal +3 blades/+12 heat, guard +25 self shield per actual blade, energy refund 1 Wh for at least 3 actual blades once per owner/turn under existing refund policy. Four mutually exclusive generation modes; existing discard/spawn/relay extensions remain separately compatible. Values provisional; no tests or compile. Delayed generation and dedicated ally attack relay for code 0 remain pending.

## V0.19 independent instruction detail (UNVERIFIED)
- Restored missing detail presenter, detached native/current/candidate comparison, family and compatibility filters, explicit mount/unmount confirmation and fresh validation. Deck overview routes procedural mounting to detail. Existing procedural upgrade controls in overview removed with old loop; restore in dedicated enhancement flow. Socket indicators remain informational; editor entry button provided. Scene generator already lists InstructionDetail; actual Unity scene generation and registration pending. No tests or compile.

## V0.19 card visual refinement (UNVERIFIED)
- Added scalable UI Toolkit glyph renderer and full-card header, property pills, bilingual variant names and socket indicators. No tests/compile. Final unique artwork, interactive sockets, independent editor and all-card mechanism matrix implementation remain pending. InstructionProperties.cs was not found at the queried path; existing property API retained without assuming its declaration location.

## V0.19 shared instruction presentation (UNVERIFIED)
- Added reusable UI Toolkit card view with compiled names, signed heat, properties and description; wired deck preview and simultaneous battle hands. Slot count currently reflects procedural mounts only; artwork, full bilingual variant names, independent detail scene and final layout remain pending. No tests or compilation.

## V0.19 opt-in playable field configuration (UNVERIFIED)
- Preparation command procedural/0/field/1 replaces native slot 5 with code 22; /0 restores code 4. Requires no procedural mounts and no legacy slot-5 mount. Command journal preserves explicit selection; default deck unchanged. Opt-in rewards generate against available native cards with rolled-rarity compatibility, not guaranteed recipient capacity or a field-specific drop. Workshop page exposes selection. No tests/compile; replay and full gameplay not verified. Existing reward UI remains alternate mode.

## V0.19 eight-family blade field handlers (UNVERIFIED)
- Added ECO, CHRONOS, GLITCH, NEXUS and GENESIS field modes, compiler rewrites, event hooks and per-AI program summary. Eight family variants now have source-level handlers. Code 22 still outside production decks; reward compatibility, replay migration, generic program architecture and UI refinement pending. No tests/compile; provisional balance.

## V0.19 persistent program and property compiler (UNVERIFIED)
- Added native code 22 eternal blade field (not inserted into production decks), persistent program state, three family rewrites and two property MODs, trait labels and turn-start execution. Existing code 4 unchanged. Values provisional. Production generation remains unchanged; new card deck selection, remaining five field variants, program UI and save migration pending. No tests or compile.

## V0.19 instruction property foundation (UNVERIFIED)
- Added independent instruction and MOD trait enums, typed trait patch validation, per-pilot card routing and unique activation ledger, deterministic draw-top priority and retain handling. Existing native code 4 remains exhaust and turn-only. No live MOD patch definitions or persistent programs yet; no tests/compile. Historical default routing preserved. Preview copies activation ledger; broader preview state isolation remains pending.

## Card relay system (UNVERIFIED)
- Added turn-local relay queue, migrated handoff shield, added next-other-AI attack amplification and next-card heat reduction, and exposed pending effects in page battle. No switch dependency. Provisional values, no tests/compile. Production drops, legacy IMGUI and enemy target policy still pending.

## Simultaneous AI hands correction (UNVERIFIED)
- User explicitly rejects switching as a gameplay mechanic. Page battle now exposes both hands and owner-addressed casts without swap; NEXUS handoff triggers on next other AI cast instead of switching. Legacy commands retained, enemy targeting unchanged pending decision, legacy IMGUI not migrated. No tests/compile. Handoff shield value and same-turn expiry provisional.

## V0.18 NEXUS and GENESIS cores (UNVERIFIED)
- Added swap.guard and blade.spawn catalog, registry and battle execution; all eight families now have at least one mechanism handler. Temporary native cards expire without entering persistent piles; voluntary swap and generation share per-owner turn ledger. Fixed delayed follow-up/refund attachment-order conflicts. Provisional values; production rewards unchanged, no tests/compile. UI, save migration and general dispatcher pending.

## V0.18 delayed and thermal mechanisms (UNVERIFIED)
- Added CHRONOS blade.delay and OVERDRIVE heat.strike definitions, compiler conflict checks, bounded battle-local delayed queue, next-turn resolution and heat consumption execution. Updated replacement description and battle feedback. Provisional values; production drops unchanged, no tests/compile. General event dispatcher, NEXUS/GENESIS mechanisms, UI queue preview and save migration pending.

## V0.18 discard trigger (UNVERIFIED)
- Added GLITCH blade.discard definition, registry attachment, battle-local per-owner/per-turn trigger ledger and turn-refresh discard resource hook. Replaced obsolete native attack text for blade.shield. Provisional two blades and budget 30; production rewards unchanged. No tests/compile. General event bus, delayed payloads, editor tooling and save migration pending.

## V0.18 typed mechanism registry (UNVERIFIED)
- Added typed trigger/operation registry, migrated five existing mechanism attachments, implemented blade.shield full attack-to-self-shield replacement and target validation, mutually exclusive modifier checks, and opt-in native-card-compatible generation/affix filtering. Production rewards unchanged. Trigger metadata is not a general event dispatcher; discard/delay/swap, editor tooling, dynamic replacement text and save migration remain pending. 30 shield per blade and budget 40 provisional. No tests/compile.

## V0.18 resource-loop mechanisms (UNVERIFIED)
- Added blade.recovery and impact.retain catalog definitions, compiler compatibility, and native execution. Actual consumed blades drive refund, using existing refund policy; impact retention is terminal. Mechanism labels no longer append an ambiguous numeric 1. Production rewards remain numeric-only; acquisition, trigger pipeline, save migration and balance remain pending. No tests/compile.

## V0.18 mechanism-first direction (UNVERIFIED)
- User prioritizes gameplay-changing MODs over numerical bonuses. Added opt-in blade retention, shield-to-impact and terminal 50% blade follow-up compilation. Retention does not stack with native Recursive; impact goes to caster and respects resource cap. Numeric-only production reward generation remains unchanged pending mechanism balance and acquisition policy. New values are provisional. No tests/compile.

## V0.18 reconstruction upgrade integration (UNVERIFIED)
- Added journal-command procedural upgrade at reconstruction only, using existing DATA costs and validating complete inventory/mount budgets before debit. Instruction editor exposes upgrade availability. Hardened AI profile restore for null records, invalid ranks and duplicate procedural IDs across owners. No tests/compile; save reader version migration, special events, permanent materials and durable rewrite transactions remain pending. No new material prices or inheritance policy introduced. Gate unchanged.

## V0.18 procedural UI integration (UNVERIFIED)
- Editable scene presenters now expose alternative numeric procedural rewards, recipient validation, procedural mount/unmount with compatibility reasons, combined budgets and compiled card preview, and read-only archive with AI/family/rarity filters and instance details. Rarity borders and family stripe reuse. Legacy reward mode remains default; no new reward probability policy. Fixed null saved archive navigation and same-page fallback. No tests/compile; save reader migration, special events, persistent material transactions, legacy UI parity and final mobile layout pending. Gate unchanged.

## V0.18 journal integration (UNVERIFIED)
- Added explicit procedural claim/mount/unmount commands in Expedition, deterministic alternative numeric reward, validated deck injection at battle creation, profile inventory carryover without mounts, and legacy archive capacity accounting. Existing reward UI remains unchanged; new commands not yet exposed. Journal replay is intended to reconstruct accepted commands, but save reader/version validation has not been verified or updated. Conservative legacy edit restriction when procedural inventory exists; unified editing, UI, reward persistence/version migration, events and material transactions pending. No tests/compile. Gate unchanged.

## V0.18 detached equipment and reward bridge (UNVERIFIED)
- Added serializable inventory/mount snapshot, ownership/duplicate/slot checks, actual AI storage and supply validation including legacy inventory, detached mount/unmount and compiled deck proposals. Numeric compiler accepts actual supply headroom and fixes heat compatibility order. Added deterministic numeric reward and archive proposals. Legacy/random mixing on the same card is conservatively rejected. No production Expedition caller, battle construction caller, durable save, reward consumption or UI integration yet; proposals alone do not prevent replay across snapshots. No tests/compile; gate unchanged.

## V0.18 numeric execution bridge and lab UI (UNVERIFIED)
- Opt-in ProceduralCardCompiler validates ownership, two instances, provisional 36 W cap and numeric compatibility; Battle.Play consumes optional damage/shield/resource modifiers, heat compiled on card. Legacy defaults zero. No production Loadout caller or reward/save migration; mechanism effects rejected. Numeric-only generation option and interactive lab candidate comparison, simulated DATA, accept/reject and upgrade wired to in-memory session. No persistent inventory mutation. Provisional caps 30% damage/shield and +2 resource require balance approval; actual AI supply/storage, trigger mechanisms, category weighting, event and durable economy integration pending. No tests or compilation; gate unchanged.

## V0.18 family extensions and progression (UNVERIFIED)
- Expanded candidate catalog to nine abilities covering eight families; separate mechanism extension slots, fixed mechanism counts, repeat/refund and repeat/copy synergy surcharges. Added detached upgrade/maturity/budget proposals and effect descriptors, plus isolated in-memory lab session with pending lock and DATA debit. No live combat handlers, actual inventory integration or durable transactions. Maturity/budget proposals require future material authorization; mechanism definitions and weights provisional. Category probability, trigger constraints across equipped MODs, compatibility, migration and event authorization pending. No tests or compilation; gate unchanged.

## V0.18 candidate generation (UNVERIFIED)
- Added versioned instance/affix DTO, four candidate-only numeric abilities, deterministic independent RNG, constrained weighted generator, duplicate/core/slot/budget and GB/W validation, and detached rewrite snapshot with cost and accept/reject. Lab preview displays generated sample and replacement candidate; no inventory writes.
- Provisional tier scaling, GB/W formulas and uniform ability selection are isolated implementation choices, not final balance. Four of eight families represented; extension/trigger/synergy/category weights, combat handlers, migration, actual authorization, atomic persistence and replay protection remain pending. Rewrite snapshot alone does not enforce persistent debit or prevent repeated Begin. No production drops or save changes. No tests/compile per user; gate unchanged. New script metadata pending.

## V0.18 procedural MOD foundation (UNVERIFIED)
- Approved GDD chapter 18 and technical plan chapter 11. Isolated ProceduralModRules implements rarity weights, quality weights, slot/budget checks, upgrade and rewrite costs. No changes to legacy Chip, combat, reward RNG or save schema.
- Four authored UXML layouts and scene generator entries; research and MOD detail open read-only rule previews. Existing instances have no assigned rarity; no actual edit, salvage, materials, event or persistent transaction. Scene generation/registration local; new asset metadata pending. No compilation/tests; gate unchanged. Next: versioned instance DTO, deterministic constrained generator and compiler support, then transactions/events.

## Color system correction (UNVERIFIED)
- User clarified that colors identify protocol families and rarity, not UI pages. Removed runtime page theme assignment and page-specific USS rules; retained family markers and shared UI theme. GDD updated. Rarity tiers/colors remain pending confirmation; no gameplay changes, tests or compilation.

## V0.17 UX and protocol families (UNVERIFIED)

- User-approved design recorded in GDD chapter 17. HOME reduced to five primary destinations; AI detail links to read-only instruction archive. Added InstructionEditor and ProtocolCatalog (24 layouts). Workshop/reconstruction share card-first editor, compatible owned MOD selection, effect/power preview, mount/unmount, opening priority and reconstruction-only improvement. Global Regen remains separate. Existing commands enforce permissions; HOME remains read-only pending persistence boundary decision. Hardware/training remain legacy; editor currently combines overview and detail in one scene, not final separate screens.
- Eight protocol families with display-only mapping for existing seven MOD types; family markers independent of 14 page accents. No new drop weights, rarity, affixes, hardware families or combat effects. Theme assigned at runtime; not all UI Builder previews show it. No tests or compilation; no gate increase. Local scene generation and registration required.

## Route, reward and workshop scene commands (UNVERIFIED)

- Map reads existing Domain nodes, seven layers, branches, cleared and CanEnter state; selection and explicit entry dispatch existing node IDs. Next IDs shown in details; graphical edges pending.
- Rewards select MOD then AI then confirm using ArchiveBlock and claim/index/frame. Capacity projection, incompatible-but-archivable state, existing recycle and legacy take commands retained. Battle settlement screen not yet ported.
- Workshop/reconstruction show real budgets and owned modules, deploy/leave, lead, preparation presets, unload, reconstruction upgrade/compress/optimize. Manual target mounting, hardware, training and profile selection remain legacy. UXML named controls added; dynamic rows remain code-created.
- No tests or compilation; no gate increase. Local scene generation/registration still required.

## Mobile battle and report binding (UNVERIFIED)

- Added retained-mode battle presenter using existing Battle.Block/Accepts and Expedition.Act command bridge. Active hand, target selection, swap, end turn, HP/shield/heat/resource, enemy intent and pile counts are bound. Report displays existing depth, wins and turns. Successful combat commands persist and route on phase change.
- Battle controls are dynamically generated; no drag gestures, art, animations or reusable card template yet. Map/rewards/workshop remain legacy fallback. No tests or compilation performed; no gate increase. Scene generation and registration remain local.

## Workshop and guarded node commands (UNVERIFIED)

- Added Workshop UXML and scene generator entry (22 layouts total), separated preparation from reconstruction. Workshop displays read-only roster and hands off full editing to legacy.
- Added phase-guarded command bridge to existing Expedition.Act and save flow. Encounter barrier/salvage, restoration fix/leave, boss deeper/return now bind actual commands and route on phase changes. Home saves and clears active session; back disabled during active expedition. Map, combat, rewards, full workshop and report still need migration. Dynamic node buttons remain code-created.
- No tests or compilation per user request; no gate increase. Generated scenes still require local generation/registration.

## Shared expedition session and initial scene routing (UNVERIFIED)

- Extracted GameSession ownership of active/saved expedition, seed, pilot, route and persistence. Legacy DivePanel delegates to it; no new save format. Session projects current gameplay page using existing legacy phase precedence.
- New/resume setup opens corresponding gameplay preview scene, falling back to legacy when routing cannot start. Active phase label added. Workshop/preparation currently projects to Reconstruction; dedicated workshop scene and actual gameplay command bindings remain pending. Routing is initial only, not continuous phase synchronization.
- No tests or Unity compilation per user request; no gate increase. Scene assets still require local generation and registration.

## Interactive dive setup migration (UNVERIFIED)

- DiveSetup UXML now includes pilot selection, fixed/branch route, seed, resume/new dive and overwrite confirmation. Presenter uses guarded DivePanel commands and existing Expedition.Begin/save/resume logic; no duplicate game rules. Successful action returns to legacy gameplay. Selected and primary button styles added.
- Independent gameplay session extraction, automatic scene routing, map/combat command binding and reusable card templates remain pending. No tests or Unity compilation per user request; no gate increase. Existing local scene generation and registration required.

## Core gameplay editable layouts (UNVERIFIED)

- Added nine authored UXML layouts: DiveMap, Battle, Rewards, Encounter, Restoration, Reconstruction, Report, Guide, BossGate. All 21 planned page layouts are now tracked. Shared USS adds battle sides, hand, map strip and art slots.
- Preview navigation exposes core layouts via Home/Guide. Gameplay buttons only return to existing game; no actual battle commands or state transitions migrated. Map displays saved depth. End-turn remains disabled. Scene assets still require local generation and registration.
- No tests or compilation per user request. No gate increase. Next: extract gameplay session and bind actual map and combat state, then migrate commands and reusable card templates.

## Mobile safe area and secondary pages (UNVERIFIED)

- PageSceneLayout applies screen safe-area padding to document root, updates on size changes. Authored DiveSetup, Region, Settings, Research and Items UXML. Settings binds existing master volume and persistence; DiveSetup hands off to existing setup UI; research/items link to existing read-only catalogs, region list remains candidate-only.
- Twelve authored page layouts now tracked. Scene generation still local. Reusable row template, independent gameplay session and actual dive/battle scene migration pending. No tests or compilation per user request; no gate increase.

## Mobile page layouts and archive detail navigation (UNVERIFIED)

- Committed seven authored UXML layouts (Home, AI/Frame/MOD archive and detail) and shared PageTheme.uss. Landscape-oriented wrapping navigation, scroll containers, 56 reference-unit minimum buttons and 72-unit list rows. Existing local custom layouts are not automatically overwritten by the generator; resolve Git conflicts carefully.
- PagePreviewPresenter binds named controls, opens independent detail scenes and reads AI/Frame/MOD details without modifying save data. Dynamic rows and AI detail link remain code-generated; safe-area adaptation, virtualization, localization and gameplay migration pending. Scene generation/registration still required locally.
- No tests or Unity compilation per user request; no gate increase. Existing legacy gameplay remains default.

## Page scene preview — navigation and read-only binding (UNVERIFIED)

- Added additive PageSceneRouter and explicit registration menu; Bootstrap optional preview opens Home and keeps existing DivePanel session. PagePreviewPresenter binds navigation, AI roster, Frame catalog and MOD archive from the existing saved expedition; return to legacy closes page scene. No independent save or gameplay commands added.
- Generator creates shared PageTheme.uss and navigation/scroll containers for new UXML only. Existing generated layouts remain untouched; dynamic controls are still code-created, not fully UI Builder editable. Other pages are placeholders. Scene assets must be generated locally.
- User requested no tests; no compilation or visual verification. Gate coverage unchanged. Next: authored UXML controls and detail bindings, then gameplay session extraction and battle migration.

## Editable page scenes — authoring foundation (UNVERIFIED)

- Added PageSceneLayout and Tools/NOEMA/Pages/Generate Editable Page Scenes. Generates 21 scene/UXML pairs and shared PanelSettings; preserves existing assets. Run locally and commit generated assets and meta files.
- Bootstrap remains sole build scene; existing IMGUI runtime remains active. Runtime routing, persistent session migration and functional page binding pending. No tests or compilation performed per requested workflow; no gate increase.

## G7 UI-03/04 — HOME view decomposition (UNVERIFIED)

- DivePanel HOME dispatch now separates tab rendering, AI archive and Frame catalog views. AI-to-Frame navigation resolves stable Frame ID instead of assuming matching list indices. HomeNavigation centralizes page and archive-owner transitions.
- Frame catalog handles empty definitions and clamps selected index. MOD archive displays matching count, actual storage/capacity and page count; null names are search-safe; Escape closes detail. Existing read-only permissions remain unchanged.
- Shared IMGUI box restores previous color; button respects GUI.enabled. No gameplay or save schema changes.
- User requested no new tests or test execution. Unity compilation and visual verification not performed; no gate or coverage increase. Views remain IMGUI methods in DivePanel; full presenter isolation and UI Toolkit migration pending.

## G7 UI-02/03/04 — incremental HOME separation (UNVERIFIED)

- ArtLibrary asset context menu Validate Art Mappings reports mapping issues in Unity Console; empty artwork remains allowed.
- DivePanel extracts HOME navigation state, archive filtering and pagination into HomeNavigation; existing IMGUI layout and read-only permissions retained. GUI matrix restored in finally; zero-capacity progress bar guarded.
- User requested skipping new tests and test execution for this batch. No Unity compile or visual verification; no coverage increase. HOME presenter extraction is partial, not a UI Toolkit migration. Next: separate HOME view rendering and command interfaces, then retained-mode UI integration.

## G7 UI-02 — Art mapping validation (UNVERIFIED)

- ArtLibrary.ValidateMappings reports blank/duplicate keys, surrounding whitespace, incorrect character profile types and mismatched Frame IDs. Empty artwork references remain valid layout placeholders. ArtProvider skips empty fallback paths.
- No gameplay, save, asset GUID or UI geometry changes. Validation API only; editor integration and automated tests remain TODO. Unity compilation and visual checks not executed. Next: wire validation into the existing Art Library editor and add EditMode coverage before presenter migration. Coverage unchanged.

## Layout-only build (UNVERIFIED)

Removed ten runtime artwork images and their tracked metadata. Legacy texture fallback disabled; explicit future art mappings remain supported. Existing UI geometry, text, procedural icons, fonts, gameplay and reference documents retained. Unity compilation and visual verification pending.

## Art separation — incremental migration (UNVERIFIED)

ArtLibrary and ArtProvider support typed overrides with legacy resource fallback and cached defaults. Tools/NOEMA/Art Library creates Resources/ArtLibrary.asset and standard mapping keys. CharacterArtProfile assets bind via character.REI-07 etc.; battle height and local offset are configurable. Individual card art uses card.code.N pending stable card definition IDs. Existing atlas and UI remain intact. Unity compilation, visual regression, UI Toolkit migration and full presenter isolation are pending. No gameplay balance changes.

# NOEMA 开发进度 · Demo 07 本地验证
2026-12-16 · dev/demo-07-combat-events · 远程基线 9f51357

**已完成**  Unity 6000.2.9f1 编辑器测试 77/77、场景测试 1/1、Windows 打包和启动检查。修复内置音频模块依赖、结算页面遗留变量和 Unity 将 v1 空区域策略反序列化为空对象导致的六项读档失败。保留 v2 策略校验。见 Logs/EditMode.xml、Logs/PlayMode.xml、Logs/Build07.log。

**待完成**  实验性 TriggerModAsset 引用了当前分支缺失的 CardLibraryAsset 和 ReactionRule，暂用 NOEMA_EXPERIMENTAL_TRIGGER_LIBRARY 条件编译隔离，需集成依赖后再启用。未逐屏手动通关，未完成移动端验收。以下 57.5% 为上次按 40 项清单核对的基线，本轮未重新核算。

# NOEMA 开发进度 · Demo 06
更新于 2026-12-16。Windows 试玩入口为 [NOEMA.exe](../Builds/Windows/NOEMA.exe)。

**全项目功能覆盖 57.5%（23/40） · 深潜核心 G0–G3 覆盖 90%（18/20） · 其余 17 项待完成**

依据 NOEMA_Development.md 第 6 节，将每个阶段归纳成 5 项。下表每个分号分隔的项目算 1 项，达到试玩目标计 1，部分完成和未开始均计 0。各项等权，未按预计工时加权。比例用于跟踪功能范围，不代表正式验收、工期或质量。后续版本沿用这份清单，范围变化时另行注明。

| 阶段 | 覆盖率 | 已完成或可试玩 | 尚未完成（含部分实现） |
|---|---:|---|---|
| G0 工程基础 | 100% · 5/5 | 工程与目录；程序集隔离；启动场景；随机与日志；测试框架 | 无 |
| G1 深潜骨架 | 100% · 5/5 | 测试意识域与出战；固定路线；种子分支；节点状态与权限；报告和重开 | 无，更多意识域计入 G6 |
| G2 双人战斗 | 80% · 4/5 | 牌堆循环与费用；意图、目标与胜败；温度、死亡与切换；白夜和艾吉斯协议 | 通用事件父链、预算与完整追踪 |
| G3 深潜闭环 | 80% · 4/5 | 三选一与待归档；修复、重构与首发调整；七种基础 MOD 与预算校验；本地续局与胜败路线 | 区域专属掉落和深度门槛 |
| G4 构筑工具 | 60% · 3/5 | 实例、兼容与可逆结构；强化、优化与压缩试玩；全局效果与构筑试战 | 四阶段编译及正式演化规则；无代码内容编辑与验证工具 |
| G5 局外管理 | 20% · 1/5 | 跨局持久化与权限 | HOME；Frame 详情和换绑；AI 档案与记忆（已有个人归档，缺记忆）；研究与道具 |
| G6 内容扩展 | 0% · 0/5 | 当前双角色计入 G2 | NYX；ECHO；IRIS；VERA；多意识域、深度记录与剧情 |
| G7 表现与设备 | 20% · 1/5 | PC 战斗界面、头像目标与拖牌 | 正式角色、场景与卡图；动画和音效；移动触控与安全区；实机性能与稳定性 |

**验收状态**　G0 有完整基础验证记录。G1–G4 有实现与局部证据，尚未逐条完成技术文档全部验收。G5–G7 尚未通过。当前 39 项 EditMode 和 1 项 PlayMode 全部通过，详见 [EditMode](../Logs/EditMode.xml)、[PlayMode](../Logs/PlayMode.xml) 和 [构建日志](../Logs/Build.log)。测试数量单独统计。

## Demo 07 开发分支 · G2-Trace-01 · UNVERIFIED
- Battle.cs 新增每条成功命令的只读诊断事件链，记录 ID、父 ID、深度、来源、回合、角色、目标和数值。记录出牌、切换、飞剑原生及追加命中、有效伤害、资源、温度、返电、护盾、维修和敌方行动。
- 每条命令最多保留 128 条诊断事件，超限标记截断；此为诊断预算，不是通用执行预算。原伤害聚合、返电规则、随机序列与存档格式未主动修改。仅保留最近成功命令的追踪；无新增 Inspector 参数。
- DemoTests.cs 新增 CombatTraceHasDeterministicParentsAndRejectsInvalidCommands、CombatTraceBudgetDoesNotChangeDamage。尚未运行 Unity；无新增测试通过证据、退出码或构建。旧 Demo 06 日志不作为本次证据。
- 待审计：在 Unity 6000.2.9f1 运行 Test-G0.ps1，检查上述测试及旧存档回归；后续补全通用执行预算、MOD 实例来源、完整回合追踪与 Sandbox。当前不提高 G2 或全项目覆盖率。

## Demo 07 · G2-Trace-02 · UNVERIFIED
- Battle.cs 增加 EffectBudget（次数及深度检查），仅接入白夜聚合追加剑击，单次终止式执行，保持原有取整。尚非全战斗通用调度器。最近 64 个成功命令的诊断组可读取，按组淘汰；每组仍受 128 条记录上限限制。历史不写入存档，重放可重建最近记录。
- Loadout.cs 编译时保留 MOD 类型、AI ID 与 Key（缺失时使用 Serial）；结构副本不继承来源。追踪覆盖追加、返电、增幅和热优化；战后 MOD 尚未接入。
- DemoTests.cs 新增 EffectBudgetRejectsExcessDepthAndCount、HistoryEvictsWholeCommands、CompiledModSourceBelongsToInstanceNotCopy。未执行 Unity，未新增通过证据。无需 Inspector 配置；64/128 为临时诊断容量。
- 下一步：完整执行调度、共享返电规则与旧存档兼容审计、Sandbox 查看器、回合及战后事件。G2 覆盖率保持不变。

## Demo 07 · G2-Trace-03 · UNVERIFIED
- Battle.cs 增加敌方攻击后的冲击变化、死亡、自动换位、胜败、新回合、电量重置、护盾/返电重置、剑域结束、温度与冷却结束、两成员弃牌与抽牌追踪。新回合事件为结束回合命令的子事件；不新增随机调用。
- DemoTests.cs 增加 TurnTraceRecordsBothDecksAndImpact、TerminalTraceDoesNotStartAnotherTurn。未执行 Unity，无编译或测试通过证据。无需新增 Inspector 配置。
- 当前仍未追踪洗牌内部步骤、战后修复 MOD，未完成 Editor 查看器或全局执行调度。共享返电规则未修改，需先审计旧存档重放兼容性。覆盖率不变。
- 下一步：战后结算事件与可查看的最后一场战斗历史，再接入独立 Sandbox 查看器。

## Demo 07 · G2-Trace-04 · UNVERIFIED
- Expedition.cs 保留最近完成的 Battle（LastFight），胜利修复后记录实际封顶恢复差值及相关 MOD 来源；失败保留战斗历史但不生成胜利结算。原 HP 结算与存档命令格式不变。
- Battle.cs 新增幂等诊断 TraceSettlement，不修改 Pilot HP；多个修复来源合并为一条实际恢复记录，尚非逐实例分配。最近战斗仅内存保留，旧命令重放可重建，未验证存档回归。
- DemoTests.cs 新增 SettlementTraceIsCappedAndIdempotent。未执行 Unity，无编译、测试或构建通过证据；无需 Inspector 配置。覆盖率不变。
- 下一步：独立 Battle Sandbox 查看器及来源过滤、全局执行调度、共享返电兼容审计。

## Demo 07 · G2-Trace-05 · UNVERIFIED
- Editor/BattleSandbox.cs 与 .meta 新增独立 EditorWindow；Battle.cs 授权 NOEMA.Editor 访问内部战斗模型，不公开运行时状态。复用 Battle，不启动场景、不写存档。
- Tools/NOEMA/Battle Sandbox：设置 seed、敌人 INT/攻击、首发、四类试玩 MOD，点击新建战斗；选择目标、出牌、切换、结束回合；查看双成员状态、手牌和牌堆数量；按事件类型/来源筛选保留事件组；重放已接受命令并比较当前状态和保留历史。
- 当前仅使用旧试玩 MOD 开关，不支持正式 Loadout 实例选择、实际 Expedition.LastFight 导入或战后结算模拟；事件以缩进和父 ID 展示，不是可折叠树。重放比较不是完整 RNG 内部状态证明。窗口参数不持久化。无 Inspector 配置。
- 未执行 Unity 编译、自动化或手动窗口验收；未新增自动化测试。手动验收：打开菜单，seed42，开启递归，生成后释放，筛选 blade-hit，重放应一致，检查正式存档未变化。覆盖率不变。
- 下一步：通用执行调度与共享返电规则审计，再进入 G3 区域掉落。

## Demo 07 · G2-Trace-06 · UNVERIFIED
- Battle.cs 新增同步 EffectDispatcher，触发→条件→执行→反馈；执行及反馈期间按来源阻止直接/间接自触发，嵌套深度自动计算，共用每次出牌预算（暂定32次、深度4）。接入追加剑击和能源回收，其他原生效果尚未迁移。
- GDD v0.16 第16节要求共享返电，但同时出现2Wh与2次的表述；现实现为每成员2次，强化可能返多Wh。为避免旧命令重放改变战斗结果，本次不修改返电数值；下一步需版本化规则及测试，明确正式单位。
- DemoTests.cs 新增 DispatcherRejectsCyclesAndSharesBudget、DispatcherDepthIsDerivedFromNestedCalls。未执行 Unity；无需 Inspector 配置。
- Demo07 子任务跟踪（代码已提交，不代表验收）：诊断父链、历史/来源、回合、战后、Sandbox 五个切片已提交；通用调度切片部分实现；返电版本化、Unity 回归待完成。原40项覆盖率口径不变，不将切片重复计分。
- 下一步：迁移其余效果，明确共享返电单位并实现兼容策略，补全回归。

## Demo 07 · G2-Trace-07 · UNVERIFIED
- Battle.cs 将原生出牌 switch、艾吉斯追加反制及温度结算接入同一命令调度预算；触发和条件回调也受来源重入保护。保留原有数值、结算顺序及存档格式。预算常量32/4集中定义。
- DemoTests.cs 新增 DispatcherGuardsPredicateAndFeedbackReentry。未运行 Unity，无新增通过证据。无需 Inspector 配置。
- 尚未迁移敌方行动、回合及战后效果至统一调度；共享返电单位仍待明确，旧存档规则未改。触发/条件应为纯谓词，当前不提供任意脚本沙箱。覆盖率及完整切片计数不变。
- 下一步：收尾非出牌调度，版本化返电兼容及回归准备。

## Demo 07 · G2-Trace-08 · UNVERIFIED
- 用户要求暂缓 WebGL；跨平台交接见 PlatformReleasePlan.md，AGENTS.md 已引用。首次云端构建因授权缺失失败，未进入编译；保留导出脚本和 CI，不阻塞核心开发。
- Battle.cs 已接入敌方攻击、回合重置和战后诊断调度；飞剑诊断循环达到上限即停止。共享 2Wh 返电仅为可选测试策略，默认旧规则不变，未接入 Expedition 或存档版本。
- 本次修复 EffectDispatcher 在不同来源的触发/条件回调间可绕过深度限制的问题；四阶段共享祖先深度，退出时恢复状态。新增 DispatcherBoundsCrossSourcePredicateDepth、SharedRefundPolicyCapsWhAndResetsWithoutChangingLegacyDefault 两项测试。
- 无新增 Inspector 配置。未执行 Unity 编译或测试；共享返电正式单位仍待确认，旧存档回归未验证。覆盖率保持 23/40、18/20。下一步优先 G2 回归与规则确认，随后 G3 区域掉落和深度门槛。

## G3-Reward-01 · 预备切片 · UNVERIFIED
- Runtime/Dive/RewardService.cs 与 .meta：独立确定性奖励生成及区域、最低深度、兼容性联合过滤；去重并保持枚举顺序。池不足时拒绝生成，不绕过门槛。Expedition.Reward 接入旧规则生成路径，保留 seed、随机调用、未拥有优先及强化 Roll 规则。
- GDD 第16章区域为候选，未指定七种现有 MOD 的正式归属或最低深度；ECHO/NULL 门槛仅在测试夹具中使用，不写入正式掉落。未修改 Journal 或正式区域路线。
- DemoTests.cs 新增 RewardGatesRequireRegionDepthAndCompatibility、RewardServicePreservesLegacyRandomSequence。未运行 Unity；无新增通过证据。无需 Inspector 配置。
- G2 仍待正式验收，本切片仅为 G3 基础准备，不宣称跨门禁通过。下一步：可编辑区域规则与验证工具、测试区域接入及存档版本审计。覆盖率不变。

## G3-Reward-02 · 预备切片 · UNVERIFIED
- RewardService 增加 Validate/GenerateGated，拒绝重复规则、无效 MOD、候选不足；已拥有回退仅限合格池，不绕过区域/深度。
- Editor/RewardSandbox.cs 与 .meta：Tools/NOEMA/Reward Sandbox，临时规则增删复制、勾选批量删除确认、筛选、区域/深度/seed、兼容与已拥有开关、验证及三选一预览。默认通用规则仅测试，不保存资产、不接入正式路线。
- 新增 GatedRewardPreviewNeverFallsBackToLockedTypes、GatedRewardPreviewIsDeterministicAndRejectsInvalidRules。未运行 Unity，无新增通过证据。无需 Inspector 配置。
- 手动验收：将 Echo 设为 ECHO 深度4，其他规则保持通用；深度3不得进入候选，深度4可进入；删除至不足3条应拒绝预览。当前无持久化配置资产、Undo 或正式区域接入；G2 验收及正式规则仍待确认。覆盖率不变。

## G3-Reward-03 · 预备切片 · UNVERIFIED
- 新增 RegionRewardDefinition ScriptableObject 及 GUID，序列化区域 ID、MOD 名称、最低深度、通用标记；运行时生成独立规则快照，拒绝非法名称和区域。
- 新增 RegionRewardDefinitionInspector，使用 Unity 默认序列化 Inspector 编辑/保存资产，按深度校验；Reward Sandbox 可读取资产到临时规则，不回写。
- 配置：Project 窗口 Create > NOEMA > Region Reward Definition，填写稳定区域 ID 和 Entries，保存资产；Inspector Validate；Tools/NOEMA/Reward Sandbox 选择资产并读取，设置兼容性和 seed 预览。未创建正式区域资产，未指定正式掉落门槛。
- 新增 RegionDefinitionJsonRoundTripPreservesGates；未运行 Unity，未验证真实 AssetDatabase 保存/重载。尚无区域最高深度持久化或 Expedition 区域接入；后续需版本化快照和 AI 深度记录。G2 仍待验收，覆盖率不变。

## G3-Reward-04 · 预备切片 · UNVERIFIED
- RegionRunPolicy.cs/.meta、Expedition、SaveSlot：测试区域可在首条命令前配置，复制规则并以 Journal v2 保存；加载先恢复策略再重放。旧 v1 无区域策略，仍走原掉落。未接入正式 UI 或新地图。策略校验深度0至少三种类型，实际机体兼容性仍需完整路线验证。
- AiArchive：每 AI 独立 regionDepths，按区域查询最高深度，跨局 Snapshot 保留；测试区域暂按双成员共同已清节点深度记账，旧路线不推断区域。正式死亡/参与资格待确认。
- 新增 RegionPolicyJournalRoundTripKeepsCapturedRules、RegionDepthRecordsRemainIndependentByAiAndRegion。尚未运行 Unity；测试仅覆盖空命令存档与查询，未验证完整战斗重放、跨局记录及真实资产。无新增 Inspector 配置。
- 下一步：完整测试路线、区域策略兼容性预检及防止奖励池不足导致部分结算、正式区域选择和规则确认。G2 仍待验收，覆盖率不变。

## G3-Reward-05 · 预备切片 · UNVERIFIED
- RegionRunPolicy 预检采用当前所有 Loadout Profile 均允许的 Boost/Cool/Regen 三种基础类型，要求深度0均可掉落，防止后续构筑切换导致候选不足。此为保守测试限制，不是正式掉落设计。
- Reward Sandbox 增加 Start isolated region route，使用当前临时规则创建独立旧试玩路线，支持路线命令、出牌、切换、结束回合、领取奖励及 AI 区域深度显示；不写正式存档，不新增正式区域地图。
- 操作：将 Boost/Cool/Regen 设为通用深度0，Echo 设为当前区域深度4；启动测试路线，输入 0a，战斗后领取奖励，后续节点按 1a 等进入。当前旧试玩入口不支持现代归档 UI。
- 新增 RegionPreflightRejectsPoolThatCanBecomeIncompatible、RegionRouteRewardsReplayAfterFirstBattle；调整此前 v2 测试夹具符合新预检。未运行 Unity，未验证完整七层或跨局持久化。G2/G3 正式验收未通过，覆盖率不变。
- 下一步：完整路线回归、现代 AI 归档测试及区域入口；正式区域规则仍待确认。

## G3-Reward-06 · UNVERIFIED
- Expedition.Begin 可选测试区域策略，在 prepare 前捕获，保留原调用默认行为；现代 AI 归档与区域奖励共用 v2 重放。
- Reward Sandbox 增加现代路线开关、推荐搭载、部署、按 AI 领取与回收按钮。仍独立于正式存档。
- ArchiveTests 新增 ModernRegionRouteArchivesAndReplaysAcrossRuns，覆盖首战领取、后续失败、跨区域新局、AI 深度及 MOD key 保留。未执行 Unity，完整七层区域测试与正式区域选择仍待完成。
- 无新增正式掉落规则，G2/G3 覆盖不变。

## G3-Reward-07 · UNVERIFIED
- ArchiveTests.RegionSevenFloorRouteReplaysAndContinues：逐层重放七层现代区域路线，验证早期门槛、AI 深度、Boss 回归、新区域记录、继续深潜与敌人强度。仅编写，未执行。
- Expedition 固定运行时区域 ID，CaptureRegionPolicy 从实际规则生成独立快照；SaveSlot 写入前刷新策略，避免可变 Journal DTO 污染重放。扩展现有测试覆盖外部策略及 Journal 修改。
- 无新增 Inspector 配置，无正式区域入口或地图。测试规则仍非正式平衡。Unity 编译及全部 EditMode/PlayMode 回归未运行；G2/G3 门禁仍未通过，覆盖率不变。
- 下一步优先 Unity/Codex 验收，核对共享返电正式口径、区域规则及参与资格，再决定正式入口与 G4 扩展。

## G4-Instruction-01 · UNVERIFIED
- 用户明确要求继续推进后续 G，不因前序 Unity 验收阻塞而反复扩展同一模块。G2/G3 验收保留待办，G4 开始独立切片，不声称门禁通过。
- InstructionCompiler.cs/.meta：将已有原生及 MOD 效果描述为 Trigger/Condition/Execute/Feedback 有序步骤，保留实例来源；仅预览元数据，不替换战斗执行，不引入新正式效果。
- Battle Sandbox 增加四阶段指令预览；DemoTests.InstructionPreviewPreservesStageOrderAndSource 覆盖顺序、来源、无 MOD 原生副本。未运行 Unity。
- 下一步 G4 可编辑条件与编译校验，随后 G5 HOME/AI/Frame 数据与入口。旧 23/40 是粗粒度功能检查项，不是代码工作量；不伪造新百分比，独立记录代码切片及验收。

## G5-Home-01 · UNVERIFIED
- HomeRoster.cs/.meta：从现有 Expedition 只读投影 AI ID、当前固定 Frame、容量、永久 MOD 占用、攻击加成、归档数量与出战状态；排除借用 MOD，不创建第二份存档。
- ArchiveTests.HomeRosterSeparatesBorrowedAndArchivedModules 覆盖归档归属及跨局投影，未运行。
- 当前仅数据层，尚无 HOME 正式页面、自由换绑或新 AI 创建；固定双机体沿用 Demo06，不代表最终绑定规则。下一步接入现有 UI，随后 Frame/AI 管理。G2/G3 验收仍待执行，G4 四阶段仅预览。

## G5-Home-02 · UNVERIFIED
- Editor/HomePreview.cs/.meta：Tools/NOEMA/Home Preview，HOME、AI 档案、Frame、研究四个导航；AI 与 Frame 可选择查看，显示永久 MOD、GB、供电 W、INT、耐热与散热。保留页面边距。
- 使用独立 Expedition.Begin 测试数据，不读写正式存档；研究仅入口，换绑未开放。不是正式运行时 HOME 或独立 Build 主菜单。
- 本轮尝试定位现有运行时 UI，GitHub 目录读取失败且代码搜索无结果，故未改启动场景。下一步定位 UI 后接入运行时模块，随后推进绑定数据与 G6。未执行 Unity，无验收结论。

## Demo 06 本次交付
- 奖励页选择 MOD 后点人物卡，写入该人物绑定的 AI。显示容量变化、兼容性与接收人，双满时可回收为数据。归档不自动搭载。新开局试用件不占归档空间。旧存档保留原局预算规则。
- AI-07 和 AI-01 的归档奖励、独立实例强化及培养记录跨局保存。与当前探索共用一个原子存档及备份。只有一个进行中的路线，重开替换路线。现为固定绑定，无自由换绑。试用件、搭载方案、材料和硬件改造不跨局。
- 深渊无预设终层，每 7 层一场首领，结算后入口可继续或回归。保留最深记录；每轮敌人完整度增加 45，攻击增加 3，数值为试玩设定。单敌攻击牌可上拖到战场空白处，不覆盖错误头像目标。
- Runtime/Dive/AiArchive.cs、Expedition、SaveSlot、Workshop，Combat/Loadout、Battle，Presentation/ArchivePanel 和相关面板。Tests/EditMode/ArchiveTests、CombatInputWindow 等覆盖两人归档、重复领取、失败重开、首领分支、读档进入第八层和拖牌输入。Unity 6000.2.9f1 同源副本 Test-G0.ps1 通过，39 EditMode + 1 PlayMode，DemoBuilder.Build 成功，已核对交付 DLL。未手动逐屏验证本版 UI，也未做超长局压力测试。

## Demo 05 历史交付
- 起手与卡组页可分别调整两人首回合三张固定牌，其余两张随机。剔除卡自动跳过，生成的副本只参与随机抽牌。战斗中可查看双方队员的手牌、抽牌堆、弃牌堆和消耗区。排序不透露后续抽取顺序。
- 重构站硬件升级按文档原型成本每级 40 元件。试玩暂定普通胜利 +40、高危 +80，全队共享。每项每人本局最多 3 级，供电 +30 W、耐热 +10°C、散热 +5°C、完整度上限 +200、飞剑上限 +3 或冲击上限 +100。提高上限不会修复当前伤势。
- 变更涉及 Runtime/Combat 的 Battle、Loadout，Runtime/Dive 的 Expedition、Workshop，Presentation 的 DeckPanel、WorkshopPanel、RoutePanel、DivePanel、BattlePanel。Tests/EditMode/HardwareTests.cs 覆盖独立起手、剔除、权限、硬件预算、温度、资源上限及跨存档重放。
- Unity 6000.2.9f1 同源副本执行 Test-G0.ps1 和 DemoBuilder.Build，退出码均为 0，交付 DLL 哈希匹配。尚未手动逐屏验证新增界面。
- 下一优先项为 G2 事件链验证、G3 区域掉落限制和新增界面操作回归。

## 历史版本与验收记录
以下内容按当时状态保留，当前进度以顶部表格为准。

### G0 初始化记录

初始目录为空，资料包无工程、Git、场景、Prefab 或测试。使用本机 Unity 6000.2.9f1、内置渲染管线和 Unity Test Framework 1.6.0。参考图保留在 Assets 外。

## 启动
打开 Assets/NOEMA/Scenes/Bootstrap.unity 后按 Play。选中 NOEMA 对象，在 Bootstrap 组件修改 Seed 后重新运行。Replay seed 重置，Next batch 继续，Next seed 换种子。Console 搜索 [NOEMA/G0]。Tools/NOEMA/工程检查 可定位目录并验证工程。

## 实现和验证
Assets/NOEMA 下 Runtime/Core/SeedStream.cs、Runtime/Presentation/Bootstrap.cs、Editor/Foundation.cs、Content、Scenes、Tests 及四个 asmdef。Packages 和 ProjectSettings 位于根目录。
- Unity -batchmode -nographics -projectPath H:\game\NOEMA -quit -executeMethod NOEMA.Editor.Foundation.Initialize -logFile H:\game\NOEMA\Logs\init.log 退出 0。编译、目录、首场景和 Player 程序集检查通过。
- 关闭编辑器后在项目目录执行 .\Test-G0.ps1。Logs/EditMode.log 和 EditMode.xml 退出 0，5/5。StreamTests 验证种子 42 得到 24 56 31 17 59 85 67 22，边界种子重放、恢复、非法上限不改变状态。
- Logs/PlayMode.log 和 PlayMode.xml 退出 0，1/1。StartupTests 连续加载场景两次，入口唯一、相机存在、序列一致。
- 无图形模式未验证按钮点击及画面。未构建独立 Player。无新增美术或正式玩法假设。

下一项 G1 固定深潜地图，验证相邻节点、重复进入和 Boss 可达性。

## G1-01 深潜骨架 · 自动测试通过，界面待手动验证
Bootstrap 默认进入 G1。打开 Scenes/Bootstrap.unity，按 Ctrl+P，选择机体与路线，点击开始深潜，再点青色节点。模拟胜利或完成节点推进到首领，模拟失败提前出报告。返回出战准备可重开。播放前勾选 NOEMA 对象的 Diagnostics 可使用旧入口。Tools/NOEMA/区域地图 可预览种子分支。
新增 Runtime/Dive/Dive.cs、Runtime/Presentation/DivePanel.cs、Editor/RoutePreview.cs、Tests/EditMode/DiveTests.cs，修改 Bootstrap.cs。
Unity 6000.2.9f1，工程副本运行 .\Test-G0.ps1，EditMode 8/8，PlayMode 1/1，均退出 0。结果在 Logs/EditMode.xml、PlayMode.xml 及对应日志。固定路线、32 个种子的全部分支、重复结算、失败重开通过。PlayMode 仅覆盖场景重载和启动，未模拟鼠标。
仅测试意识域、深度 01、单机体。无锚点、正式战斗、节点效果及存档。下一步验证界面后接入 G2 战斗。

## 2026-12-16 · Windows Demo 01 · 可玩版本
使用 Builds/Windows/NOEMA.exe，保留整个目录。编辑器打开 Assets/NOEMA/Scenes/Bootstrap.unity 按 Play，关闭 Diagnostics。Tools/NOEMA/构建 Windows Demo 可重新打包。旧 G1 模拟胜败按钮已移除。
- Runtime/Combat/Battle.cs 实现两套六指令、牌堆、切换、伤害、过热、首领和七种 MOD。Runtime/Dive/Expedition.cs 管理战斗、奖励、维修、整备和结算。Dive.cs 允许恢复 RunId。SaveSlot.cs 写入 v1 操作记录及校验和，以备份回退。Runtime/Presentation 的 DivePanel、BattlePanel、RoutePanel 提供中文操作界面。
- Demo 暂定共享 4 Wh、每人 8 张初始牌抽 5 张、首轮保证基础组合、35°C 起始、100°C 过热。白夜采用 7.10 每剑 35 伤害。首发可调，两人固定，单敌方。修复可重启停机机体。七类 MOD 仅强化白夜，固定目标，32 GB、基础 60 W、上限 96 W。局末清空，无跨局继承。只提供一个测试意识域和深度。以上参数供试玩。
- 存档为 Application.persistentDataPath 下 noema-demo-v1.save，附 .bak。重放依赖规则版本，未来改变规则需迁移或另开版本。无云同步。
- 在 H:\game\.g1check 同源副本运行 .\Test-G0.ps1，Unity 6000.2.9f1 EditMode 17/17、PlayMode 1/1，退出码均为 0。详见 Logs/EditMode.xml、PlayMode.xml。Tests/EditMode/DemoTests.cs 覆盖固定 42、分支 0 与 123 完整通关，战败重开，战斗中恢复与损坏备份，过热、护盾、牌堆、奖励和节点权限。PlayMode 验证启动重载。
- Unity -batchmode -nographics -quit -projectPath H:\game\.g1check -executeMethod NOEMA.Editor.DemoBuilder.Build 退出 0，Logs/Build.log 结果 Success。实际启动交付目录 EXE，验证中文、固定路线、第一场连续生成两次再释放，6 次命中共 210，敌人余 90，保存返回出现继续入口。未手动逐屏通关。
- 当前是可玩演示。G2/G3 尚未逐条验收的部分包括通用事件追踪、内容编辑器、自由编队、回归后长期归档及更多协议边界。未制作正式美术、音效或移动版。

## Demo 02 · 双手牌与目标拖动
BattlePanel 复用 ArtReferences 的白夜 Battle_View、Portrait 和艾吉斯 Character_Sheet，运行时通过 Resources/Combat 读取。战场底图固定为白夜视角，头像、前排标记与敌人目标随选牌变化。每人最多五张牌。自身牌向上拖到战场非目标区域或自身头像，护盾与维修可指定存活队员，攻击仅对敌。无效拖动不消耗手牌电量，选牌引起的前排切换保留。旧 play 命令仍可读，新 cast 命令记录目标。
Windows 交付位置 Builds/Windows/NOEMA.exe。构建副本输出到 Builds/Release 后同步。Logs/Build.log Success，EditMode 22/22，PlayMode 1/1。TargetTests 验证对象校验，CombatInputTests 直接输入按下、移动、释放事件类型与坐标，覆盖切人、队友加盾、上拖自身、错误目标、攻击。独立 QA 存档实机检查了前一构建的战场与手牌显示，最终上拖空白处由自动测试验证。

## Demo 03 · 人物与卡牌构筑试玩
新深潜进入构筑页；旧存档仍按旧命令重放。每个新局使用两组固定 AI 与机体，初始四件为试用配置，非永久成长。架构、功耗增量、48 GB、每次战斗 140 / 高危 210 数据、4 种硬件模式与数值均为测试设定。判定优先采用 GDD 第 16 章，7.5 兼容矩阵只用作试玩提案。暂不实现换体、长期继承、正式演化树、优化压缩概率或完整 G4 内容编辑器。
- Runtime/Combat/Loadout.cs、Battle.cs 按原生槽位派生指令，结构副本无继承，白夜与艾吉斯分别处理增幅、追加、返电、热优化和战后修复。供电、耐热和散热改造直接影响战斗或搭载预算。
- Runtime/Dive/Workshop.cs、Expedition.cs 处理权限、按 AI 归档、架构限制、推荐搭载、掉落实例、强化与确定性重放。出战后锁定架构；重构可改造和强化，修复不可编辑。强化满级 10，失败扣费累计 5 个百分点，成功清零，超供电拒绝。回归暂不保留本局配置。
- Runtime/Presentation/WorkshopPanel.cs、DivePanel.cs、BattlePanel.cs、RoutePanel.cs 提供出战、地图只读与重构入口。Tools/NOEMA/机体构筑预览（Editor/BuildPreview.cs）在独立会话中试算。
- Unity 6000.2.9f1 同源测试目录 H:\game\.g1check 运行 .\Test-G0.ps1，EditMode 30/30，PlayMode 1/1，退出 0。Tests/EditMode/WorkshopTests.cs 覆盖四套架构首战、双角色实效、结构还原、非法权限、预算、强化失败补偿、读档后通关。Logs/EditMode.xml、PlayMode.xml。PlayMode 为启动测试，新页面尚未手动逐项验收。
- 执行 NOEMA.Editor.DemoBuilder.Build，退出 0，Logs/Build.log Success。构建副本输出 Builds/Release，再同步到 NOEMA/Builds/Windows。

## Demo 04 · 试战、AI 培养和 MOD 优化压缩
- Runtime/Combat/Battle.cs、Loadout.cs 与 Runtime/Dive/Expedition.cs、Workshop.cs 共享战斗命令，独立试战使用当前构筑、两台满状态机体、900 完整度训练目标。试战不消耗数据、不推进地图、不覆盖正式战斗，返回后保留原有伤势。统计出牌、有效伤害与实际抵挡。
- Runtime/Presentation/TrainingPanel.cs、WorkshopPanel.cs、DivePanel.cs、BattlePanel.cs 新增出战和重构试战入口、重构培养面板与试战结算。Editor/BuildPreview.cs 读取实际容量。
- 沿用 GDD 原型成本。每个 AI 扩容 +8 GB 花费 60 数据，基础功耗 −5 W、攻击 +5% 各 80 数据。试玩每项上限 3 次，伤害按单次指令合计向下取整。已归档实例优化 50 数据最多降低 3 W，压缩 40 数据降低 1 GB，最低 1 W、1 GB。两项试玩暂定必成，非正式概率设计。仅本局有效。
- Tests/EditMode/TrainingTests.cs 验证权限、试战隔离、伤害加成、统计、预算下限、材料不足、重放恢复。Unity 6000.2.9f1 同源副本执行 Test-G0.ps1，EditMode 34/34、PlayMode 1/1，退出均为 0，详见 Logs 下对应 XML。DemoBuilder.Build 成功，Logs/Build.log，已核对交付 DLL 哈希。新版界面未逐屏手动验收。



## G5-Binding-01 · UNVERIFIED
- FrameBindings.cs/.meta：独立 AI/Frame ID、一对一绑定、冲突拒绝、兼容性回调、深潜锁、解绑与确定性快照。无库存修改。
- ArchiveTests.FrameBindingsRejectConflictsAndPreserveExistingAssignment：覆盖冲突、锁定、兼容性拒绝、换绑及解绑。
- 尚未接入正式存档、Loadout 或 HOME；不改变 Demo06 固定绑定。兼容性具体实现与费用未确定，未运行 Unity。

## G6-Frame-01 · UNVERIFIED
- FrameCatalog.cs/.meta：GDD 六机体 ID、名称、机制及 Demo 可玩标记；仅 REI/AEGIS 可玩，不添加未批准属性。
- PredictionQueue.cs/.meta：NYX 延迟队列，记录来源、目标、到期回合、伤害，按到期回合及 ID 稳定取出且不重复。未接入战斗、资源或热结算。
- ArchiveTests 新增六机体身份及队列顺序测试。未运行 Unity；下一步 ECHO/IRIS/VERA 独立机制与统一战斗接入。

## G6-Frame-02 · UNVERIFIED
- MemoryBuffer：显式允许重放的效果缓存、容量限制、单次取出；不复制 MOD 或卡组。满槽拒绝与取出语义为独立测试接口，非正式 ECHO 规则。
- InfectionState：侵蚀、复制、阻塞独立叠层与组合标记，原子消耗；不定义伤害/传播公式。
- ThermalHistory：有限温度历史及机体耐热阈值判断；不改变现有热结算或指定 VERA 倍率。
- 三项 EditMode 测试覆盖状态约束，未运行 Unity。四款新增机体均有独立机制基础，尚不可出战。下一步统一运行时接入，不继续扩展孤立工具。

## G6-Integration-01 · UNVERIFIED
- Battle.Pilot 持有 FrameCatalog 身份，沿用现有 REI/AEGIS 选择与战斗数值；切换不改变身份。
- HomePreview Frame 页面展示六机体及开放状态，仅已绑定机体读取现有硬件数值。
- BattlePilotsUseStableCatalogIdentity 测试切换身份。未运行 Unity。尚未接入四款新机体技能或正式运行时 HOME；下一步拆分原生技能执行与目标验证，避免继续堆叠孤立数据类。

## G6-Integration-02 · UNVERIFIED
- Battle.ExecuteNative 从 Play 拆出原有技能 switch，保留支付、触发预算、伤害、热量、反馈及追踪顺序；尚非可插拔六机体执行器。
- NativeSkillTargets.cs/.meta：统一现有 12 个技能目标分类，Battle.Attack/Support 直接使用；未知编号拒绝。
- NativeTargetsPreserveAllDemoCardRules 覆盖全部旧编号。未执行 Unity；新机体尚不可出战。下一步应实现实际新技能及运行时 UI，不将本次重构计作新机体完成。

## G6-NYX-01 · UNVERIFIED
- Battle 可选 testNyx 替换第二战斗成员，原有构筑/存档默认不变。即时狙击180、未来坐标两回合后300；使用真实出牌、支付、热量、回合与伤害路径。
- 独立测试策略：两牌均2Wh/+20°C，8张交替测试牌，沿用默认硬件；后台到期执行，死亡取消；延迟伤害固定300，不额外支付。非正式平衡或权限规则。
- Battle Sandbox 勾选 NYX 独立测试，显示队列。新增跨回合/切换测试，未运行 Unity。尚未接入 Expedition、正式构筑或存档；其他四个 NYX 技能待实现。

## G6-ECHO-01 · UNVERIFIED
- ECHO 独立测试机体接入 Battle，记忆读取与镜像执行使用现有支付、热量、目标及伤害流程。镜像70%实际记录伤害，向下取整。
- 测试策略：仅记录第一成员最近一次直接有效伤害，4槽，读取1Wh/+10°C，镜像1Wh/+10°C，消耗首条记忆；未批准为正式规则。不复制 MOD/卡组/专属资源。
- Battle Sandbox 第二机体下拉、记忆显示、重放签名包含预测与记忆；新增测试。未运行 Unity；未接入正式深潜或其余 ECHO 技能。

## G6-IRIS-01 · UNVERIFIED
- IRIS 独立测试机体：程序注入3侵蚀、自我复制2复制、逻辑阻塞2阻塞，真实出牌、目标、电量、热量、事件追踪；回合结束前侵蚀结算并支持击杀。
- 测试策略：每牌1Wh/+10°C，侵蚀每层10伤害且不衰减；复制与阻塞目前仅记录层数和组合标记，未实现传播/干扰/组合效果。均非正式数值。
- Sandbox 选择与感染显示，重放签名纳入层数；新增实际战斗测试。未运行 Unity，未接入正式深潜。下一步 VERA 与运行时 UI。

## G6-VERA-01 · UNVERIFIED
- VERA 独立测试机体接入 Battle：反应堆启动+30°C、热能冲击、紧急排热-60°C，真实支付/热量/伤害及温度历史。Sandbox 可选择六机体中的第二成员（第一成员固定REI）。
- 测试策略：每牌1Wh，热能冲击+10°C、基础100伤害按 GDD 参考热曲线计算，耐热180°C；沿用旧冷却规则。非正式平衡；剩余三技能待实现。
- 新增战斗测试，未运行 Unity。六机体均有战斗原型代码，不代表验收或正式深潜接入。下一步推进 G7 运行时 UI，并保留 G6 未完成项。

## G7-HOME-01 · UNVERIFIED
- Bootstrap 实际运行时 DivePanel 增加深潜/AI档案/Frame图鉴导航；保留原 Setup、继续与新深潜流程。
- AI 档案只读现有存档；Frame 图鉴读取六机体目录，未开放正式深潜的机体明确标识；不改变绑定或存档。
- 1280×720 逻辑画布按 Screen.safeArea 缩放居中；尚非移动端触控重排。沿用现有 IMGUI 原型与配色，非最终美术。未执行 Unity 编译、截图或运行测试。

## G7-HOME-02 · UNVERIFIED
- DivePanel HOME Frame 图鉴显示已绑定机体实际完整度上限、供电、耐热、散热、容量；未开放机体不填假数据。
- 新增 MOD 归档页，按 AI 切换、分页，显示归档模块等级、GB、W、搭载状态，排除试用模块；只读，不允许绕过整备权限。未实现编辑/删除/批量操作。
- 沿用现有 IMGUI，未执行 Unity 编译及运行测试。下一步战斗 HUD 与正式 UI 交互。

## G7-HUD-01 · UNVERIFIED
- BattlePanel 运行时 HUD 改为读取实际 Frame 身份与专属机制；飞剑、冲击、预测队列、记忆、感染三层、热能状态显示。非正式开放机体用 ID 占位，不误用旧机体肖像。
- 攻击意图、目标提示、卡牌预览、试战统计和手牌标题使用实际机体名。保持原出牌与目标规则。
- 新机体仍未接入正式深潜，HUD 分支尚无正式运行入口；未运行 Unity 编译/截图/测试。

## G7-FEEDBACK-01 · UNVERIFIED
- BattlePanel 新增基于最近命令 Trace 的飘字反馈，按事件 ID 去重，最多12条，1.2秒淡出；切换战斗清空，不重放旧事件。支持伤害、预测、侵蚀、修复、护盾、温度事件映射。
- 仅表现层，使用 unscaledTime，不改变随机、存档或战斗规则。事件名匹配及实际视觉布局仍需 Unity 验证；终结战斗可能在切换页面时不显示最后一击，尚未实现动画/音频资源。

## G7-FEEDBACK-02 · UNVERIFIED
- BattlePanel 依据实际 Trace 增加施法青色、受击红色、护盾冰蓝色边框脉冲；切换战斗清空计时。修正结算修复事件名为 post-battle-repair，飞剑使用总伤害避免重复飘字。
- 可选音效 Resources/Combat/Audio/Hit、Shield、Cast（AudioClip），存在 AudioListener 时使用 AudioSource.PlayOneShot，缺失资源静默；未导入正式音频，未确认场景 AudioListener。
- 仅 UI 脉冲，不是正式角色骨骼动画；Unity 编译、音频、末击显示仍待验证。

## G7-SETTINGS-01 · UNVERIFIED
- 用户要求优先完成 G7 界面；暂停其他 Gate 新机制扩展，先完善 HOME、档案、Frame、库存、战斗、结算、设置、移动端布局。
- HOME 与战斗新增运行时设置入口，主音量滑杆、静音、恢复默认，PlayerPrefs 独立保存，显示当前分辨率及安全区域说明；不改变深潜存档。
- 尚未实现独立音效/音乐音量、分辨率切换或正式移动端重排。未运行 Unity 编译或实际测试。

### 2026-12-16 G7 首页与战斗 UI 预览版

- 通过 Tools/NOEMA/构建 Windows UI 预览输出 Builds/StageQA/NOEMA.exe。原 Windows 构建路径保留。Bootstrap 场景默认进入首页，进入深潜打开原准备界面。
- Assets/NOEMA/Resources/Library 下 Home 的 Background、Characters、Foreground 分别是湖面远景、白夜、花枝花瓣。Battle 下 Background、Characters、Enemies 分别存放战场、两名队员、观测者。战斗前景复用花瓣图下部。Cards 下 Rei、Aegis 各一张 3 列 2 行图集，按技能编号从左到右、从上到下。保留 PNG 和 meta 路径即可替换。Stage.cs 控制各层位置，HandHud.cs 负责卡面与预览。
- Battle.Preview 在隔离的单次出牌副本调用 Play，不推进随机抽牌。攻击显示有效扣血，上限为敌人当前血量。不可执行时显示阻止原因。点击队友手牌会切换前排，撤销选牌保留前排。仅覆盖已有正式双机，敌方暂无护盾模型。新机制若引入抽牌、跨回合效果或修改卡牌本身，需扩充副本与对照测试。
- Windows Build 成功，Logs/StageBuild.log。EditMode 80/80，PlayMode 1/1，见 Logs/EditMode.xml 和 PlayMode.xml。后台帧读取失败，未完成实机视觉验收。下一步核对不同安全区下十张手牌的文字与选取边缘、拖放与层间遮挡。人物为独立透明整图，未拆骨骼。

### 2026-12-16 G7 白夜图集、扇形手牌与运镜

本条覆盖上一版图层路径。Resources/Library/Home/Characters/Rei 为白夜正面，Battle/Characters/Rei 为背身，Cards/Rei/Native 为 3×2 墨绘图集。上排依次为剑影生成、万象归一、递归剑式，下排为剑影护体、无限剑域、回收协议。Battle/Enemies/Forms 从左至右为普通、高危、核心。前景复用 Home/Foreground/Blossom，背景为 Battle/Background/Arena。费用签、数字、圆点、状态底色、图标与计算值由 HandHud 和 InkIcons 分层绘制。
ShoulderStage 使用独立透视相机和固定角色节点，切人移动镜头。待机和出牌为临时位移反馈，尚未绑定 Spine。艾吉斯仍使用前版素材。本轮只重绘白夜。Windows StageQA 构建成功，EditMode 81/81，PlayMode 1/1。Builds/StageQA/Preview/Stage0 至 Stage3 为独立验证副本在 1280×720 的首页、手牌、攻击预览、切换队友实机截图。后续检查移动端手牌文字和高密度触摸区域。
