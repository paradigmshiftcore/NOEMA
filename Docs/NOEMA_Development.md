# NOEMA — Unity 技术开发与验收规范

版本：TDD 1.0；设计基线：NOEMA_GDD_v0.16.md 第16章优先，其他章节仅在不冲突时适用。本文件是拟定的工程实施规范，不代表现有 Unity 项目已实现。禁止按日期或周数推进；以依赖与验收门禁推进。

## 1. Codex 开工协议
1. 读取根目录 AGENTS.md、本文件及 GDD；检查 ProjectSettings/ProjectVersion.txt、Packages/manifest.json、现有 asmdef、场景、Prefab、测试和 git diff。不得假定 Unity 版本、渲染管线或插件。保留用户现有修改。
2. 输出当前系统清单、缺失项、拟修改文件、依赖、验收用例；选择第一个未通过门禁的任务。先复用现有系统，不创建同功能第二套系统。
3. 每次只交付一个可验证的功能切片及其测试、编辑器配置入口、使用说明。不得先批量生成空壳系统。
4. 完成后编译、执行 EditMode/PlayMode 测试及必要的手动检查；记录命令、退出码、日志路径、通过/失败数量。无法运行 Unity 时标记 BLOCKED 或 UNVERIFIED，不得声称通过。
5. 更新 Docs/DevelopmentStatus.md：任务ID、状态、变更文件、测试证据、风险、下一任务。状态为 TODO / IN_PROGRESS / BLOCKED / UNVERIFIED / PASS。只有验收证据齐全才能 PASS。

## 2. 规则与待定项
- AI 拥有 MOD、人格、记忆；Frame 拥有原生指令、硬件与故事。配置以 AIId+FrameId 标识；MOD 不随换体转移。
- GB=全部归档实例容量；W=基础功耗+已搭载实例功耗；Wh=战斗电量。取消 TOPS。未归档不占 GB，未搭载不耗 W。
- 战后完整度继承，无默认回血；胜利修复 MOD 按战后修复前快照计算，封顶且只结算一次。
- 普通节点禁止编辑；修复仅维修及队伍调整；重构允许归档、培养、改造、指令编辑及队伍调整，不回血。新 AI/Frame 仅局外研发。队伍调整只在出战选择和休息节点。无独立 Build 菜单。
- 卡牌副本不自动继承 MOD；实例独立。所有配置提交检查所有权、兼容标签、演化权限、分类上限、GB/W、卡组最小数量和攻击牌。
- 尚未确定：继承构筑、失败保留、锚点、新加入成员状态、优化压缩概率、部分战斗时序及队伍电量共享规则。用可替换 Policy 和明确标记的测试配置隔离；正式规则必须用户批准。不得将测试假设写成最终规则。初期可采用 GDD 16.7 的携带配置、回归后处理待归档奖励假设；失败及新成员状态必须在测试配置明确声明。

## 3. 项目结构（建议，先与现有项目核对）
```text
Assets/NOEMA/
  Runtime/Core/          # ID、结果类型、随机源、事件契约
  Runtime/Content/       # Definition、Catalog、校验
  Runtime/AI/            # AI成长、所有权、演化
  Runtime/Frame/         # 机体、绑定、硬件
  Runtime/Cards/         # 卡牌实例、派生卡组
  Runtime/Modules/       # MOD、预算、指令编译
  Runtime/Combat/        # 战斗规则与原生协议
  Runtime/Dive/          # Run、地图、节点、权限
  Runtime/Rewards/       # 掉落、经济、归档
  Runtime/Persistence/   # DTO、版本迁移、存档
  Runtime/Presentation/  # UI、镜头、动画、音效
  Editor/                # 独立内容编辑工具
  Tests/EditMode/
  Tests/PlayMode/
  Content/               # ScriptableObject资产
  Prefabs/ Scenes/ Art/
Docs/
```
使用 NOEMA.* 命名空间。asmdef 按实际依赖拆分，禁止循环引用；Editor 不进入运行时程序集。Core/领域逻辑尽量纯 C#，不依赖 UI、Animator、Scene 或全局单例。Presentation 调用应用服务并订阅只读快照和事件；动画不得决定伤害结果。CompositionRoot 负责注入依赖；不允许每个系统自己 FindObjectOfType 或 Resources.Load 硬编码路径。不要引入未经批准的第三方依赖。

## 4. Inspector 与 C# 规范
可调参数、资源引用、Prefab、Transform、动画配置优先 Inspector 暴露；public 字段用于安全的配置数据，运行时状态采用 private setter 或只读属性及受控命令，避免任意脚本直接修改 HP、库存和权限。所有 public 类型/方法写 XML summary；Inspector 字段写中文 Tooltip，标明单位、默认含义及范围；必要时 Header、Min、Range、OnValidate。OnValidate 只用于编辑期检查，业务层仍需校验。序列化字段改名使用 FormerlySerializedAs；保留 .meta 和 GUID。
```csharp
using UnityEngine;
namespace NOEMA.Content
{
    /// <summary>机体硬件基础配置；不保存运行时损伤。</summary>
    [CreateAssetMenu(menuName = "NOEMA/Frame Definition")]
    public sealed class FrameDefinition : ScriptableObject
    {
        [Header("基础硬件")]
        [Tooltip("机体最大完整度（INT），必须大于0。")]
        [Min(1)] public int maxIntegrity = 1000;
        [Tooltip("机体供电上限（W），不等同于回合电量。")]
        [Min(1)] public int supplyWatts = 150;
        [Tooltip("达到此温度（°C）触发强制冷却。")]
        [Min(1)] public int thermalLimit = 100;
        [Tooltip("每回合散热量（°C）。")]
        [Min(0)] public int dissipation = 25;
        [Header("表现资源")]
        [Tooltip("战斗机体表现Prefab，不负责战斗结算。")]
        public GameObject battlePrefab;
    }
}
```
以上仅接口风格示例，不是要求覆盖现有类。数值全部从配置资产读取；禁止在 UI、角色名判断或 switch(cardName) 中硬编码机制。公共命令返回 Result/错误码；错误提示可本地化。事件订阅须解除；不使用每帧轮询刷新静态 UI。

## 5. 数据所有权与系统接口
| 系统 | 独立职责 | 输入→输出 |
|---|---|---|
| ContentCatalog | 定义检索、稳定ID、引用校验 | ID→Definition |
| AIService | AI创建、成长、归档所有权 | 命令→AI快照 |
| FrameService | 机体硬件、绑定 | AI/Frame ID→绑定结果 |
| DeckCompiler | 原生卡+结构MOD+技能MOD | 配置→DerivedDeck/错误 |
| BudgetValidator | GB/W/兼容/演化校验 | 候选配置→错误列表 |
| InstructionCompiler | 触发、条件、执行、反馈 | MOD组合→可执行指令 |
| CombatEngine | 回合、手牌、伤害、温度、协议 | BattleCommand→事件/快照 |
| DiveService | 地图、队伍、节点、状态转换 | RunCommand→RunState |
| AccessPolicy | 操作权限 | Context+Action→允许/拒绝 |
| RewardService | 区域掉落、奖励、归档交易 | seed+区域+深度→奖励 |
| ProgressionService | 强化、优化、压缩、经济交易 | 命令→事务结果 |
| SaveService | 存档、恢复、迁移 | DTO→版本化文件 |
| UIManager | 页面栈、上下文、返回 | UIContext→页面 |

Definition 使用 ScriptableObject 只读定义；AIProfile、FrameInstance、LearnedModuleInstance、SavedConfiguration 为永久数据；RunState 保存 RunId、seed、节点、成员、损伤、奖励、临时配置及已结算标记；BattleState 保存每成员手牌/抽牌堆/弃牌堆/消耗区、温度、护盾、原生资源、回合、敌方意图及 RNG 状态。战斗结束将损伤提交 RunState，不得覆盖 Definition。所有实例使用稳定 ID，存档不使用 Unity 对象引用或列表索引作为身份。奖励、维修、强化采用原子事务及唯一操作ID，重复请求不得重复扣费或发奖。

## 6. 开发门禁（无时间估算）
### G0 工程基础
建立目录、程序集、配置目录、测试框架、测试入口场景、日志和确定性随机接口。先检查现有项目，保留现有渲染管线。验收：项目可编译；空测试场景启动；相同seed产生相同序列；Editor程序集不进入Player。
### G1 深潜骨架
实现 DomainDefinition、NodeDefinition、RunState、地图生成、出战选择、节点状态机、报告和返回入口。先用可控固定地图，再实现种子分支地图。节点类型：普通/高危冲突、事件、修复、重构、Boss。战斗接口可先接测试替身，但不能标记完整深潜通过。验收：仅相邻可达节点；无死路；Boss可达；重复点击不重复进入；胜败均能结算并开始新Run。
### G2 完整战斗
先实现独立 CombatEngine，再连接 UI。支持真实抽牌/洗牌/弃牌/消耗、费用、目标校验、敌方意图、伤害/护盾、温度/强制冷却、角色切换、死亡、胜败。至少 REI 与 AEGIS 两套真实协议，不能使用通用攻击替代第二机体；REI六张原生指令及飞剑生成/释放/递归/护体/剑域/回收；AEGIS护盾吸收与冲击记录/反击。队伍成员独立卡组和状态；切换不刷新已消耗资源。电量共享与补充、抽牌数量等未锁定项采用显式测试配置。事件链包含来源、父事件、深度、次数预算；追加执行不得无限自触发。过热立即锁定，按GDD测试两个完整回合；返电共享上限2次按原规则验证。验收：真实多回合战斗、两成员切换、敌方行动、牌堆守恒、无负资源、死亡成员不能出牌、胜败只结算一次。
### G3 深潜闭环与基础MOD（首个可玩里程碑）
接入战斗奖励三选一、待归档、区域掉落、修复、重构、队伍调整、基础技能/结构/全局MOD、配置校验、报告及本地存档。最少支持数量增幅、递归释放、指令复制、指令剔除、自我修复、热优化、能源回收。提供测试地图保证可访问两类休息节点及Boss。验收：从测试入口完整走完至少三场战斗、一次修复、一次重构、Boss及回归；另测失败路线；退出重启可恢复；战后损伤继承；获得MOD后必须归档并搭载才生效；换队不回血。G0–G3全部PASS才允许扩展局外内容。
### G4 完整构筑与内容工具
完成四阶段指令编译、兼容/演化、同名随机实例、结构MOD可逆、概率强化、优化、压缩、全局MOD。编辑器支持新内容无代码接入既有效果；新增机制可通过独立 EffectHandler/NativeProtocol 扩展。验收：编辑器创建卡牌与MOD后直接进入测试战斗；无核心代码改动；非法配置原子拒绝；递归事件链有界；强化失败扣费、补偿、成功清零；供电超限不提交。
### G5 局外管理
实现 HOME、Frame列表/详情（属性、AI绑定、指令、改造、故事）、AI列表/详情（培养、演化、MOD、记忆）、研究、道具。重构复用相同页面和服务；返回节点而非首页。取消独立Build/编队菜单。验收：换AI保留所有权；新AI零MOD；研究仅局外；从Frame指令编辑器可查看当前AI兼容MOD；所有权限由服务强制执行。
### G6 内容扩展
逐一实现 NYX未来队列、ECHO记忆镜像、IRIS感染、VERA温度协议；每个协议单独测试后接入。增加意识域、敌人、事件、区域专属奖励、深度记录、AI觉醒与故事。验收：每个机体有独立原生机制和完整卡组；区域/深度门槛正确；AI记忆与Frame故事分离。正式继承规则未经批准不得宣称完成。
### G7 表现与移动端验收
独立角色/背景/卡牌插画、动画和音效；后侧三分之四战斗镜头、底部扇形手牌、长按详情、支援拖拽。横屏1920×1080参考、安全区、不同宽高比；右侧折叠菜单仅首页，右上活动/道具/设置；无摇杆/攻击按钮。深浅背景文字对比度检查（普通文本建议4.5:1）；触控不遮挡关键数据。性能预算由实际目标设备测量后确定，不虚报帧率。验收：实际设备或明确标注模拟器测试、存档恢复、连续多Run、无阻塞异常、资源释放及UI截图审核。

## 7. 独立 Unity Editor 工具
工具随所属系统同步开发：G0目录校验；G1区域地图；G2机体/卡牌/敌人；G3 MOD与掉落；G4完整指令编辑；G5 AI/经济；G6事件故事。统一入口 Tools/NOEMA，独立 EditorWindow，不依赖运行时场景。通用布局左侧可搜索列表、右侧详情、顶部 New/Duplicate/Save/Validate/Delete；批量选择和批量操作；删除前显示引用并确认；稳定ID重复检查；Undo、SerializedObject、AssetDatabase 保存，禁止静默删除被引用资产。支持验证报告定位到资产。预览不得污染正式资产。
| 编辑器 | 必备字段与功能 | 验收 |
|---|---|---|
| Frame Editor | ID、名称、属性、原生协议、卡组、Prefab、头像、动画、故事引用 | 新机体资产可选、预览、引用有效 |
| AI Editor | 初始类型、GB/W、成长、演化、人格模板 | 新AI模板创建实例时零MOD |
| Card Editor | ID、图、Wh、热量、目标、标签、效果列表、动画 | 实时描述预览、测试出牌 |
| MOD Editor | 分类、适用标签、GB/W、效果、随机范围、等级、概率、来源 | 同名独立实例、兼容预览 |
| Instruction Editor | Trigger/Condition/Execution/Feedback、预算、事件链 | 编译预览、非法组合拒绝 |
| Enemy Editor | 属性、意图、行动序列、阶段、掉落 | 测试战斗意图与行动一致 |
| Domain/Map Editor | 区域、深度、节点权重、边、Boss、锚点 | seed预览、可达性验证 |
| Loot Editor | 区域/深度/稀有度、权重、候选池 | 固定seed抽样、门槛检查 |
| Event/Story Editor | 文本、选项、条件、奖励、记忆与章节 | 分支预览、奖励仅一次 |
| Economy Editor | 成本、成长曲线、概率、材料 | 非法值检查、概率预览 |
| Battle Sandbox | 选择队伍、卡组、MOD、敌人、seed、初始状态 | 单步执行、事件日志、重放 |
| Content Validator | 全库ID、引用、预算、缺失资源、地图、文本 | 可点击错误定位，构建前阻断严重错误 |

## 8. 审核矩阵（最低必测）
| ID | Given / When | Then |
|---|---|---|
| T01 | AI归档10个1GB，仅搭载24W和8W，基础60W | GB=10，W=92 |
| T02 | 候选配置超GB或W/不兼容 | 拒绝且旧配置不变 |
| T03 | AI换体 | MOD与记忆仍属原AI；重新校验 |
| T04 | 复制卡牌 | 新ID，无自动继承MOD；卸载结构MOD可逆 |
| T05 | REI生成3剑并释放 | 3次命中，按定义伤害，资源正确 |
| T06 | AEGIS护盾150承受200 | 记录150冲击，损伤50 |
| T07 | 电量不足、过热、死亡或非法目标出牌 | 不扣费、不移动卡牌、不触发效果 |
| T08 | 达耐热上限并切换成员 | 原成员仍冷却，完整两个回合后解除 |
| T09 | 切换成员/抽牌堆耗尽 | 不重复刷新资源；合法洗牌，实例守恒 |
| T10 | 递归、后台、返电组合 | 有界执行，来源可追踪，返电上限生效 |
| T11 | 战后剩400/1000，无修复MOD | 下一战仍400 |
| T12 | 同时自我修复与再生协议，战后400 | 恢复50+90=540；重复结算不再增加 |
| T13 | 修复节点免费30%，连续提交两次 | 仅一次恢复300，封顶 |
| T14 | 普通节点调用升级服务/修复调用编辑/重构调用维修 | 全部拒绝，即使绕过UI |
| T15 | 受伤成员退出队伍后重新加入 | 损伤不重置 |
| T16 | 强化失败（注入固定RNG） | 扣成本、不降级不销毁、补偿+5个百分点 |
| T17 | 强化成功但候选功耗超限 | 事务不提交；不得消耗材料或改变实例 |
| T18 | 区域或深度不满足掉落条件 | 不进入奖励池 |
| T19 | 奖励重复点击/重启恢复 | 不重复发放 |
| T20 | 保存后重启 | ID、随机实例、节点、损伤、维修标记、奖励与RNG一致 |
| T21 | 重构进入Frame/AI/MOD子页再返回 | 回到原重构节点，保留上下文 |
| T22 | 新AI开发 | 扣正确材料、零MOD；局内拒绝 |
| T23 | 地图多seed生成 | 无不可达Boss、无非法边；失败seed可复现 |
| T24 | UI横屏不同宽高比 | 无裁切、黑字黑底、重复导航、无效按钮 |
| T25 | 新建卡牌/敌人/掉落资产 | 校验通过后可直接在Sandbox使用 |

每个任务新增正常、边界、非法、重复提交测试。EditMode覆盖纯规则；PlayMode覆盖页面、场景、交互、保存恢复；设备测试覆盖触控与性能。随机测试注入固定随机源，不依赖概率碰巧通过。所有验收必须引用实际测试方法或手动步骤、预期/实际及证据。失败不得删除测试规避。

## 9. 存档、UI和交付要求
存档采用版本化DTO、临时文件写入后替换、备份与损坏检测；迁移测试保留旧存档。测试数据与正式存档分离；不要在进入战斗时重建RunState。UIContext包含AIId、FrameId、RunId、NodeId、AccessMode；导航栈保留来源。UI只展示服务返回的合法状态，不能自行修改库存或HP。美术缺失使用明确占位，不将整张概念截图作为可交互HUD。

## 10. 每次任务交付模板
```text
Task ID / Gate:
设计依据及待确认项:
新增/修改文件:
Inspector配置与编辑器操作步骤:
测试命令、环境、退出码、日志:
测试结果（预期/实际）:
手动验收步骤及截图:
未完成/风险/阻塞:
状态: PASS / BLOCKED / UNVERIFIED / IN_PROGRESS
下一任务及依赖:
```
最终审核以可运行工程、可复现测试、可编辑内容和真实操作流程为准，而非代码行数或页面数量。当前文档未对任何Unity项目执行编译或测试。

## 11. V0.18 随机 MOD 与再编译实施计划
- G4-R01：独立纯C#稀有度、预算、成熟度、词缀品质规则；不改变现有Chip与随机流。
- G4-R02：稳定能力定义ID、兼容标签、确定性生成器、版本化实例DTO；只允许已实现效果，保存最终词缀；旧实例无损迁移，保留原始ID/数值。
- G4-R03：统一预算及协同验证、GB/W下限、触发来源和全局安全限制；编译器支持后才接正式奖励。
- G3-R04：六种事件，单次授权、候选持久化、原子扣费与确认；复用现有节点命令，不改普通节点权限。
- G5-R05：永久档案与Run快照隔离、材料账本、分解、成熟/强化/再编译事务；继承规则未确认前禁止永久写入。
- G7-R06：独立可编辑 Enhancement/Evolution/Recompilation/Salvage 页面，Research入口；详情保留实例上下文，候选对比局部面板，统一UI，家族与稀有度独立识别。先做只读规则预览，不假装真实交易。
- 验收：同seed同结果、无非法组合、概率归一、低品质可培养、候选拒绝不丢原词缀但不退生成成本、重载不重抽、重复命令不重复扣费、旧存档不变、无无限触发、所有页面返回正确上下文。当前用户要求不执行测试；标记UNVERIFIED，不提高门禁。
