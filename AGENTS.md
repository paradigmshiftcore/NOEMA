# NOEMA — Codex 工作指令

适用于整个 Unity 仓库。先阅读 Docs/NOEMA_GDD_v0.16.md 和 Docs/NOEMA_Development.md。若文件在根目录则读取对应根目录文件。GDD 第16章覆盖旧版冲突；技术规范不得擅自改写玩法。遇到不确定规则记录待确认，使用隔离的测试Policy，不把假设当正式设计。

## 工作顺序
- 先检查现有Unity版本、包、代码、场景、Prefab、git状态、测试与 Docs/DevelopmentStatus.md；保留用户修改，不擅自升级Unity或安装插件。
- 选择技术文档中首个未通过的门禁及最小可验证任务。优先完成 G0–G3 深潜闭环，不先制作完整主菜单、剧情或六机体内容。
- 实现独立系统及对应编辑器工具、测试、Inspector配置说明。避免重复管理器、硬编码角色/卡牌、全局可变状态。
- 配置字段优先 public 或 SerializeField，中文 Tooltip/Header、单位、范围；public API XML summary。运行时状态受控修改，不能为了public而破坏业务校验。
- Definition与实例分离，稳定ID，确定性随机，领域逻辑不依赖UI；UI不直接改HP、库存或权限。保留.meta/GUID；不覆盖无关资产。
- 运行实际编译与测试，记录证据。Unity不可用则明确UNVERIFIED；不声称已通过，不伪造截图或日志。不删除失败测试以通过审核。
- 更新 Docs/DevelopmentStatus.md，列出文件、配置步骤、测试结果、阻塞、下一任务。所有门禁按TDD审核矩阵逐项通过后才推进。

## 禁止事项
禁止独立Build主菜单、局外常驻编队、TOPS属性、默认战后回血、MOD随Frame转移、卡牌副本自动继承MOD、普通节点编辑、修复节点升级、重构节点回血。禁止未经批准锁定构筑继承、失败惩罚、锚点、新成员初始状态等未定规则。

## 首次任务
只进行工程审计并实现G0中缺失的基础能力，提供实际可执行测试及状态记录；若G0已通过则进入G1。不得一次性生成整套游戏空壳。每次任务按技术文档第10节交付。

## 跨平台发布
阅读 Docs/PlatformReleasePlan.md。Windows、iOS、Android 为正式目标；WebGL 直接导出同一 Unity 项目，目前按用户要求暂停，不阻塞核心门禁开发。
