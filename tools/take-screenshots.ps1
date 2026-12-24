# Takes clean screenshots of every tab of FPS BOOST STU into docs/screenshots.
# The app is shown over a neutral dark-violet backdrop, so the user's desktop is never visible.
# Usage: powershell -ExecutionPolicy Bypass -File tools\take-screenshots.ps1
Add-Type -AssemblyName System.Drawing, System.Windows.Forms, UIAutomationClient, UIAutomationTypes
Add-Type -Name M -Namespace W -MemberDefinition '
[DllImport("user32.dll")] public static extern void mouse_event(int f,int x,int y,int d,int e);
[DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
[DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr a, int x, int y, int cx, int cy, uint f);'

$root = Split-Path -Parent $PSScriptRoot
$exe  = Join-Path $root 'publish\FPS BOOST STU.exe'
$out  = Join-Path $root 'docs\screenshots'
New-Item -ItemType Directory -Force $out | Out-Null

# --- backdrop: full-screen window with a plain gradient, covers the desktop ---
$screen = [System.Windows.Forms.Screen]::PrimaryScreen.Bounds
$back = New-Object System.Windows.Forms.Form
$back.FormBorderStyle = 'None'
$back.StartPosition = 'Manual'
$back.Bounds = $screen
$back.TopMost = $true
$back.ShowInTaskbar = $false
$back.Add_Paint({
  param($s, $e)
  $br = New-Object System.Drawing.Drawing2D.LinearGradientBrush($s.ClientRectangle,
        [System.Drawing.Color]::FromArgb(30, 14, 70), [System.Drawing.Color]::FromArgb(8, 4, 28), 45)
  $e.Graphics.FillRectangle($br, $s.ClientRectangle)
  $br.Dispose()
})
$back.Show()
[System.Windows.Forms.Application]::DoEvents()

# --- start the app on top of the backdrop ---
$p = Start-Process $exe -PassThru
Start-Sleep 5
$win = [System.Windows.Automation.AutomationElement]::RootElement.FindFirst(
  'Children',
  (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ProcessIdProperty, $p.Id)))
$hwnd = [IntPtr]$win.Current.NativeWindowHandle
# HWND_TOPMOST = -1, SWP_NOMOVE|SWP_NOSIZE = 3
[W.M]::SetWindowPos($hwnd, [IntPtr](-1), 0, 0, 0, 0, 3) | Out-Null
[W.M]::SetForegroundWindow($hwnd) | Out-Null
Start-Sleep 1

function Shot($name) {
  $r = $win.Current.BoundingRectangle
  $bmp = New-Object System.Drawing.Bitmap ([int]$r.Width), ([int]$r.Height)
  $g = [System.Drawing.Graphics]::FromImage($bmp)
  $g.CopyFromScreen([int]$r.X, [int]$r.Y, 0, 0, $bmp.Size)
  $bmp.Save((Join-Path $out "$name.png"), [System.Drawing.Imaging.ImageFormat]::Png)
  $g.Dispose(); $bmp.Dispose()
}

$tabs = 'Home','Graphics','CPU','Memory','Network','Advanced'
foreach ($t in $tabs) {
  $cond = New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::NameProperty, $t)
  $el = $win.FindFirst('Descendants', $cond)
  if ($el) {
    $pt = $el.GetClickablePoint()
    [System.Windows.Forms.Cursor]::Position = New-Object System.Drawing.Point([int]$pt.X, [int]$pt.Y)
    [W.M]::mouse_event(2,0,0,0,0); [W.M]::mouse_event(4,0,0,0,0)
    Start-Sleep -Milliseconds 1800
  }
  # park the mouse on the backdrop (outside the app window)
  [System.Windows.Forms.Cursor]::Position = New-Object System.Drawing.Point(2,2)
  Start-Sleep -Milliseconds 400
  Shot ($t.ToLower())
}
Stop-Process -Id $p.Id -Force
$back.Close()
Write-Host "Done: $out"
