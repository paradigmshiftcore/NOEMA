# V0.19 Universal card rewrites
User direction: every native card, including future frames, must have distinct build directions, not just Eternal Field. No character switching; all AI hands remain available.
Family order: RECURSION / OVERDRIVE / BASTION / ECO / CHRONOS / GLITCH / NEXUS / GENESIS.
## Candidate matrix (not implemented or balanced)
| Native code | Card | Eight candidate directions in family order |
|---|---|---|
|0|剑影生成|partial repeat / heat for blades / blade shield / cheaper smaller generation / delayed blades / discard blades / next ally card buff / temporary blade card|
|1|万象归一|retain blades / heat burst / blade shield / consumption refund / delayed attack / missing-blade damage / next ally attack / temporary attack|
|2|递归剑式|persistent retention / heat repeat / shield on release / next consumption discount / retain pending effect / discard activation / ally resource relay / temporary blade after release|
|3|剑影护体|partial blade refund / larger consumption shield / shield counter / refund on surviving shield / carry shield / shield to blades / ally shield / temporary defense|
|4|无限剑域|stack field / thermal field / guard field / energy field / extend duration / discard field / ally field / temporary card threshold|
|5|回收协议|retain blades / heat to damage / blades to shield / blades to energy / draw top / heat for blades / ally cooling / temporary cooling|
|6|防御协议|partial repeat / heat shield / absorption counter / shield depletion refund / shield carry / shield to damage / ally shield / temporary defense|
|7|反制执行|retain impact / heat burst / impact to shield / impact refund / delayed attack / shield instead of impact / ally attack relay / temporary strike|
|8|冲击解析|partial repeat / heat impact / shield to impact / threshold refund / persistent impact / discard impact / ally attack impact / temporary impact card|
|9|装甲重构|retain impact / heat repair / overheal shield / cheaper impact / timed repair / HP for impact / team repair / temporary repair|
|10|紧急散热|partial repeat / cooling damage / cooling shield / threshold refund / persistent cooling / discard cooling / ally cooling / temporary cooling|
|11|重装打击|partial repeat / heat damage / shield damage / conditional discount / delayed follow-up / discard damage / ally attack relay / temporary attack|
|22|永恒剑域|existing eight field modes; see mechanism design|
Codes 12–21 are sandbox skills; extend the same matrix when their official designs are approved.
## Architecture
Use typed triggers, conditions, operations, target selectors, property patches and limiters. Unique is independent of exhaust/destination; changing destination alone must not remove the once-per-battle restriction. Persistent, retain, innate, transient, delayed, relay, stacking and refresh are independent dimensions where compatible. Shared operations must be reusable across cards; card-specific recipes express semantic compatibility, not arbitrary scripts. No copied MOD, no recursive self-trigger, bounded queues and refunds. One primary rewrite per card, optional compatible property/numeric/cross-family extensions subject to budget. Family identity and rarity independent. Candidate values and exact compatibility require design review. No tests or compilation performed.

## Approved card visual language
Neutral blue-gray card, rounded thin border, Wh top left and signed temperature top right, geometric skill artwork, owner and instruction category, Chinese and English name, independent property labels, final effect description and two MOD slots. Family identity and rarity remain separate. Shared data-bound UI Toolkit view for deck, detail and combat; compact combat mode omits secondary details. Artwork, exact slot visualization and full variant localization remain pending. No tests or compilation.

### Shared card view refinement
Full card view uses scalable procedural line glyphs, separate cost/heat header, property pills, bilingual field and convergence variant names, and two visual sockets. Glyphs are placeholder geometric designs, not final per-skill artwork. Compact battle cards omit artwork. Sockets are informational until independent editor integration. No tests or compilation.
