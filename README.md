# Cursor Skins · Windows 个性化鼠标光标皮肤

基于自研流水线生成的 Windows 鼠标光标皮肤（CUR 静态 / ANI 动态），配套单文件 WinForms 应用：内嵌两套角色资源、启动自动跟随系统语言、一键应用、自动备份、可还原。

## 当前版本：v2 · 双角色双语言

| 系统 UI 语言 | 光标包 | 角色 | 指针主色 | 界面语言 |
|---|---|---|---|---|
| 中文（zh-*） | `whale` | Coopanion 小鲸鱼（蓝发女仆鲸娘） | 蓝紫 `#6E8CFF` / `#3E5BF0` | 中文 · 深蓝主题 |
| 其他（en 等） | `gpt` | Coopanion `chatgpt` scheme（银白女仆） | 橙 `#F2702D`（外圈/描边暖色） | English · 暖橙主题 |

- **自动跟随**：启动时调用 `GetUserDefaultUILanguage()` 判定主语言，zh → whale，其他 → gpt。
- **手动锁定**：顶部三态分段控件「自动 / 中文·小鲸鱼 / EN·GPT」，选择写入 `HKCU\Software\CursorSkins\Mode`（`auto` / `whale` / `gpt`），重启后保留。
- **已启用时切换**：点标签立即把系统光标换成对应包（备份只在首次写入，仍可一键还原到最初系统方案）。
- **单 exe 内嵌两套**：`out/LittleWhaleCursor.exe` 约 9.6 MB，内嵌 30 个光标文件（2×15）+ 96 张界面帧 + 2 张角色头像，不依赖外部文件。
- **小尺寸简化帧**：每个槽位 32/48px 用简化帧（去发丝/围裙细节、加粗描边、裁剪头部），64/96px 用完整帧；CUR 内嵌 32/48/64/96 四档。
- 15 个标准系统光标槽位：Arrow / Help / AppStarting / Wait / Crosshair / IBeam / NWPen / No / SizeNS / SizeWE / SizeNWSE / SizeNESW / SizeAll / UpArrow / Hand；其中 Help / AppStarting / Wait 为 12 帧 · 12fps ANI，其余 12 枚为静态 CUR。
- 应用机制：注册表 `HKCU\Control Panel\Cursors` 写 15 项 + `SetSystemCursor` 即时替换当前会话 + `SPI_SETCURSORS` 刷新；首次应用自动备份原方案到 `%LOCALAPPDATA%\CursorSkins\original.txt`，可一键还原；仅写 HKCU，免管理员权限。
- 角色素材来自 Coopanion 内置形象（WebGL 分层 rig），离线渲染 19 个表情 + 12 组动作序列（v1 用 `deepseek` scheme，v2 用 `chatgpt` scheme）后与矢量绘制的指针合成。

### v1 · 小鲸鱼（中文 · 蓝色系）

v1 为单包版本（仅小鲸鱼），已随 v2 合并升级：布局、配色、交互完全兼容，额外获得 32/48 简化帧与包切换能力。

## 目录结构

```
app/
  LittleWhaleCursor.cs        # WinForms 主程序（C# 5 / .NET Framework 4.x，双包双语言）
build/
  make_assets.py              # 渲染帧 → 384×384 光标图稿（PIL，2x 超采样 + 矢量蒙版 + 贴纸描边），双包 + 小尺寸简化帧
  encode_cursors.py           # 双包图稿 → CUR/ANI 编码 + 校验，产出 out/pack/<pack>、out/ui/<pack>、icon_<pack>.ico、manifest_<pack>.json
  sheet_v2.py                 # 验收一览图（深浅底、32/48 小尺寸对照）
  build.rsp                   # csc 编译响应文件（相对路径，cwd=build；资源名 cur.<pack>.<id> / ui.<pack>.<id>.<ii> / hero.<pack>）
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
  server.cjs                  # 本地渲染工坊 HTTP 服务（127.0.0.1:17890）
  index.html                  # 无头 Chrome 渲染页（支持 ?scheme=chatgpt&prefix=gpt/）
docs/                         # 预览图与文档（PLAN_v2.md、光标一览、界面预览）
```

## 构建步骤

1. **（可选）重跑角色渲染**：`node render/server.cjs`，用无头 Chrome 打开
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

## 技术备忘

- CUR 目录项第 5–6 字节为热点坐标（不是 planes/bitcount）；ANI `anih` 需 `cBitCount=32`、`cPlanes=1`、`JifRate=5`（≈12fps），否则 `LoadImage` 失败。
- `SPI_SETCURSORS` 的 `fWinIni` 必须为 0；单独 reload 在部分系统上不生效，需配合 `SetSystemCursor` 做会话内即时替换。
- 小尺寸（32/48）热点由 384 设计坐标线性换算，`encode_cursors.py` 编码后逐尺寸校验热点落在不透明像素上；C# 端热点标注用同一比例。
- 编译源码含中文，响应文件需 `/codepage:65001`。
- 资源名：`cur.<pack>.<id>`、`ui.<pack>.<id>.<ii>`、`hero.<pack>`；改 `build.rsp` 时与 C# 内 `Res(...)` 保持一致。

## 已知限制

- 跨注销/重启后系统是否自动按注册表方案加载光标未实测（应用重启后的包记忆已验证）。
- 应用图标固定为鲸鱼 ico（`/win32icon` 不支持按包切换）。
- 角色素材源自 Coopanion 内置资源二次合成，仅限自用/内部分享；对外发布需先确认素材授权。