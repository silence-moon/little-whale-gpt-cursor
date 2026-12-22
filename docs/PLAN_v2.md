# v2 规划 · 双角色双语言光标包

> 状态：方案待确认，确认后动工。配套仓库：coding/cursor-skins。

## 1. 目标

在 v1 小鲸鱼（中文 · 蓝色系）基础上，新增第二套 **GPT 角色光标包**，形成双包：

| 系统 / 界面语言 | 光标包 | 角色 | 指针主色 |
|---|---|---|---|
| 中文（zh-*） | whale（v1） | Coopanion 小鲸鱼（蓝发女仆鲸娘） | 蓝紫 #6E8CFF / #3E5BF0 |
| 英文（en-*） | gpt（v2） | Coopanion `chatgpt` scheme（银白发 · 黑白女仆装） | 暖色：橙 #F2702D（候选）或红 #E5484D |

切换语言时：中文状态显示鲸鱼光标，英文状态显示 GPT 光标。

## 2. 角色素材来源

- 复用 v1 离线渲染工坊（`render/server.cjs` + 无头 Chrome + `index.html`）。
- v1 渲染 `scheme: 'deepseek'`；v2 改为 `scheme: 'chatgpt'`，复用同一套 19 个表情 + 12 组动作序列与驱动词表。
- Coopanion 内置 scheme 对照（`model.json` → schemes）：
  - `deepseek`：蓝发，accent #4D6BFE
  - `chatgpt`：银白发，accent #303030
  - 其余 claude / gemini / qwen / kimi / minimax 留作后续扩展包
- GPT 角色本身偏银白，浅色背景上容易融进背景：合成时给角色加暖色贴纸描边 + 暖色投影，指针/配饰用暖色主体。

## 3. 目录结构改造

```
design/
  whale/<id>/frame_XX.png      # v1 现有，从 design/ 根目录迁入
  gpt/<id>/frame_XX.png        # v2 新增
out/
  pack/whale/*.cur|*.ani
  pack/gpt/*.cur|*.ani
  ui/whale/...  ui/gpt/...
app/
  LittleWhaleCursor.cs         # Slot 模型增加 SetId，内嵌两套资源
```

## 4. 15 槽位映射（两包一致）

Arrow / Help / AppStarting / Wait / Crosshair / IBeam / NWPen / No / SizeNS / SizeWE / SizeNWSE / SizeNESW / SizeAll / UpArrow / Hand；Help / AppStarting / Wait 为 12 帧 · 12fps ANI，其余静态 CUR（32/48/64/96 四尺寸）。

## 5. 语言检测与切换机制（双轨）

1. **自动检测**：`GetUserDefaultUILanguage()`（MAKELANGID 拆主语言）；zh → whale，en → gpt。
2. **手动覆盖**：应用内提供"中文包 / 英文包 / 跟随系统"三态选择，写入 HKCU 软件键；启动时按"跟随系统"或手动态判定当前包。
3. **切换交互**：主界面顶部加包标签页；点"一键应用"按当前包写入注册表并 `SetSystemCursor` 即时替换；"恢复系统光标"按 v1 备份还原。
4. **边界说明**：Windows 系统语言切换通常需注销后生效；光标包以"应用内手动切换 + 启动时自动跟随"为主，不监听系统语言事件。

## 6. 工程改造点

- `make_assets.py`：角色层与配色参数化（scheme、主色、辅色、描边色、裁切框、贴纸色），一次产出双包 design 帧。
- `encode_cursors.py`：输入/输出按包分组；CUR/ANI 编码与校验逻辑复用。
- 主程序：`Slot` 增加 `SetId`；资源流按 `cur.<set>.<id>` / `ui.<set>.<id>.<frame>` 组织；界面文案中英双语；卡片预览按包分组。
- 测试脚本：双包应用 → 桌面指针位图探测 → 还原 → 注册表值核对；语言探测用例。

## 7. 纳入 v2 的 v1 遗留优化

- **32/48px 简化帧**：小尺寸下角色去掉发丝/围裙/描边细节，只保留头部色块与眼睛，避免糊成一团（v1 评审 P1）。
- 跨注销/重启持久化实测（v1 遗留：会话内 `SetSystemCursor` 已验证，登录后注册表方案是否自动加载待验）。

## 8. 待确认决策（确认后动工）

1. **GPT 包指针主色**：橙 #F2702D（推荐，与蓝互补、深浅背景均可读）／红 #E5484D／其他。
2. **切换方式**：仅应用内手动切换，还是启动时自动跟随系统 UI 语言（双轨默认自动、可手动覆盖）。
3. **交付形态**：单 exe 内嵌两套（推荐，体积约 8–10 MB）／两个独立 exe。
4. **GPT 角色造型**：直接用 Coopanion 银白女仆原样，还是二次改配色（橙发/橙配饰）。
5. v1 的 32px 简化帧是否随 v2 一起补齐。
