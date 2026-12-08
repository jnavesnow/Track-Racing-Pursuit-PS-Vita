param(
    [Parameter(Mandatory=$true)][string[]]$Keys,
    [Parameter(Mandatory=$true)][string]$OutputDir,
    [string]$Name = 'city_driving',
    [int]$HoldMs = 6000,
    [int]$CaptureAtMs = 3000
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
Add-Type @"
using System;
using System.Runtime.InteropServices;
public struct HMV_KeyInput { public ushort wVk; public ushort wScan; public uint dwFlags; public uint time; public UIntPtr dwExtraInfo; }
[StructLayout(LayoutKind.Explicit)]
public struct HMV_InputUnion { [FieldOffset(0)] public HMV_KeyInput ki; }
public struct HMV_Input { public uint type; public HMV_InputUnion U; }
public static class HMV_Win32 {
  [DllImport("user32.dll", SetLastError=true)] public static extern uint SendInput(uint nInputs, HMV_Input[] pInputs, int cbSize);
  [DllImport("user32.dll")] public static extern uint MapVirtualKey(uint uCode, uint uMapType);
  [DllImport("user32.dll")] public static extern void keybd_event(byte bVk, byte bScan, uint flags, UIntPtr extra);
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
  [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int cmd);
  [DllImport("user32.dll")] public static extern bool BringWindowToTop(IntPtr hWnd);
  [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);
  [DllImport("kernel32.dll")] public static extern uint GetCurrentThreadId();
  [DllImport("user32.dll")] public static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool attach);
}
"@

function Get-Vk([string]$k) {
  switch ($k.Trim().ToUpperInvariant()) {
    'X'{return 0x58}; 'C'{return 0x43}; 'Z'{return 0x5A}; 'V'{return 0x56}
    'Q'{return 0x51}; 'E'{return 0x45}; 'U'{return 0x55}; 'O'{return 0x4F}
    'W'{return 0x57}; 'A'{return 0x41}; 'S'{return 0x53}; 'D'{return 0x44}
    'I'{return 0x49}; 'J'{return 0x4A}; 'K'{return 0x4B}; 'L'{return 0x4C}
    'F'{return 0x46}; 'H'{return 0x48}; 'P'{return 0x50}; 'M'{return 0x4D}
    'ESC'{return 0x1B}; 'ESCAPE'{return 0x1B}; 'ENTER'{return 0x0D}; 'RSHIFT'{return 0xA1}
    '{LEFT}'{return 0x25}; '{RIGHT}'{return 0x27}; '{UP}'{return 0x26}; '{DOWN}'{return 0x28}
    default{throw "Unsupported key $k"}
  }
}

function Send-Key([uint16]$vk, [bool]$up) {
  # Vita3K's SDL keyboard mapping keys off the virtual key. Scan-code-only
  # SendInput presses were accepted by the menu but never held by the emulated
  # stick, so use virtual-key keybd_event for sustained gameplay input.
  $flags = if ($up) { 0x0002 } else { 0 }
  [HMV_Win32]::keybd_event([byte]$vk, 0, [uint32]$flags, [UIntPtr]::Zero)
}

& (Join-Path $PSScriptRoot '..\VisualCheck\focus.ps1') -CloseDialogs | Out-Null
$p = Get-Process Vita3K -ErrorAction Stop | Select-Object -First 1
$root = [System.Windows.Automation.AutomationElement]::RootElement
$cond = New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ProcessIdProperty, $p.Id)
$wins = $root.FindAll([System.Windows.Automation.TreeScope]::Children, $cond)
$game = $null
foreach ($w in $wins) {
  if (($w.Current.Name -like '*ABCD12345*' -or $w.Current.Name -like '*New Unity Project*') -and $w.Current.ClassName -notlike '*Dialog*') { $game = $w; break }
}
if ($null -eq $game) { throw 'Vita3K game window not found' }
$h = [IntPtr]$game.Current.NativeWindowHandle
[void][HMV_Win32]::ShowWindow($h, 9)
$unusedPid = [uint32]0
$targetTid = [HMV_Win32]::GetWindowThreadProcessId($h, [ref]$unusedPid)
$currentTid = [HMV_Win32]::GetCurrentThreadId()
[void][HMV_Win32]::AttachThreadInput($currentTid, $targetTid, $true)
[HMV_Win32]::keybd_event(0x12, 0, 0, [UIntPtr]::Zero)
$fgSet = [HMV_Win32]::SetForegroundWindow($h)
[void][HMV_Win32]::BringWindowToTop($h)
[void][HMV_Win32]::keybd_event(0x12, 0, 2, [UIntPtr]::Zero)
[void][HMV_Win32]::AttachThreadInput($currentTid, $targetTid, $false)
Start-Sleep -Milliseconds 200
"window=$h setForeground=$fgSet foregroundMatch=$([HMV_Win32]::GetForegroundWindow() -eq $h)"

$vks = @()
foreach ($k in $Keys) { $vks += [uint16](Get-Vk $k) }
foreach ($vk in $vks) { Send-Key $vk $true }
Start-Sleep -Milliseconds 50

# Vita3K can drop a key that only receives one WM_KEYDOWN. Re-send keydown
# events while holding so the emulated pad keeps reporting the button/axis.
function Hold-For([int]$ms) {
  if ($ms -le 0) { return }
  $sw = [Diagnostics.Stopwatch]::StartNew()
  while ($sw.ElapsedMilliseconds -lt $ms) {
    foreach ($vk in $vks) { Send-Key $vk $false }
    Start-Sleep -Milliseconds 40
  }
}

try {
  $delay = [Math]::Min($CaptureAtMs, $HoldMs)
  Hold-For $delay
  & (Join-Path $PSScriptRoot '..\VisualCheck\capture.ps1') -OutputDir $OutputDir -Name $Name -NoFocus | ForEach-Object { $_ }
  $remaining = $HoldMs - $delay
  Hold-For $remaining
}
finally {
  foreach ($vk in $vks) { Send-Key $vk $true }
}
"held_keys=$($Keys -join '+') hold=$HoldMs capture_at=$CaptureAtMs"
