# Takes screenshots of every tab of FPS BOOST STU into docs/screenshots
# Usage: powershell -ExecutionPolicy Bypass -File tools\take-screenshots.ps1
Add-Type -AssemblyName System.Drawing, System.Windows.Forms, UIAutomationClient, UIAutomationTypes

$root = Split-Path -Parent $PSScriptRoot
$exe  = Join-Path $root 'publish\FPS BOOST STU.exe'
$out  = Join-Path $root 'docs\screenshots'
New-Item -ItemType Directory -Force $out | Out-Null

$p = Start-Process $exe -PassThru
Start-Sleep 5
$win = [System.Windows.Automation.AutomationElement]::RootElement.FindFirst(
  'Children',
  (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ProcessIdProperty, $p.Id)))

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
    Add-Type -Name M -Namespace W -MemberDefinition '[DllImport("user32.dll")] public static extern void mouse_event(int f,int x,int y,int d,int e);' -ErrorAction SilentlyContinue
    [W.M]::mouse_event(2,0,0,0,0); [W.M]::mouse_event(4,0,0,0,0)
    Start-Sleep -Milliseconds 1800
  }
  # move mouse away so hover effects do not cover the UI
  [System.Windows.Forms.Cursor]::Position = New-Object System.Drawing.Point(5,5)
  Start-Sleep -Milliseconds 400
  Shot ($t.ToLower())
}
Stop-Process -Id $p.Id -Force
Write-Host "Done: $out"
