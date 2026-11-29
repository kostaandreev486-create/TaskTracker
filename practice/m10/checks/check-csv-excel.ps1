param(
    [Parameter(Mandatory)][string]$InputDirectory,
    [Parameter(Mandatory)][string]$OutputDirectory,
    [ValidateSet('Before','After')][string]$Phase='After',
    [switch]$RoundTrip
)
$ErrorActionPreference='Stop'
$source=(Resolve-Path -LiteralPath (Join-Path $InputDirectory 'tasks.csv')).Path
$inputs=Get-Content -LiteralPath (Join-Path $InputDirectory 'csv-inputs.json') -Raw | ConvertFrom-Json
New-Item -ItemType Directory -Path $OutputDirectory -Force | Out-Null
$excel=$null;$book=$null
try {
    $excel=New-Object -ComObject Excel.Application
    if($excel.Workbooks.Count -ne 0){throw 'New Excel instance has unexpected workbooks'}
    $excel.Visible=$false
    $excel.DisplayAlerts=$false
    $excel.AutomationSecurity=3
    $excel.AskToUpdateLinks=$false
    $version=$excel.Version
    function Inspect-Book($workbook,[string]$label) {
        $sheet=$workbook.Worksheets.Item(1)
        if($sheet.UsedRange.Columns.Count -ne 6){throw 'CSV columns were not imported correctly'}
        $rows=@()
        for($i=0;$i -lt $inputs.Count;$i++){
            foreach($column in @(2,5)){
                $cell=$sheet.Cells.Item($i+2,$column)
                $rows += [ordered]@{case=$i+1;column=$column;input=$inputs[$i];hasFormula=[bool]$cell.HasFormula;value=[string]$cell.Value2}
                [void][Runtime.InteropServices.Marshal]::ReleaseComObject($cell)
            }
        }
        [void][Runtime.InteropServices.Marshal]::ReleaseComObject($sheet)
        return [ordered]@{label=$label;formulaCells=@($rows|Where-Object hasFormula).Count;cells=$rows}
    }
    $excel.Workbooks.OpenText($source,65001,1,1,1,$false,$false,$false,$true)
    $book=$excel.ActiveWorkbook
    $first=Inspect-Book $book 'initial-open'
    $results=@($first)
    if($RoundTrip){
        $saved=[IO.Path]::GetFullPath((Join-Path $OutputDirectory 'roundtrip.csv'))
        if(Test-Path -LiteralPath $saved){throw 'Roundtrip target must be new'}
        $book.SaveAs($saved,62)
        $book.Close($false)
        [void][Runtime.InteropServices.Marshal]::ReleaseComObject($book);$book=$null
        $excel.Workbooks.OpenText($saved,65001,1,1,1,$false,$false,$false,$true)
        $book=$excel.ActiveWorkbook
        $results += Inspect-Book $book 'save-and-reopen'
    }
    if($Phase -eq 'Before' -and $first.formulaCells -eq 0){throw 'Baseline risk was not reproduced'}
    if($Phase -eq 'After' -and @($results|Where-Object {$_.formulaCells -ne 0}).Count -ne 0){throw 'CSV formula executed after protection'}
    $result=[ordered]@{phase=$Phase;excelVersion=$version;cases=$inputs.Count;textColumns=2;results=$results;passed=$true}
    $result|ConvertTo-Json -Depth 8|Set-Content -LiteralPath (Join-Path $OutputDirectory 'excel-check.json') -Encoding utf8
    Write-Output ("Excel {0}: {1} cases, initial formula cells {2}; checks passed" -f $version,$inputs.Count,$first.formulaCells)
} finally {
    if($book){$book.Close($false);[void][Runtime.InteropServices.Marshal]::ReleaseComObject($book)}
    if($excel){$excel.Quit();[void][Runtime.InteropServices.Marshal]::ReleaseComObject($excel)}
    [GC]::Collect();[GC]::WaitForPendingFinalizers()
}
