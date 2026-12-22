param([string]$Step = 'all')
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing
Add-Type @'
using System; using System.Runtime.InteropServices;
public class TestWin {
  [StructLayout(LayoutKind.Sequential)] public struct RECT { public int L, T, R, B; }
  [StructLayout(LayoutKind.Sequential)] public struct POINT { public int X, Y; }
  [StructLayout(LayoutKind.Sequential)] public struct CURSORINFO { public int cbSize; public int flags; public IntPtr hCursor; public POINT pt; }
  public const int IDC_ARROW = 32512;
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
  [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
  [DllImport("user32.dll")] public static extern void mouse_event(uint f, int dx, int dy, uint d, IntPtr e);
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern bool GetCursorInfo(ref CURSORINFO ci);
  [DllImport("user32.dll")] public static extern bool GetCursorPos(out POINT p);
}
'@
$b = Split-Path -Parent $MyInvocation.MyCommand.Path
$proc = Get-Process -Id ([int](Get-Content "$b\app.pid"))
$h = $proc.MainWindowHandle
$r = New-Object TestWin+RECT
[TestWin]::GetWindowRect($h, [ref]$r) | Out-Null
$w = $r.R - $r.L; $hgt = $r.B - $r.T
Write-Output "window: $($r.L),$($r.T) ${w}x${hgt}  title=$($proc.MainWindowTitle)"

function Shot($name) {
  Start-Sleep -Milliseconds 200
  $bmp = New-Object System.Drawing.Bitmap $w, $hgt
  $g = [System.Drawing.Graphics]::FromImage($bmp)
  $g.CopyFromScreen($r.L, $r.T, 0, 0, (New-Object System.Drawing.Size $w, $hgt))
  $bmp.Save("$b\$name", [System.Drawing.Imaging.ImageFormat]::Png)
  $g.Dispose(); $bmp.Dispose()
}
function MoveTo($x, $y) {
  [TestWin]::SetCursorPos($x, $y) | Out-Null
  Start-Sleep -Milliseconds 120
  [TestWin]::mouse_event(1, 3, 0, 0, [IntPtr]::Zero)
  Start-Sleep -Milliseconds 120
  [TestWin]::SetCursorPos($x, $y) | Out-Null
  Start-Sleep -Milliseconds 120
}
function ClickAt($x, $y) {
  MoveTo ($r.L + $x) ($r.T + $y)
  Start-Sleep -Milliseconds 180
  [TestWin]::mouse_event(2, 0, 0, 0, [IntPtr]::Zero)
  Start-Sleep -Milliseconds 70
  [TestWin]::mouse_event(4, 0, 0, 0, [IntPtr]::Zero)
}
function HoverAt($x, $y) { MoveTo ($r.L + $x) ($r.T + $y); Start-Sleep -Milliseconds 420 }
function SaveCursorHandle($name) {
  $ci = New-Object TestWin+CURSORINFO
  $ci.cbSize = [Runtime.InteropServices.Marshal]::SizeOf($ci)
  [TestWin]::GetCursorInfo([ref]$ci) | Out-Null
  try {
    $icon = [System.Drawing.Icon]::FromHandle($ci.hCursor)
    $bm = $icon.ToBitmap()
    $ww = $bm.Width; $hh = $bm.Height
    $big = New-Object System.Drawing.Bitmap 96, 96
    $g = [System.Drawing.Graphics]::FromImage($big)
    $g.Clear([System.Drawing.Color]::FromArgb(40, 44, 62))
    $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor
    $g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::Half
    $g.DrawImage($bm, 0, 0, 96, 96)
    $big.Save("$b\$name", [System.Drawing.Imaging.ImageFormat]::Png)
    $g.Dispose(); $big.Dispose(); $bm.Dispose()
    return "${ww}x${hh}@($($ci.pt.X),$($ci.pt.Y))"
  } catch { return "ERR:$($_.Exception.Message)" }
}
# 把指针移到窗口外的真实界面区域（任务栏空白 / 文本区），读取系统当前真实光标位图
function ProbeTaskbar($name) { MoveTo 1700 1418; Start-Sleep -Milliseconds 450; return (SaveCursorHandle $name) }
function ProbeText($name)    { MoveTo 500 700;  Start-Sleep -Milliseconds 450; return (SaveCursorHandle $name) }
function RegArrow() { (Get-Item 'HKCU:\Control Panel\Cursors').GetValue('Arrow') }
function RegMode() { try { (Get-Item 'HKCU:\Software\CursorSkins' -ErrorAction Stop).GetValue('Mode') } catch { '<none>' } }
function State($tag) { Write-Output ("{0}: mode={1} arrow={2} backup={3}" -f $tag, (RegMode), (RegArrow), (Test-Path "$env:LOCALAPPDATA\CursorSkins\original.txt")) }

# ============ A. 初始（自动跟随系统中文 → whale）
ClickAt 400 562          # 中性空白区：把窗口带到前台
Start-Sleep -Milliseconds 300
Shot 'win_v2_init.png'
State 'A init'

# ============ B. 切到 EN · GPT（未应用 → 仅预览）
ClickAt 732 29
Start-Sleep -Milliseconds 400
ClickAt 400 562
Shot 'win_v2_gpt_off.png'
State 'B tab gpt'

# ============ C. 在 GPT 包下点应用
ClickAt 972 566
Start-Sleep -Milliseconds 1200
Shot 'win_v2_gpt_on.png'
State 'C apply gpt'
Write-Output ("  taskbar real cursor : {0}" -f (ProbeTaskbar 'cur_v2_gpt_arrow.png'))
Write-Output ("  text    real cursor : {0}" -f (ProbeText 'cur_v2_gpt_ibeam.png'))
# 悬停试笔区抓窗口内手型光标 + 截图
HoverAt 448 629
Write-Output ("  trial hand cursor   : {0}" -f (SaveCursorHandle 'cur_v2_gpt_hand.png'))
Shot 'win_v2_gpt_hover.png'
HoverAt 200 628
Write-Output ("  trial ibeam cursor  : {0}" -f (SaveCursorHandle 'cur_v2_gpt_ibeam_trial.png'))

# ============ D. 已启用状态下切回 中文 · 小鲸鱼 → 光标应立即换回鲸鱼
ClickAt 621 29
Start-Sleep -Milliseconds 1200
ClickAt 400 562
Shot 'win_v2_whale_on.png'
State 'D switch whale'
Write-Output ("  taskbar real cursor : {0}" -f (ProbeTaskbar 'cur_v2_whale_arrow.png'))
Write-Output ("  text    real cursor : {0}" -f (ProbeText 'cur_v2_whale_ibeam.png'))
HoverAt 448 629
Write-Output ("  trial hand cursor   : {0}" -f (SaveCursorHandle 'cur_v2_whale_hand.png'))

# ============ E. 已启用状态下点「自动」→ 跟随系统（中文）→ 保持鲸鱼
ClickAt 527 29
Start-Sleep -Milliseconds 800
ClickAt 400 562
Shot 'win_v2_auto.png'
State 'E auto'

# ============ F. 恢复系统光标
ClickAt 898 624
Start-Sleep -Milliseconds 1200
ClickAt 400 562
Shot 'win_v2_restored.png'
State 'F restore'
Write-Output ("  taskbar real cursor : {0}" -f (ProbeTaskbar 'cur_v2_restored_arrow.png'))
$reg = Get-Item 'HKCU:\Control Panel\Cursors'
foreach ($k in 'Arrow','IBeam','Wait','Hand','Help','No','Crosshair','NWPen','SizeAll','AppStarting','UpArrow','SizeNS','SizeWE','SizeNWSE','SizeNESW') { Write-Output ("  {0} = {1}" -f $k, $reg.GetValue($k)) }