Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$lines = Get-Content -Path "$PSScriptRoot\input.txt"

function FindInstructionSize([string]$line) {

    for ($insLen = 1; $insLen -le $line.Length; $insLen += 1) {
        $failed = $false
    
        $splits = @()
        for ($i = 0; $i -lt $line.Length; $i += $insLen) {
            $nextSplit = 
            $line.Substring($i, [Math]::Min($insLen,$line.Length-$i))
            while ($nextSplit.Length -lt $insLen) {
                $nextSplit = $nextSplit + "?"
            }

            $splits = $splits + $nextSplit
        }
        
        for ($i = 0; $i -lt $insLen; $i += 1) {
            $charsAtPos = @()
            for($s = 0; $s -lt $splits.Length; $s += 1) {
                if ($splits[$s][$i] -ne '?') {
                    $charsAtPos += @($splits[$s][$i])
                }
            }

            if (@($charsAtPos | select -Unique).Count -gt 1) {
                $failed = $true
                break
            }
        }

        if ($failed -eq $false) {
            return $insLen
        }
    }
}

$accPart1 = 0
foreach($ln in $lines) { $accPart1 += FindInstructionSize($ln) }
$accPart1 = ($lines | ForEach-Object { FindInstructionSize $_ } | measure -Sum).Sum

Write-Output ("Part 1")
Write-Output ($accPart1)

$lineForPartTwo = ""
foreach($ln in $lines) { $lineForPartTwo += $ln }
$resultPart2 = FindInstructionSize $lineForPartTwo

Write-Output ("Part 2")
Write-Output ($resultPart2)