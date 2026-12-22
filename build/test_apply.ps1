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
  [DllImport("user32.dll")] public static extern void mouse_event(uint f, uint dx, uint dy, uint d, IntPtr e);
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern bool GetCursorInfo(ref CURSORINFO ci);
  [DllImport("user32.dll")] public static extern IntPtr LoadCursor(IntPtr h, int id);
  [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern IntPtr LoadCursorFromFile(string path);
}
'@
$b = Split-Path -Parent $MyInvocation.MyCommand.Path
$proc = Get-Process -Id (Get-Content "$b\app.pid")
$h = $proc.MainWindowHandle
[TestWin]::SetForegroundWindow($h) | Out-Null
$r = New-Object TestWin+RECT
[TestWin]::GetWindowRect($h, [ref]$r) | Out-Null
$w = $r.R - $r.L; $hgt = $r.B - $r.T

function Shot($name) {
  $bmp = New-Object System.Drawing.Bitmap $w, $hgt
  $g = [System.Drawing.Graphics]::FromImage($bmp)
  $g.CopyFromScreen($r.L, $r.T, 0, 0, (New-Object System.Drawing.Size $w, $hgt))
  $bmp.Save("$b\$name", [System.Drawing.Imaging.ImageFormat]::Png)
  $g.Dispose(); $bmp.Dispose()
}
function ClickAt($x, $y) {
  [TestWin]::SetCursorPos($r.L + $x, $r.T + $y) | Out-Null
  Start-Sleep -Milliseconds 220
  [TestWin]::mouse_event(2, 0, 0, 0, [IntPtr]::Zero)
  Start-Sleep -Milliseconds 70
  [TestWin]::mouse_event(4, 0, 0, 0, [IntPtr]::Zero)
}
function CurInfo() {
  $ci = New-Object TestWin+CURSORINFO
  $ci.cbSize = [Runtime.InteropServices.Marshal]::SizeOf($ci)
  [TestWin]::GetCursorInfo([ref]$ci) | Out-Null
  return $ci
}
function SaveCursor($hCur, $name) {
  try {
    $icon = [System.Drawing.Icon]::FromHandle($hCur)
    $bmp = $icon.ToBitmap()
    $big = New-Object System.Drawing.Bitmap 192, 192
    $g = [System.Drawing.Graphics]::FromImage($big)
    $g.Clear([System.Drawing.Color]::FromArgb(28, 38, 80))
    $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor
    $g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::Half
    $g.DrawImage($bmp, 0, 0, 192, 192)
    $big.Save("$b\$name", [System.Drawing.Imaging.ImageFormat]::Png)
    $g.Dispose(); $big.Dispose(); $bmp.Dispose()
    return $true
  } catch { return $false }
}

# 1) click Apply
ClickAt 972 566
Start-Sleep -Milliseconds 1300
Shot 'win_applied2.png'
Write-Output '--- registry Arrow:'
(Get-Item 'HKCU:\Control Panel\Cursors').GetValue('Arrow')

# 2) move to header neutral area -> system arrow cursor
[TestWin]::SetCursorPos($r.L + 640, $r.T + 30) | Out-Null
Start-Sleep -Milliseconds 500
$ci = CurInfo
$hArrow = [TestWin]::LoadCursor([IntPtr]::Zero, [TestWin]::IDC_ARROW)
Write-Output ("cursor over header: hCursor=0x{0:X}  defaultArrow=0x{1:X}  same={2}" -f $ci.hCursor.ToInt64(), $hArrow.ToInt64(), ($ci.hCursor -eq $hArrow))
Write-Output ("save cursor bitmap: " + (SaveCursor $ci.hCursor 'cursor_arrow_applied.png'))

# 3) hover trial link area -> hand cursor
[TestWin]::SetCursorPos($r.L + 444, $r.T + 629) | Out-Null
Start-Sleep -Milliseconds 500
$ci2 = CurInfo
Write-Output ("cursor over link: hCursor=0x{0:X}" -f $ci2.hCursor.ToInt64())
Write-Output ("save cursor bitmap: " + (SaveCursor $ci2.hCursor 'cursor_link_hover.png'))

# 4) move to trial input -> IBeam cursor
[TestWin]::SetCursorPos($r.L + 200, $r.T + 628) | Out-Null
Start-Sleep -Milliseconds 500
$ci3 = CurInfo
Write-Output ("cursor over input: hCursor=0x{0:X}" -f $ci3.hCursor.ToInt64())
Write-Output ("save cursor bitmap: " + (SaveCursor $ci3.hCursor 'cursor_input_hover.png'))
Shot 'win_hover_trial.png'