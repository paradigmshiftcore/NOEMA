# NOEMA 跨平台发布与 Codex 交接
状态：2026-12-16，用户要求暂缓网页版，继续游戏核心开发。

## 用户要求
- 唯一正式开发源为现有 Unity 6000.2.9f1 项目；ChatGPT 与 Codex 共用 GitHub，Codex 仍负责面板等最终产品开发。禁止 React/JS 重写游戏。
- 正式成品支持 Windows、iOS、Android；WebGL 仅作为在线测试渠道，直接导出现有游戏及资源。
- 网页最终交付一个可直接打开的链接，优先同一地址更新；不使用 Vercel。GitHub Pages 是候选方案，须确认仓库权限、公开范围及产物大小后再启用，不擅自公开私有项目。
- 使用 Unity Personal 免费版；正式品牌启动画面不依赖 Unity Logo，Unity 6 可关闭 Splash Screen，网页模板另行检查。
- UI 保留边距，适配屏幕比例、安全区及鼠标/触屏；领域逻辑和存档格式跨平台统一，平台存储实现独立。iOS 签名与 Android SDK/签名另行验证。
- 网页版当前暂停，不阻塞 G2/G3 开发；用户重新要求时再恢复。

## 已有工作与阻塞
- Assets/NOEMA/Editor/WebGLBuilder.cs：Tools/NOEMA/Export WebGL Test，Bootstrap 场景输出 Builds/WebGL；暂用无压缩便于静态托管。
- .github/workflows/webgl-test.yml：GameCI Unity WebGL 构建及 artifact 上传。首次 run 49779530574 在授权检查失败，未进入 C# 编译；无可试玩产物。
- 当前 GitHub 连接不能写 Secrets。恢复时由用户或本地 Codex 使用合法 Personal 授权配置，或使用已激活 Unity 的本地构建环境；不得泄露密码/授权文件，不绕过授权。
- 恢复步骤：核对 Unity Web Build Support，实际编译与测试，浏览器存档持久化/恢复、输入、字体、加载和性能验证；确认发布访问范围后配置 GitHub Pages，验证实际链接及版本。不要声称未验证的构建成功。
- 不将 WebGL 暂缓计为核心功能完成，不修改现有正式游戏规则。
