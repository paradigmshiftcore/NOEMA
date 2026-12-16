
第十一批：实验性 TriggerModAsset 支持触发、来源/事件温度条件、数据指令执行，反馈暂由统一结算负责；Sandbox 可注册/注销测试MOD，新增切换触发回归测试。尚未接入正式AI归档、容量、供电、兼容性、演化或独立反馈阶段，不视为完整四阶段编译。温度条件读取事件快照，切换事件快照可能来自离场机体，需修正后验收。UNVERIFIED。


第十批：新增 FrameDeckAsset 与 BattleSandbox EditorWindow，可配置种子、敌方数值、两组牌组资产、注入数据牌、切换、出牌、结束回合及查看事件父链/因果链。测试不写入正式资产或存档。机体资产仅覆盖牌组与稳定ID，仍固定八槽、两机体；不是完整 Frame/AI 定义。新增实际战斗资产测试，尚未运行 Unity；未实现 Sandbox 导出、MOD 配置、完整编辑器 CRUD 或正式存档接入。G2覆盖率不变。
# Demo 07 · 开发中 / UNVERIFIED

第九批：新增 CardLibraryAsset ScriptableObject、CardLibraryInspector 与 Unity meta；可通过 Create > NOEMA > Card Library 创建定义库，Inspector 编辑定义与效果列表，验证并编译全部定义，拒绝重复键。字段增加中文提示，新增资产验证测试。尚未生成正式卡牌资产、接入默认角色或存档，也未实现专用图形编辑器、MOD编辑器及Sandbox。所有测试 UNVERIFIED，覆盖率不变。

第八批：Loadout 支持可选数据定义槽位绑定，保持原生槽位ID与独立副本ID；复制重新从定义创建，不继承原牌 MOD。未声明兼容性的数据牌拒绝 Boost/Echo/Power；Cool/Copy/Trim 仍沿用现有检查。旧 MOD 编译固定排序，先冷却后返电降温，可能改变旧存档中不同安装顺序的结果，需回归验证。新增槽位与干净副本测试。绑定目前仅运行时 API，尚无正式资产、编辑器、存档或完整四阶段 MOD 编译；现有默认牌组不变。所有测试 UNVERIFIED，覆盖率不变。

第七批：新增可序列化 CardDefinition / EffectSpec / CardCatalog，支持稳定定义键、独立实例ID、定义快照、伤害/护盾/治疗/资源增减/状态六种数据效果、目标兼容与资源预检查。普通数据卡可不新增 Battle 分支。现有12张原生牌仍使用 NativeRules；尚未接入正式资源资产、Loadout、MOD编译、存档和编辑器。资源预检查采用保守的总消耗预付条件，不计同卡先生成的资源；单卡最多32个效果，均为暂定技术约束。新增数据卡与非法定义测试 UNVERIFIED，G2覆盖率不变。

第六批：新增 ReactionRule，按事件产生顺序与规则注册顺序，在命令结算边界处理响应；支持注册/注销、来源机体、费用/资源/过热检查、统一结算及 Cause 跨根事件因果链接。响应事件不再次触发响应，最多32条注册规则，沿用每机体每回合一次自动执行额度；这些是暂定策略。新增敌方状态容器与到期清理。当前事件仍是字符串快照，Damage 包含零伤害结算，响应为命令后而非逐击即时；未实现正式触发条件编译、敌方多目标、注册持久化、状态变化专用事件或 Sandbox。Cause 指向的历史事件可能被日志裁剪。新增测试均 UNVERIFIED，G2覆盖率不变。

第五批：新增 StatusSet / StatusGrant，支持机体独立状态、叠层上限、消耗、回合到期及战斗生命周期；新增 DelayRequest / ScheduledCard，保留来源机体与目标、按插入顺序在回合开始处理、重新检查电量/资源/过热/目标，复用统一结算。临时限制队列32条、延迟1–20回合、同机体与自动指令共享每回合一次额度；不满足条件直接取消、叠层刷新采用较长到期时间，均为待确认技术策略，不是锁定正式角色规则。尚未接入敌方状态、事件订阅、正式卡牌资产、存档迁移及Sandbox；现有原生牌不生成这些新效果。新增状态与延迟测试 UNVERIFIED，G2覆盖率不变。

第四批：手动与自动指令统一 Settle 伤害/逐击/温度结算，根指令独享返电反馈；自动执行记录独立父事件与费用。动态预留日志容量，超量命中合并记录而非固定56击阈值。新增每机体独立字符串键协议状态及可组合效果委托，供未来角色扩展；尚未接入正式定义资产、状态生命周期、延迟调度、存档版本迁移或 Sandbox。新增组合效果、协议隔离、自动逐击及预算测试。所有测试仍 UNVERIFIED，G2覆盖率不变。

第三批：CardRule / NativeRules 将12种原生指令的目标、条件、消耗牌堆和效果从 Battle switch 中抽离；新增自定义 Card 构造入口、EffectResult 与独立 EffectBudget。新增可选自动指令执行路径，检查电量、协议资源条件、目标、死亡和过热，每机体每回合一次，忽略追加指令产生的后续追加。现有原生规则不主动生成自动指令，保留旧行为。自动执行目前只支持直接伤害及 handler 状态变化，尚未统一逐击、返电和反馈管线；每机体一次是暂定实现，需核对正式规则。自定义定义尚未接入 Loadout、存档、编辑器或资源资产，队伍仍固定两人，Pilot 专属状态仍需抽象。新增测试覆盖自定义牌、自动费用/过热及预算边界，均 UNVERIFIED。G2覆盖率不变。

第二批：飞剑逐击结算（保留总伤害舍入，超过56击合并剩余伤害）、追加剑击父链、最大事件深度4、完整命令链日志裁剪（4096条上限）、全队共享每回合2Wh返电上限及回归测试已提交。此处替代下方第一批关于逐剑、返电、日志增长的待办描述。尚未实现通用递归效果执行器、自动执行资源费用及逐次温度检查；当前预算仍为追踪预算。旧存档如含超出新返电上限的历史命令，重放可能改变结果，须本地验证。G2覆盖率不变，所有新增测试 UNVERIFIED。

本分支第一批：Battle.cs 增加命令根事件及费用、效果、返电、伤害、温度、敌方攻击和回合开始快照；DemoTests.cs 增加确定性与非法命令回归测试。保留 Demo 06 结算行为及重放规则，无新增 Inspector 配置。每命令 64 条追踪记录为临时技术预算，不是通用效果执行预算；目前仅一层子事件，未实现递归分发、逐剑命中、全队返电修正、完整状态追踪或 Sandbox。G2 不提升覆盖率。长局追踪内存增长待处理。

本环境无 Unity，编译、EditMode、PlayMode、构建均 UNVERIFIED。关闭 Unity 后在本地运行 Test-G0.ps1，核对 XML 和日志；再验证旧存档重放。下方测试通过记录仅属于历史 Demo 06，不适用于本分支。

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


