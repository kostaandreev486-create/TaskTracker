param(
    [Parameter(Mandatory)][string]$InputDirectory,
    [Parameter(Mandatory)][string]$OutputDirectory,
    [ValidateSet('Before','After')][string]$Phase='After',
    [switch]$RoundTrip
)
$ErrorActionPreference='Stop'
$source=(Resolve-Path -LiteralPath (Join-Path $InputDirectory 'tasks.csv')).Path
$inputs=Get-Content -LiteralPath (Join-Path $InputDirectory 'csv-inputs.json') -Raw | ConvertFrom-Json
$tab=[string][char]9
$expected=@('Обычная задача',($tab+'=1+2'),($tab+'+1+2'),($tab+'-1+2'),($tab+'@SUM(1;2)'),($tab+'  =1+2'),($tab+' =1+2'),($tab+' =1+2'),($tab+' =1+2'),'Запятая, точка; кавычка"','Первая строка Вторая строка','','  текст  ')
if($inputs.Count -ne $expected.Count){throw 'Unexpected CSV fixture'}
New-Item -ItemType Directory -Path $OutputDirectory -Force | Out-Null
if(-not ('CsvSystemCodePage' -as [type])){
    Add-Type @'
using System.Runtime.InteropServices;
public static class CsvSystemCodePage {
    [DllImport("kernel32.dll")] public static extern uint GetACP();
}
'@
}
$excel=$null;$book=$null
try {
    $excel=New-Object -ComObject Excel.Application
    if($excel.Workbooks.Count -ne 0){throw 'Unexpected existing workbooks'}
    $excel.Visible=$false
    $excel.DisplayAlerts=$false
    $excel.AutomationSecurity=3
    $excel.AskToUpdateLinks=$false
    $version=$excel.Version
    function Inspect-Book($workbook,[string]$label) {
        $sheet=$workbook.Worksheets.Item(1)
        $rowCount=[int]$sheet.UsedRange.Rows.Count
        $columnCount=[int]$sheet.UsedRange.Columns.Count
        $formulas=@()
        for($row=1;$row -le $rowCount;$row++){
            for($column=1;$column -le $columnCount;$column++){
                $cell=$sheet.Cells.Item($row,$column)
                if([bool]$cell.HasFormula){$formulas += @{row=$row;column=$column;formula=[string]$cell.Formula}}
                [void][Runtime.InteropServices.Marshal]::ReleaseComObject($cell)
            }
        }
        $checked=@()
        if($Phase -eq 'After'){
            if($rowCount -ne $inputs.Count+1 -or $columnCount -ne 6){throw 'CSV record structure changed during import'}
            for($i=0;$i -lt $inputs.Count;$i++){
                if([int]$sheet.Cells.Item($i+2,1).Value2 -ne $i+1){throw 'CSV record ID mismatch'}
                foreach($column in @(2,5)){
                    $cell=$sheet.Cells.Item($i+2,$column)
                    $actual=[string]$cell.Value2
                    $want=$expected[$i]
                    $readable=if($want.StartsWith($tab)){$want.Substring(1)}else{$want}
                    if($actual -cne $want -and $actual -cne $readable){throw ('CSV text mismatch in case '+($i+1)+', column '+$column)}
                    $checked += @{case=$i+1;column=$column;value=$actual;textPreserved=$true}
                    [void][Runtime.InteropServices.Marshal]::ReleaseComObject($cell)
                }
            }
        }
        [void][Runtime.InteropServices.Marshal]::ReleaseComObject($sheet)
        return [ordered]@{label=$label;rows=$rowCount;columns=$columnCount;formulaCells=$formulas.Count;formulas=$formulas;checkedTextCells=$checked}
    }
    $excel.Workbooks.OpenText($source,65001,1,1,1,$false,$false,$false,$true)
    $book=$excel.ActiveWorkbook
    $first=Inspect-Book $book 'initial-open'
    $results=@($first)
    if($RoundTrip){
        $saved=[IO.Path]::GetFullPath((Join-Path $OutputDirectory 'roundtrip.csv'))
        if(Test-Path -LiteralPath $saved){throw 'Roundtrip target must be new'}
        $book.SaveAs($saved,6)
        $book.Close($false)
        [void][Runtime.InteropServices.Marshal]::ReleaseComObject($book);$book=$null
        $excel.Workbooks.OpenText($saved,[int][CsvSystemCodePage]::GetACP(),1,1,1,$false,$false,$false,$true)
        $book=$excel.ActiveWorkbook
        $results += Inspect-Book $book 'save-and-reopen'
    }
    if($Phase -eq 'Before' -and $first.formulaCells -eq 0){throw 'Baseline risk was not reproduced'}
    if($Phase -eq 'After' -and @($results|Where-Object {$_.formulaCells -ne 0}).Count -ne 0){throw 'CSV formula executed after protection'}
    $result=[ordered]@{phase=$Phase;excelVersion=$version;cases=$inputs.Count;textColumns=2;roundtripFormat=6;roundtripCodePage=[CsvSystemCodePage]::GetACP();results=$results;passed=$true}
    $result|ConvertTo-Json -Depth 8|Set-Content -LiteralPath (Join-Path $OutputDirectory 'excel-check.json') -Encoding utf8
    Write-Output ("Excel {0}: {1} cases, {2} rows, formula cells {3}; checks passed" -f $version,$inputs.Count,$first.rows,$first.formulaCells)
} finally {
    if($book){$book.Close($false);[void][Runtime.InteropServices.Marshal]::ReleaseComObject($book)}
    if($excel){$excel.Quit();[void][Runtime.InteropServices.Marshal]::ReleaseComObject($excel)}
    [GC]::Collect();[GC]::WaitForPendingFinalizers()
}
