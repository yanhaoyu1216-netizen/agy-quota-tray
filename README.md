# Mac Subscreen · 麦金塔副屏 (AGY / Codex / Claude 额度 & 系统资源监控)

一个零第三方依赖、纯原生 WinForms + GDI+ 编写的 **1984 Macintosh（铂金麦金塔）风格** Windows 10/11 桌面副屏与系统托盘工具。

## 主要特性

- **桌面麦金塔悬浮副屏**
  - 自动轮播 **AGY (Gemini / Claude & GPT)**、**Codex (GPT)**、**Claude Code** 订阅剩余额度与 **CPU / 内存 / GPU** 实时状态。
  - 支持自由拖拽位置、折叠/展开、独立品牌进度条配色（Codex 紫、Claude 暖橙、AGY 状态绿/琥珀/红）。
  - 内置 **WASAPI Loopback 音频频谱**：系统播放音频时通过 1024 点基-2 FFT 实时渲染 16 段复古方块频谱与黑色“顶飞”峰值帽，穿过卡片缝隙贯通上下双卡背景（顶部额度卡浅色低对比度磨砂、底部时钟卡带白色文字保护光环），静音时零占用隐藏，且支持 **默认播放设备切换后自动重绑恢复**。
- **右下角托盘双标签弹窗**
  - **额度监控**：一次并行查询多路订阅剩余额度——AGY 与 Codex 通过官方本地接口/app-server 零消耗查询，**Claude Code 直接读取本地 `~/.claude/.credentials.json` 经代理走 OAuth HTTP 接口查询并支持自动续签 Token**（彻底避免拉起 `claude.exe` 导致屏幕闪出黑色命令行窗口，**0 token 消耗**）。
  - **系统资源**：CPU / 内存 / GPU 复古三环仪表盘、Top 6 进程排行（支持合并同名/逐个进程切换）、父级进程链、PID / 路径 / 命令行详情。
- **1984 麦金塔复古外观调参**
  - 内置实时调参面板与多组预设，可调节 `CRT / 72DPI 像素` 渲染、扫描线、暗角、颗粒、泛黄与退饱和度。
- **STM32 硬件串口副屏同步（`USB_SLAVE` CDC）**
  - 每秒发送 `S|...` 全量状态帧（时间、天气/未来时段、三路订阅额度、CPU/内存/网络/代理延时）；有音频播放时附加 25Hz 单包 `A|1,b0..b15` / 静音 `A|0` 频谱短帧，驱动硬件端灰度方块频谱、丝滑让位与 Happy Mac 实时交互（未连接硬件时静默跳过）。

## 快速使用

1. 前往 [Releases](../../releases) 下载打包好的压缩包并解压，直接运行 `AgyQuotaTray.exe`（或按需将 `config.example.json` 复制为 `config.json`）。
2. 如需自行从源码编译（仅需 Windows 自带 `.NET Framework 4` `csc.exe`）：

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

编译后会自动生成 `app.ico`、`AgyQuotaTray.exe` 以及桌面/开机自启快捷方式。

## 关联知识库与硬件工程

- **统一导航（Truth Source）**：[SOURCE_OF_TRUTH.md](file:///C:/Users/28705/.gemini/antigravity/scratch/stm32h750-mac-screen/SOURCE_OF_TRUTH.md)
- **软硬件排错复盘**：[踩坑与串口排错复盘.md](file:///C:/Users/28705/.gemini/antigravity/scratch/stm32h750-mac-screen/docs/踩坑与串口排错复盘.md)
- **早期历史会话归档（只读参考，不作最新版本依据）**：[CONVERSATION_ARCHIVE.md](file:///C:/Users/28705/.gemini/antigravity/scratch/agy-quota-tray/CONVERSATION_ARCHIVE.md)
