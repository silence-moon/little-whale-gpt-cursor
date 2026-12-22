# Cursor Skins · Windows 个性化鼠标光标皮肤

基于自研流水线生成的 Windows 鼠标光标皮肤（CUR 静态 / ANI 动态），配套单文件 WinForms 应用：内嵌全部资源、一键应用、自动备份、可还原。

## 当前版本

### v1 · 小鲸鱼（中文 · 蓝色系）

- 15 个标准系统光标槽位：Arrow / Help / AppStarting / Wait / Crosshair / IBeam / NWPen / No / SizeNS / SizeWE / SizeNWSE / SizeNESW / SizeAll / UpArrow / Hand。
- 12 枚静态 CUR（32/48/64/96 四尺寸内嵌，BGRA DIB + AND 掩码），3 枚动态 ANI（12 帧 · 12fps，RIFF/ACON）。
- 角色素材来自 Coopanion 内置小鲸鱼形象（WebGL 分层 rig），离线渲染 19 个表情 + 12 组动作序列后合成；构图为角色从指针后方探头。
- 应用机制：注册表 `HKCU\Control Panel\Cursors` 写入 15 项 + `SetSystemCursor` 即时替换当前会话 + `SPI_SETCURSORS` 刷新；首次应用自动备份原方案到 `original.txt`，可一键还原。
- 仅写当前用户（HKCU），免管理员权限，不写系统目录。

### v2 · 双角色双语言（规划中）

中文界面 → 小鲸鱼（蓝）；英文界面 → GPT 角色（橙/红区分色）。详见仓库内规划文档（待补）。

## 目录结构

```
app/
  LittleWhaleCursor.cs        # WinForms 主程序（C# 5 / .NET Framework 4.x）
build/
  make_assets.py              # 渲染帧 → 384×384 光标图稿（PIL，2x 超采样 + 矢量蒙版 + 贴纸描边）
  encode_cursors.py           # 图稿 → CUR/ANI 编码 + 校验，产出 out/pack、out/ui、icon.ico、manifest
  sheet.py / sheet_fix.py     # 一览图生成（中文字体）
  build.rsp                   # csc 编译响应文件（相对路径，cwd=build）
  test_apply.ps1              # 应用/还原/桌面光标探测测试脚本
  design/<id>/frame_XX.png    # 384px 设计帧 + manifest.json
  out/pack/*.cur|*.ani        # 编码后的光标文件
  out/ui/*.png                # 内嵌界面帧（192px）
render/
  server.cjs                  # 本地渲染工坊 HTTP 服务（127.0.0.1:17890）
  index.html                  # 无头 Chrome 打开的渲染页面
  contact.py / contact_seq.py # 表情/动作序列联系表生成
docs/                         # 预览图与文档
```

## 构建步骤

1. **（可选）重跑角色渲染**：启动 `render/server.cjs`，用无头 Chrome 打开 `index.html`，把 `render/out/expr_*.png`、动作序列帧落盘；若已有 `render/out` 可跳过。
2. **合成图稿**：`python build/make_assets.py`，产出 `build/design/` 各槽位帧与 `manifest.json`。
3. **编码光标**：`python build/encode_cursors.py`，产出 `build/out/pack/`、`build/out/ui/`、`out/icon.ico`、`out/manifest_full.json`，内置 CUR/ANI 校验（热点范围、帧数、帧率、位深）。
4. **编译应用**：在 `build/` 目录下
   ```
   csc @build.rsp
   ```
   产出 `build/out/LittleWhaleCursor.exe`（约 5.0 MB，资源全部内嵌）。

## 运行与验收

- 双击 `LittleWhaleCursor.exe`：左侧 15 张卡片预览（动态卡片 12fps 循环），右侧实时预览，底部「试一试」区域悬停即显示真实小鲸鱼指针。
- 「一键应用小鲸鱼光标」写入注册表并即时替换；「恢复系统光标」按备份写回并刷新；「打开光标文件夹」查看解包到 `%LOCALAPPDATA%\LittleWhaleCursor\pack` 的文件。
- 测试脚本 `build/test_apply.ps1`：点击应用 → 探测桌面/试笔区光标句柄与位图 → 校验注册表值。

## 技术备忘

- CUR 目录项第 5–6 字节为热点坐标（不是 planes/bitcount）；ANI `anih` 需 `cBitCount=32`、`cPlanes=1`、`JifRate=5`（≈12fps），否则 `LoadImage` 失败。
- `SPI_SETCURSORS` 的 `fWinIni` 必须为 0；部分系统上单独 reload 不生效，需配合 `SetSystemCursor` 做会话内即时替换。
- 编译源码含中文，响应文件需 `/codepage:65001`。

## 已知限制

- 32px 实机下角色细节会糊成色块，小尺寸可读性待优化（v2 前优先做简化帧）。
- 跨注销/重启后注册表方案是否自动加载尚未实测；当前会话内替换已验证。
- 角色素材源自 Coopanion 内置资源二次合成，仅限自用/内部分享；对外发布需先确认素材授权。
