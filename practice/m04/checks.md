# Протокол командных проверок М04

Дата: 13.11.2026. SDK .NET 8.0.425.

## Замер до автоформатирования

Исходники из родителя коммита `08e4a9c`, действующие правила `.editorconfig`, отдельная рабочая копия.

```text
<рабочая папка>\study\m04-before\src\TaskTracker\Program.cs(314,2): error FINALNEWLINE: Исправить завершающий символ новой строки. Insert '\n'. [<рабочая папка>\study\m04-before\src\TaskTracker\TaskTracker.csproj]
<рабочая папка>\study\m04-before\src\TaskTracker\Services\TaskStorage.cs(19,9): warning IDE0011: Добавить фигурные скобки в оператор "if". [<рабочая папка>\study\m04-before\src\TaskTracker\TaskTracker.csproj]
<рабочая папка>\study\m04-before\src\TaskTracker\Services\TaskStorage.cs(24,9): warning IDE0011: Добавить фигурные скобки в оператор "if". [<рабочая папка>\study\m04-before\src\TaskTracker\TaskTracker.csproj]
<рабочая папка>\study\m04-before\src\TaskTracker\Services\TaskStorage.cs(35,9): warning IDE0011: Добавить фигурные скобки в оператор "if". [<рабочая папка>\study\m04-before\src\TaskTracker\TaskTracker.csproj]
<рабочая папка>\study\m04-before\src\TaskTracker\Services\TaskStorage.cs(20,20): warning IDE0028: Инициализацию коллекции можно упростить. [<рабочая папка>\study\m04-before\src\TaskTracker\TaskTracker.csproj]
<рабочая папка>\study\m04-before\src\TaskTracker\Services\TaskStorage.cs(25,20): warning IDE0028: Инициализацию коллекции можно упростить. [<рабочая папка>\study\m04-before\src\TaskTracker\TaskTracker.csproj]
<рабочая папка>\study\m04-before\src\TaskTracker\Services\TaskStorage.cs(28,16): warning IDE0028: Инициализацию коллекции можно упростить. [<рабочая папка>\study\m04-before\src\TaskTracker\TaskTracker.csproj]
<рабочая папка>\study\m04-before\src\TaskTracker\Modules\Reports\CsvReportExporter.cs(24,9): warning IDE0011: Добавить фигурные скобки в оператор "if". [<рабочая папка>\study\m04-before\src\TaskTracker\TaskTracker.csproj]
<рабочая папка>\study\m04-before\src\TaskTracker\Modules\Reports\CsvReportExporter.cs(53,9): warning IDE0011: Добавить фигурные скобки в оператор "if". [<рабочая папка>\study\m04-before\src\TaskTracker\TaskTracker.csproj]
<рабочая папка>\study\m04-before\src\TaskTracker\Modules\Reports\CsvReportExporter.cs(53,30): warning IDE0300: Инициализацию коллекции можно упростить. [<рабочая папка>\study\m04-before\src\TaskTracker\TaskTracker.csproj]
<рабочая папка>\study\m04-before\src\TaskTracker\Modules\Reports\CsvReportExporter.cs(53,30): warning IDE0300: Инициализацию коллекции можно упростить. [<рабочая папка>\study\m04-before\src\TaskTracker\TaskTracker.csproj]
<рабочая папка>\study\m04-before\src\TaskTracker\Services\TaskService.cs(21,9): warning IDE0011: Добавить фигурные скобки в оператор "if". [<рабочая папка>\study\m04-before\src\TaskTracker\TaskTracker.csproj]
<рабочая папка>\study\m04-before\src\TaskTracker\Services\TaskService.cs(24,9): warning IDE0011: Добавить фигурные скобки в оператор "if". [<рабочая папка>\study\m04-before\src\TaskTracker\TaskTracker.csproj]
<рабочая папка>\study\m04-before\src\TaskTracker\Services\TaskService.cs(45,9): warning IDE0011: Добавить фигурные скобки в оператор "if". [<рабочая папка>\study\m04-before\src\TaskTracker\TaskTracker.csproj]
<рабочая папка>\study\m04-before\src\TaskTracker\Services\TaskService.cs(54,9): warning IDE0011: Добавить фигурные скобки в оператор "if". [<рабочая папка>\study\m04-before\src\TaskTracker\TaskTracker.csproj]
<рабочая папка>\study\m04-before\src\TaskTracker\Services\TaskService.cs(55,20): warning IDE0028: Инициализацию коллекции можно упростить. [<рабочая папка>\study\m04-before\src\TaskTracker\TaskTracker.csproj]
<рабочая папка>\study\m04-before\src\TaskTracker\Program.cs(118,5): warning IDE0011: Добавить фигурные скобки в оператор "if". [<рабочая папка>\study\m04-before\src\TaskTracker\TaskTracker.csproj]
<рабочая папка>\study\m04-before\src\TaskTracker\Program.cs(123,5): warning IDE0011: Добавить фигурные скобки в оператор "if". [<рабочая папка>\study\m04-before\src\TaskTracker\TaskTracker.csproj]
<рабочая папка>\study\m04-before\src\TaskTracker\Program.cs(146,5): warning IDE0011: Добавить фигурные скобки в оператор "if". [<рабочая папка>\study\m04-before\src\TaskTracker\TaskTracker.csproj]
<рабочая папка>\study\m04-before\src\TaskTracker\Program.cs(148,5): warning IDE0011: Добавить фигурные скобки в оператор "else". [<рабочая папка>\study\m04-before\src\TaskTracker\TaskTracker.csproj]
<рабочая папка>\study\m04-before\src\TaskTracker\Program.cs(238,5): warning IDE0011: Добавить фигурные скобки в оператор "if". [<рабочая папка>\study\m04-before\src\TaskTracker\TaskTracker.csproj]
<рабочая папка>\study\m04-before\src\TaskTracker\Program.cs(241,5): warning IDE0011: Добавить фигурные скобки в оператор "if". [<рабочая папка>\study\m04-before\src\TaskTracker\TaskTracker.csproj]
<рабочая папка>\study\m04-before\src\TaskTracker\Program.cs(244,5): warning IDE0011: Добавить фигурные скобки в оператор "if". [<рабочая папка>\study\m04-before\src\TaskTracker\TaskTracker.csproj]

```

Итого: 23 нарушения в 4 файлах.

## Свежий клон ветки practice/m04

```text
$ dotnet restore src/TaskTracker/TaskTracker.csproj --ignore-failed-sources
  Определение проектов для восстановления...
  Все проекты обновлены для восстановления.
Код возврата: 0

$ dotnet build src/TaskTracker/TaskTracker.csproj --no-restore
  TaskTracker -> <рабочая папка>\study\m04-check\src\TaskTracker\bin\Debug\net8.0\TaskTracker.dll

Сборка успешно завершена.
    Предупреждений: 0
    Ошибок: 0

Прошло времени 00:00:00.46
Код возврата: 0

$ dotnet format src/TaskTracker/TaskTracker.csproj --verify-no-changes --no-restore
Код возврата: 0

Интерактивный контрольный прогон в отдельном каталоге:
создание задачи, экспорт CSV, повторный запуск и просмотр сохранённой задачи — успешно.
Проверка созданных JSON и CSV: название «Проверка М04», Id=1, приоритет High.
```

## Проверка форматирования в IDE

В пустом профиле VS Code Temp 1 установлены три рекомендованных расширения
проекта и зависимость .NET Install Tool. Команды Shift+Alt+F и Ctrl+S применены
к TaskService.cs, TaskStorage.cs и CsvReportExporter.cs. Затем TaskService.cs
отформатирован и сохранён в Visual Studio.

После этих действий повторно выполнены сборка .csproj, dotnet format
--verify-no-changes --no-restore, git diff --exit-code и git status --porcelain.
Ошибок и предупреждений сборки: 0; код возврата линтера и diff: 0; status пустой.
Командная проверка заняла 5,9 с без установки SDK и расширений.

Подтверждение: check-empty-diff.png. Состояние чистого профиля: clean-ide.png.
Все десять файлов C# в клоне имеют i/lf w/lf. Экспорты IDE получены через
штатные мастера; проверены JSON профиля и XML выбранных параметров C#.
