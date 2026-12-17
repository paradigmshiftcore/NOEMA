# MOD mechanism-first design (proposal)
Core MODs should rewrite native card behavior rather than merely increase damage. Numerical affixes support the build. Family identifies mechanism, rarity identifies budget and affix structure; low rarity may carry transformative cores.
## Typed effect model
Native card -> compatible rewrite -> trigger -> condition -> bounded operation -> feedback. Use stable IDs and explicit card compatibility. No arbitrary scripts or copied MOD inheritance. Terminal follow-ups cannot trigger themselves. Preserve cost, target and resource validation unless a specific approved rewrite changes them.
## Family directions
- RECURSION: retain blades, terminal follow-up, repeated execution.
- OVERDRIVE: resource sacrifice for burst, charge conversion.
- BASTION: shield-to-impact, counterattack, shield consumption.
- ECO: bounded refund and heat/resource exchange.
- CHRONOS: delayed payload and next-turn execution.
- GLITCH: discard triggers and native-only mirror.
- NEXUS: ally feedback and swap triggers.
- GENESIS: temporary native instruction generation and resource conversion.
## First implemented opt-in mechanisms
blade.retain: card code 1 retains floor(half) of original blades; does not stack with Recursive.
repeat.partial: code 1 terminal extra floor(half) blade hits.
shield.impact: code 6 grants caster 50 impact when shield is generated, capped at native capacity.
These values and costs are provisional. Production rewards remain numeric-only. Future acquisition must filter unsupported mechanisms and incompatible combinations. No automatic rarity gate for core mechanisms.
## UI
Show original skill and compiled skill side by side, highlight replaced behavior and resource changes, display trigger and limit in plain language. Keep deck overview separate from single-card editor and use independent editable scenes.
## Future work
Typed trigger pipeline for discard, turn start, shield absorption and swap; shared per-turn trigger ledger; deterministic delayed payload; compatibility-aware generation; event/material authorization and durable transactions. Do not enable unimplemented abilities in production drops.

## Resource loop expansion
- blade.recovery: code 1 refunds one Wh per four actually consumed blades, bounded by existing shared refund allowance; legacy policy allows at most one Wh per activation and retains its existing activation cap. Retained blades do not count as consumed.
- impact.retain: code 7 retains floor(half) impact after counterattack. No extra damage event is generated.
- Both are provisional opt-in handlers, not production drops. No target or cost changes.

## Typed registry and effect replacement
MechanismDefinition declares native card code, trigger phase and operation. Attach validates mutually exclusive operations; actual execution still uses native handlers, not a general event bus. blade.shield replaces code 1 enemy damage with self shield (30 per consumed blade), clears Recursive, and excludes retention, follow-up, blade refund and damage bonuses in either attachment order. Cost and heat unchanged. Card-compatible generation is opt-in; no change to production reward seeds or pools. Trigger metadata is descriptive until a general dispatcher is integrated.

## Turn-discard trigger
GLITCH blade.discard (code 0): when an unplayed mounted card is discarded during turn refresh, grant its living owner up to two blades, once per owner per new turn. No field bonus, no recursive event, no trigger from played cards or copies. Battle-local ledger scopes the operation to owner and turn. This is the first explicit event hook, not a generic event bus. Provisional budget 30. Production drops unchanged.

## Delayed and thermal cores
CHRONOS blade.delay replaces code 1 with a terminal next-turn payload of 45 damage per consumed blade. Queue maximum eight; reject cast before payment when full. Resolve after turn refresh, before sandbox predictions; dead source cancels. No attack bonus or immediate damage affix, retention, refund or follow-up. OVERDRIVE heat.strike modifies code 11: consume up to 40 current heat before normal card heat, add two damage per degree to base 80. Values provisional; production drops unchanged.

## NEXUS and GENESIS first cores
swap.guard: code 6 in incoming AI hand grants 80 shield on voluntary swap, once per owner per turn; forced swap excluded. blade.spawn: code 0 on cast creates a temporary unmodified code 0 card if hand has room (five), once per owner per turn. Temporary card uses ordinary cost/heat, never enters discard/exhaust, expires at refresh, cannot inherit MODs. Values provisional. Delay conflicts now symmetric for follow-up/refund. Production drops unchanged.

## User correction: simultaneous hands (supersedes swap design)
All participating AI hands are visible and directly playable, with shared energy and independent heat/resources. NEXUS handoff now arms on code 6 cast; next successful cast by a different AI in the same turn grants that caster 80 shield. Once per source owner per turn; no swap trigger. Stable legacy ability ID retained. Owner-addressed cast command added; old commands retained for replay compatibility. Enemy targeting remains legacy until separately specified; no automatic retarget on casting. Legacy IMGUI still needs migration. Future NEXUS effects should strengthen next card or next different caster, not switching.

## Card relay rules
CardRelay replaces the single handoff slot. Guard: next other AI cast +80 shield. Attack: code 6 arms +30% damage for next other AI immediate attack (not delayed blade). Cooling: code 0 arms -8 positive heat gain for next cast by any AI, including source. All expire on turn refresh, consume only after successful validation, arm after consumption, once per source owner per kind per turn. Different kinds may combine; at most one entry per kind consumed per cast, FIFO among eligible entries. Cooling never reduces pre-existing heat. No switching. Provisional values; production drop pool unchanged.

## V0.19 instruction properties (initial implementation)
Separate activation limit, persistent program, hand retention and post-cast destination. Unique means once per battle per owner/card ID; Exhaust is a destination, not an activation limit. DrawTop is deterministic priority on next draw; DrawPool joins random draw. Temporary cards expire and cannot be patched. MOD traits describe capabilities independently of family and rarity. Initial native code 4 retains existing turn-only field behavior and exhaust destination; do not silently change legacy replay semantics. Eternal Blade Field and eight variants remain proposed until integrated with versioned decks and rewards. No voluntary character switching in new mechanics.

## V0.19 remaining field variants
ECO generates one actual blade per turn and refunds one Wh per three generated, using the shared two-Wh cap. CHRONOS removes Unique, routes DrawTop and refreshes two turn-start ticks. GLITCH counts native IDs 0–7 discarded on hand refresh, capped five attempts per turn. NEXUS counts successful casts by other AI, capped four attempts per turn. GENESIS adds one temporary unmodified native blade card at turn start if hand has room, with a separate temporary ID from cast-generated cards. All are exclusive field rewrites, no switching. Values provisional. Code 22 remains outside production decks and reward generation; no tests or compilation.
