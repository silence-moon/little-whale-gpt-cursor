# Cursor Skins · Windows 个性化鼠标光标皮肤

基于自研流水线生成的 Windows 鼠标光标皮肤（CUR 静态 / ANI 动态），配套单文件 WinForms 应用：内嵌两套角色资源、运行期实时跟随中英文输入态、系统托盘常驻、开机自启（默认开启，托盘可关闭）、单实例运行、一键应用、自动备份、可还原；托盘内可勾选开启截图能力并自定义全局快捷键，支持框选截图 + 轻量标注（箭头/矩形/椭圆/直线/画笔/无框文字/QQ 式序号+文字/马赛克/橡皮），可复制、保存 PNG 或钉在桌面（贴图）。

## 当前版本：v2 · 双角色双语言（实时跟随 + 系统托盘）

| 系统 UI 语言 | 光标包 | 角色 | 指针主色 | 界面语言 |
|---|---|---|---|---|
| 中文（zh-*） | `whale` | Coopanion 小鲸鱼（蓝发女仆鲸娘） | 蓝紫 `#6E8CFF` / `#3E5BF0` | 中文 · 深蓝主题 |
| 其他（en 等） | `gpt` | Coopanion `chatgpt` scheme（银白女仆） | 橙 `#F2702D`（外圈/描边暖色） | English · 暖橙主题 |

- **实时自动跟随（默认 `auto`）**：程序运行期间约每 120ms 侦测一次前台窗口的输入态——`GetKeyboardLayout` 非中文键盘布局 → `gpt`；中文布局（如 0x0804）则用 `ImmGetDefaultIMEWnd` + `WM_IME_CONTROL / IMC_GETCONVERSIONMODE` 读转换模式，`IME_CMODE_NATIVE (0x0001)` 置位 → 中文 `whale`，否则英文 `gpt`。已点过「应用」的情况下，输入态变化后会自动 `SwitchPack` + `ApplyCursors`（写注册表 15 项 + `SetSystemCursor`），约 0.1–0.25s 内把系统光标实时换成对应角色，无需重新点应用。读不到状态（超时/异常）保持上次角色；本程序自身窗口无文本焦点时 IME 常为默认 0，仅在明确为中文态时才采信，避免点一下本窗口就误切英文。
- **手动锁定**：顶部三态分段控件「自动 / 中文·小鲸鱼 / EN·GPT」，选择写入 `HKCU\Software\CursorSkins\Mode`（`auto` / `whale` / `gpt`），重启后保留。选择 `whale` / `gpt` 即固定该角色、不再自动跟随；重新点「自动」立即恢复跟随当前输入态。
- **已启用时切换**：点标签立即把系统光标换成对应包（备份只在首次写入，仍可一键还原到最初系统方案）。
- **系统托盘常驻**：启动即在托盘显示图标（随当前角色切换鲸鱼/ GPT 图标），悬停提示当前角色、模式与启用状态。点最小化或关闭按钮（×）只隐藏到托盘、不退出，后台继续实时跟随并切换系统光标；单击托盘图标恢复主窗口。右键菜单：显示主窗口 / 自动跟随 / 锁定·中文小鲸鱼 / 锁定·EN·GPT（带复选标记）/ 一键应用当前光标 / 恢复系统光标 / 打开光标文件夹 / 开机自启（后台常驻）/ 启用截图快捷键 / 截图快捷键设置 / 立即截图（选区 + 标注）/ 全屏截图（直接保存）/ 打开截图文件夹 / 退出。退出后不再自动跟随，已应用的系统光标保持现状。
- **开机自启与后台常驻（默认开启）**：首次启动即在 `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` 写入当前 exe 启动命令（带 `--minimized`，登录后直接驻留托盘）；偏好存于 `HKCU\Software\CursorSkins\AutoStart`（DWord `1`/`0`）。右键托盘「开机自启（后台常驻）」可显式关闭；关闭后下次登录不启动，手动双击仍可运行。程序为单实例，重复启动不会开第二个进程；关闭窗口只隐藏到托盘，只有托盘「退出」结束进程。
- **可选截图快捷键（默认关闭）**：托盘勾选「启用截图快捷键」后注册全局热键，默认 `Ctrl+Alt+S`；点「截图快捷键：…」可在弹出窗口中按下新的组合键完成自定义。触发后进入冻结全屏的选区覆盖层：拖拽框选（或双击 / Enter 全屏）→ 底部工具栏标注 → 复制剪贴板（Ctrl+C / Enter）、保存 PNG（Ctrl+S）到 `%LOCALAPPDATA%\CursorSkins\screenshots\`，或「贴图 / 钉在桌面」（P）把截图变成置顶浮窗留在屏幕上；`Esc` 或右键取消。托盘菜单另有「立即截图（选区 + 标注）」「全屏截图（直接保存）」「打开截图文件夹」。偏好存于 `HKCU\Software\CursorSkins\ScreenshotEnabled`（DWord `1`/`0`）与 `ScreenshotHotkey`（字符串）。
- **单 exe 内嵌两套**：`out/LittleWhaleCursor.exe` 约 10.3 MB，内嵌 30 个光标文件（2×15）+ 96 张界面帧 + 2 张角色头像 + 2 个多尺寸应用图标，不依赖外部文件。
- **小尺寸简化帧**：每个槽位 32/48px 用简化帧（去发丝/围裙细节、加粗描边、裁剪头部），64/96px 用完整帧；CUR 内嵌 32/48/64/96 四档。
- 15 个标准系统光标槽位：Arrow / Help / AppStarting / Wait / Crosshair / IBeam / NWPen / No / SizeNS / SizeWE / SizeNWSE / SizeNESW / SizeAll / UpArrow / Hand；其中 Help / AppStarting / Wait 为 12 帧 · 12fps ANI，其余 12 枚为静态 CUR。
- 应用机制：注册表 `HKCU\Control Panel\Cursors` 写 15 项 + `SetSystemCursor` 即时替换当前会话 + `SPI_SETCURSORS` 刷新；首次应用自动备份原方案到 `%LOCALAPPDATA%\CursorSkins\original.txt`，可一键还原；仅写 HKCU，免管理员权限。
- 角色素材来自 Coopanion 内置形象（WebGL 分层 rig），离线渲染 19 个表情 + 12 组动作序列（v1 用 `deepseek` scheme，v2 用 `chatgpt` scheme）后与矢量绘制的指针合成。

### v1 · 小鲸鱼（中文 · 蓝色系）

v1 为单包版本（仅小鲸鱼），已随 v2 合并升级：布局、配色、交互完全兼容，额外获得 32/48 简化帧与包切换能力。

### v3 · 轻量截图选区 + 标注（2026-12-23）

保持单 exe、轻量、不引入任何外部依赖（无 OCR / 长截图 / 录屏 / 云上传）：

- **选区覆盖层**：触发后隐藏自身窗口（主窗口可见时 120ms）→ `CopyFromScreen(SourceCopy)` 冻结全屏并集 → 无边框置顶 `ScreenshotOverlayForm`。拖拽框选，双击或 `Enter` 全屏，`Esc` / 右键取消；选区带暗化蒙版、蓝色选区框与四角把手、十字辅助线、顶部提示胶囊。
- **底部紧凑工具栏**（选区下方 12px，不够则上方 / 选区内；快捷键 `1`–`9` 切工具，悬停显示中文气泡）：
  - 工具：箭头 / 矩形 / 椭圆 / 直线 / 画笔 / 文字 / 序号 / 马赛克 / 橡皮。
  - 样式：6 色（红黄蓝绿白黑，默认红）、3 档线宽 / 字号（2/4/7px 或 16/22/30px，默认中）。
  - 操作：撤销（Ctrl+Z，快照栈上限 80 步）/ 重做（Ctrl+Y / Ctrl+Shift+Z）/ 复制（Ctrl+C / Enter）/ 保存（Ctrl+S）/ 取消（Esc）。
- **文字工具（无边框原位输入）**：点击后直接在画面处输入，输入框无边框、底色取自冻结截图对应区域的主色（分桶取众数），输入时就像直接在画面上打字，不带黑色背景框；宽度随输入自动伸缩。`Enter` 或点击别处提交，`Esc` 取消；提交后按所选颜色/字号绘制并带细描边阴影。
- **序号工具（QQ 风格）**：点击放置自动递增的实心圆编号（颜色随所选色），并**立即在编号右侧打开原位输入框**继续输入说明文字（可留空直接 `Enter`/点别处，只保留编号徽章）；`Esc` 会连同刚放置的编号一起撤回，不跳号。多位数（10、100…）自动加宽徽章并居中显示（紧排测量 + 不折行），编号+说明文字作为一个整体移动/擦除/撤销。
- **马赛克**：12px 块，按矩形区域对冻结截图采样取均值后最近邻放大，只作用于矩形内像素。
- **橡皮**：点击或划过删除最上层命中的标注（曲线按线段距离、文字/序号按外接框、几何形状按外接框，带容差）；一次拖拽记为一步撤销。
- **导出**：`RenderOutput()` 按选区裁剪冻结截图并带变换叠加所有标注；复制 `Clipboard.SetImage`（4×40ms 重试），保存 PNG 到 `%LOCALAPPDATA%\CursorSkins\screenshots\截图_yyyyMMdd_HHmmss_fff.png` 并尽量同时复制到剪贴板；结果回传主窗体弹托盘气泡。
- **钉在桌面（贴图）**：工具栏「贴图」按钮（或按 P）把选区 + 标注渲染为独立的无边框置顶浮窗 PinForm，放在原选区位置（超出工作区自动等比缩小适配）；左键拖动移动，滚轮以鼠标为锚点缩放（20%–600%），右键菜单：复制图像（Ctrl+C）/ 保存为 PNG（%LOCALAPPDATA%\CursorSkins\screenshots\贴图_yyyyMMdd_HHmmss_fff.png）/ 放大 / 缩小 / 实际大小（100%）/ 关闭；双击或 Esc 关闭。可同时钉多张，悬停显示蓝紫描边，操作结果在浮窗底部显示小提示；ShowInTaskbar=false、TopMost=true，不占用任务栏，随主程序退出而关闭。
- **实测**（2026-12-23，实机）：`Ctrl+Alt+S` 打开覆盖层、拖拽选区、工具栏绘制正常；文字工具输入态与提交态位置偏差 ≤1px；序号 1–12 连续编号（两位数 10/11/12 完整居中）与「编号 1 + 说明文字」「编号 2 + 说明文字」、空标签编号、`Esc` 撤回未完成的编号均验证通过；`Ctrl+S` 输出 PNG 481 KB；贴图：点击工具栏「贴图」生成含标注的置顶浮窗，拖动平移、滚轮以光标为锚点放大 1.1×（760×440 → 836×484，锚点内容不动）、双击关闭均通过（2026-12-24）。

## 目录结构

```
app/
  LittleWhaleCursor.cs        # WinForms 主程序（C# 5 / .NET Framework 4.x，双包双语言）
build/
  make_assets.py              # 渲染帧 → 384×384 光标图稿（PIL，2x 超采样 + 矢量蒙版 + 贴纸描边），双包 + 小尺寸简化帧
  encode_cursors.py           # 双包图稿 → CUR/ANI 编码 + 校验，产出 out/pack/<pack>、out/ui/<pack>、icon_<pack>.ico、manifest_<pack>.json
  sheet_v2.py                 # 验收一览图（深浅底、32/48 小尺寸对照）
  build.rsp                   # csc 编译响应文件（相对路径，cwd=build；资源名 cur.<pack>.<id> / ui.<pack>.<id>.<ii> / hero.<pack> / icon.<pack>）
  test_v2.ps1                 # v2 回归：初始→切 GPT→应用→探测真实系统光标→切鲸鱼→自动→还原→注册表核对
  test_apply.ps1              # v1 应用/还原测试脚本（历史）
  design/<pack>/<id>/frame_XX.png         # 384px 完整设计帧
  design/<pack>/<id>/frame_small_XX.png   # 96px 小尺寸简化帧（32/48 来源）
  design/<pack>/manifest.json
  out/pack/<pack>/*.cur|*.ani             # 编码后的光标文件（每包 12 CUR + 3 ANI）
  out/ui/<pack>/u_<id>_<ii>.png           # 内嵌界面帧（192px）+ hero.png + cover.png
  out/icon_whale.ico / icon_gpt.ico       # 应用图标（exe 当前用 icon_whale.ico）
  out/manifest_<pack>.json
render/
  server.cjs                  # 本地渲染工坊 HTTP 服务（127.0.0.1:17890；通过环境变量 COOPANION_PET_ROOT 指定角色资源目录）
  index.html                  # 无头 Chrome 渲染页（支持 ?scheme=chatgpt&prefix=gpt/）
docs/                         # 预览图与文档（PLAN_v2.md、光标一览、界面预览）
```

## 构建步骤

1. **（可选）重跑角色渲染**：设置环境变量 `COOPANION_PET_ROOT` 指向本机 Coopanion 的角色 Web 资源目录（安装路径因机器而异，不写入仓库），运行 `node render/server.cjs`，用无头 Chrome 打开
   `http://127.0.0.1:17890/index.html?scheme=deepseek&prefix=`（鲸鱼）或 `?scheme=chatgpt&prefix=gpt/`（GPT），
   等待自动落盘到 `render/out/`、`render/out/gpt/`；若已有 `render/out` 可跳过。
2. **合成图稿**：`python build/make_assets.py`（或 `python build/make_assets.py whale` / `gpt`），产出 `build/design/<pack>/`。
3. **编码光标**：`python build/encode_cursors.py`，产出 `build/out/pack|ui/<pack>`、`icon_<pack>.ico`、`manifest_<pack>.json`，内置 CUR/ANI 校验。
4. **编译应用**：在 `build/` 目录下 `csc @build.rsp`（编译器 `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe`），产出 `build/out/LittleWhaleCursor.exe`。

## 运行与验收

- 双击 `LittleWhaleCursor.exe`：顶部三段控件切换包；左侧 15 张卡片（动态卡片 12fps 循环）；右侧实时预览 + 描述 + 热点；底部「试一试」区域悬停即显示当前包的真实指针（窗口内非试笔区也显示当前包箭头作为预览）。
- 「一键应用…」写入注册表并即时替换系统光标；「恢复系统光标」按备份写回；「打开光标文件夹」打开 `%LOCALAPPDATA%\CursorSkins\pack\<pack>`。
- 已实测（`build/test_v2.ps1`，2026-12-22）：
  - 初始（无偏好、系统中文）→ 自动落在 whale，状态「未启用 · 系统默认光标」；
  - 切 EN·GPT → Mode=gpt，仅预览；点应用 → 注册表 15 项指向 `CursorSkins\pack\gpt\*`，任务栏/网页真实光标为橙色 GPT 箭头、文本区为橙色 GPT I-beam，试笔区手型为橙手套；
  - 已启用状态点「中文·小鲸鱼」→ 注册表即时切到 `pack\whale\*`，真实光标变为蓝色小鲸鱼箭头 / I-beam；
  - 点「自动」→ Mode=auto，仍跟随系统（中文 → whale）；
  - 点「恢复系统光标」→ 15 项注册表值全部回到 `C:\Windows\cursors\aero_*` 默认，备份文件删除，真实光标恢复白色系统箭头；
  - 锁定 GPT 后重启应用 → 仍以 GPT 包启动（标题 `GPT Cursor · Cursor Skins`）。
- 实时中英文跟随实测（2026-12-22，自建 IME 切换测试器在聚焦文本框内交替 `ImmSetConversionStatus(0x401 / 0x0)`，1200ms 一轮）：
  - 自动模式下测试器由中文 0x401 → 英文 0x0：标题 `小鲸鱼光标 · Cursor Skins` → `GPT Cursor · Cursor Skins`、注册表 Arrow 由 `pack\whale\01_arrow.cur` → `pack\gpt\01_arrow.cur`，约 20–130ms 内完成；反向 0x0 → 0x401 同理切回鲸鱼，连续 9+ 轮全部对齐，`Mode` 保持 `auto`。
  - 用 `GetCursorInfo` 抓真实系统 I-beam 位图：英文态为橙色 GPT（橙色像素 78、蓝色 0），中文态为蓝色小鲸鱼（蓝色像素 204、橙色 0），证明实际系统光标（不只是界面预览）随输入态改变。
  - 手动锁定「EN·GPT」后测试器持续切 0x401/0x0，标题与 Arrow 始终保持 gpt；锁定「中文·小鲸鱼」同理保持 whale；点回「自动」后立即恢复随输入态翻转。
  - 说明：本机唯一键盘布局为 `00000804`（微软拼音），切「中/英」不改变 HKL，只能靠 IME conversion mode 判定；若系统安装并切到英文键盘布局（HKL 主语言非 0x04）则直接判为英文 `gpt`。
- 系统托盘实测（2026-12-22，实机鼠标点击通知区溢出面板 + 窗口消息）：
  - 托盘图标出现在通知区域溢出面板首位，图标随角色变色（鲸鱼态为蓝紫角色图标、GPT 态为橙色角色图标）；悬停工具提示随状态更新。
  - 右键菜单完整显示且复选标记与当前模式一致；点击「自动跟随」写回 `Mode=auto`；点击「恢复系统光标」→ 15 项恢复 `C:\Windows\cursors\aero_*` / 默认值、`original.txt` 删除；点击「一键应用当前光标」→ 重新写入 `pack\whale\*` 并重建 `original.txt`（内容为 Aero 基线）。
  - 点击窗口最小化按钮或关闭按钮（×）→ 窗口隐藏、进程存活；隐藏期间自动跟随仍在工作：前台切到中文窗口（Clash Verge，conv 0x401）→ Arrow=whale，切到英文窗口（腾讯会议，conv 0x0）→ Arrow=gpt。
  - 单击托盘图标 → 主窗口重新显示并激活；右键菜单「退出」→ 进程结束、托盘图标移除，已应用的 `pack\whale\*` 保留。

## 技术备忘

- CUR 目录项第 5–6 字节为热点坐标（不是 planes/bitcount）；ANI `anih` 需 `cBitCount=32`、`cPlanes=1`、`JifRate=5`（≈12fps），否则 `LoadImage` 失败。
- `SPI_SETCURSORS` 的 `fWinIni` 必须为 0；单独 reload 在部分系统上不生效，需配合 `SetSystemCursor` 做会话内即时替换。
- 小尺寸（32/48）热点由 384 设计坐标线性换算，`encode_cursors.py` 编码后逐尺寸校验热点落在不透明像素上；C# 端热点标注用同一比例。
- 编译源码含中文，响应文件需 `/codepage:65001`。
- 资源名：`cur.<pack>.<id>`、`ui.<pack>.<id>.<ii>`、`hero.<pack>`、`icon.<pack>`；改 `build.rsp` 时与 C# 内 `Res(...)` 保持一致。
- 系统托盘：`NotifyIcon` + `ContextMenuStrip`，窗口与托盘共用 `SetMode / ApplyCurrentPack / RestoreSystemCursors / OpenPackFolder`；`OnFormClosing` 对 `CloseReason.UserClosing` 取消关闭并 `Hide()`，托盘「退出」置 `_reallyExit=true` 后 `_tray.Visible=false` 再 `Close()`；托盘图标与窗口图标由 `icon.whale` / `icon.gpt` 两枚内嵌多尺寸 ico 随 `_pack` 切换，`UpdateTrayVisuals()` 同步图标与工具提示（≤60 字符）。
- 自启与单实例：`Main` 用 `Local\LittleWhaleCursorSingleInstance` 互斥量保证只运行一个实例；`AutoStart` 偏好缺省视为开启，启动时同步 `HKCU\...\Run` 的 `LittleWhaleCursor` 项（命令为当前 exe 加 `--minimized`）；`--minimized` 经 `SetVisibleCore` 拦截首次显示，托盘单击恢复时再放开窗口。
- 截图热键：`RegisterHotKey` / `UnregisterHotKey` 绑定唯一热键 ID，`WndProc` 接收 `WM_HOTKEY`；修饰键按 `MOD_CONTROL / MOD_ALT / MOD_SHIFT / MOD_WIN` 组合，热键字符串与 `Keys` 枚举双向转换。截图前若主窗口可见会先隐藏 120ms，避免把应用自身界面拍进 PNG；捕获范围为 `Screen.AllScreens` 的并集。
- 输入态侦测：`GetWindowThreadProcessId(fg)` 取前台线程 → `GetKeyboardLayout(tid)`（低 16 位为主语言 ID，`& 0x3FF == 0x04` 即中文）→ `ImmGetDefaultIMEWnd(fg)` 取 IME 默认窗口 → `SendMessageTimeout(..., WM_IME_CONTROL=0x0283, IMC_GETCONVERSIONMODE=0x0001, ..., SMTO_ABORTIFHUNG, 80ms, out mode)`，`mode & IME_CMODE_NATIVE (0x0001)` 判断中/英。跨进程读取可用；`SendMessageTimeout` 避免输入法卡死时阻塞 UI 线程；当 `_mode != "auto"` 时仍更新 `_inputPack` 但不应用，切回自动立即取用最新值。

## 已知限制

- 跨注销/重启后，光标注册表方案由系统加载；本应用默认随登录自启并在托盘后台驻留。关闭自启后，已写入的光标方案仍保留，但不会自动启动本应用跟随输入态切换。
- exe 文件本身的图标固定为鲸鱼 ico（`/win32icon` 不支持按包切换）；运行期窗口图标与托盘图标按当前角色动态切换（`icon.whale` / `icon.gpt` 内嵌资源）。
- 实时跟随依据「当前前台窗口」的输入法状态：切到不同程序时才更新；若目标程序为标准 IMM32 输入法（微软拼音等）可正常读到；个别自绘/TSF 专用输入法、以管理员身份运行而本程序非管理员的窗口可能读不到状态，此时保持上一次角色。需要固定某一角色时点顶部手动标签即可。
- 截图功能为轻量版：支持框选选区 + 基础标注（箭头 / 矩形 / 椭圆 / 直线 / 画笔 / 文字 / 序号+文字 / 马赛克 / 橡皮）与复制 / 保存 PNG / 钉在桌面贴图；不提供 OCR、长截图、录屏、云上传、窗口自动识别、延迟截图等重型功能；贴图为只读浮窗（拖动 / 缩放 / 复制 / 保存 / 关闭），不支持在贴图上继续二次标注。文字输入为单行、不支持富文本；输入时底色取自冻结截图的主色，若所在区域背景复杂，输入框底色可能与背景略有差异（提交后即按原地文字渲染）。截图保存到 `%LOCALAPPDATA%\CursorSkins\screenshots\`，复制时写入系统剪贴板。
- 角色素材源自 Coopanion 内置资源二次合成，版权归原权利人所有，不在 Apache-2.0 授权范围内，仅限自用/内部分享；对外发布或商用前请先确认素材授权。

## 开源协议

- 项目**代码与构建脚本**采用 [Apache License 2.0](LICENSE) 授权（详见 `LICENSE`）。
- `build/design/`、`build/out/pack/`、`build/out/ui/`、`docs/` 预览图及 `icon_*.ico` 等**角色素材与衍生图稿**来源于 Coopanion 内置形象二次合成，仅限个人/内部使用，不在 Apache-2.0 授权范围内；对外发布或商用前请获得原权利人授权或替换为自有素材（详见 [NOTICE](NOTICE)）。
- 本项目与 OpenAI、Coopanion 无关联；相关商标与角色权利归其各自权利人所有。