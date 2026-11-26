# М09 — характеристики сценария создания задачи

В качестве базы использовал версию М08 bc9060df7cba9130b8ade486c4e0f950cdfa7acc. Итоговый код зафиксировал в a60cc6a; логические изменения — в 7ee7e41 и 84e1198. Работу выполнил в ветке practice/m09. Результаты опубликовал в [PR №11](https://github.com/kostaandreev486-create/TaskTracker/pull/11), который слит в main и закрыт.

Сценарий: [алгоритм М08](../m08/algorithm.md) и [исходные проверки](../m08/characterization.md). Целевые файлы — src/TaskTracker/Program.cs и src/TaskTracker/Services/TaskService.cs. Сравниваются AddTask, Add и новый ValidateTask, а не метрики разных участков проекта.

## Окружение и единые правила

26.11.2026, Windows 10 Pro 19045; .NET SDK 8.0.425; приложение .NET 8.0.31; PowerShell 7.6.9; Lizard 1.26.1, режим C#. VS Code 1.147.0, установлены C# Dev Kit 3.40.215 и C# 2.160.4; Visual Studio Community 2022 17.14.45, сборка 17.14.37906.3. В Visual Studio использованы штатные инструменты C#; отдельные сторонние анализаторы не добавлялись.

Действуют .editorconfig и .gitattributes М04: UTF-8 без BOM, 4 пробела, LF и завершающая новая строка. SDK и правила до/после одинаковы. Сборка проверяет фактический TaskTracker.csproj; исходный минимальный .sln без конфигураций не используется как доказательство сборки. Команда dotnet format проверяет этот же .csproj и абсолютные пути двух выбранных файлов с --verify-no-changes --no-restore; сам форматтер SDK использует Runtime 8.0.31, отдельно от приложения.

Уточнение окружения: М08 выполнялся на Runtime 8.0.34, а оба новых прогона М09 — на 8.0.31 из явно выбранного DOTNET_ROOT. Версия подтверждена Environment.Version в C11 и путём реально загруженной coreclr.dll из Microsoft.NETCore.App/8.0.31 у отдельного изолированного TaskTracker. Поэтому перед рефакторингом повторно установлена базовая линия на той же среде, что и после; прежняя отметка 8.0.34 не переносится на новые наблюдения.

## Фактическое сравнение IDE

| Операция | VS Code | Visual Studio |
|---|---|---|
| Навигация | Ctrl+P к файлу и Ctrl+G к строке сработали; семантические функции ограничены Restricted Mode | Открытие того же файла через DTE; Edit.GoToDefinition от вызова ValidateTask на строке 21 привела к объявлению на строке 32 |
| Переименование | F2 не открыл Rename Symbol; ручной вариант Ctrl+D выделил ровно 3 употребления task в AddTask, они заменены на createdTask и сохранены Ctrl+S | После Extract Method штатное inline-переименование NewMethod в ValidateTask; Shift+Enter показал preview 2 ссылок в одном файле |
| Выделение метода | C#-расширения не активированы полностью в Restricted Mode; операция выполнялась во второй IDE | Реальная Refactor.ExtractMethod над исходными строками 21–29 TaskService.cs; получен private static void ValidateTask(TaskItem task) |
| Форматирование | Shift+Alt+F показала сообщение об отсутствии активного форматтера C#; это ограничение данного режима запуска | Edit.FormatDocument выполнена; байты сохранённого файла до/после команды совпали |
| Диагностика | Статус Limited Activation / The workspace is not trusted; No Problems не принимается за полный анализ C# | После реальной сборки: 0 ошибок, 0 предупреждений, 1 информационное CA1510 с предложением ThrowIfNull |

Ограничения VS Code относятся к фактическому режиму открытой папки, а не к общим возможностям продукта. Настройки доверия не менялись. Методичка допускает точечное ручное переименование при недоступной команде; обе IDE внесли подтверждённые изменения в код. В VS Code область проверена тремя выделениями и diff, в Visual Studio — настоящим preview вызова и объявления. Снимки доступны в screenshots.zip.

## Изменения и сохранённый контракт

7ee7e41: локальный task → createdTask в AddTask — объявление, аргумент service.Add и подстановка ID в сообщении; другие одноимённые переменные не менялись. Тип, область видимости, значения и порядок действий сохранены.

84e1198: обе проверки аргумента вынесены в ValidateTask. Параметр — TaskItem task, результат — void, видимость — private, метод static, полей экземпляра не использует. Сохранены null-guard, проверка IsNullOrWhiteSpace, ArgumentNullException с nameof(task) и ArgumentException с прежним текстом. ValidateTask вызывается до ID, CreatedAt и tasks.Add. Публичный Add и обработка исключений интерфейса не менялись.

a60cc6a: отдельный контроль EOL. Visual Studio вставила одно CRLF и 89 LF, рабочий файл затем нормализован в LF. Индекс Git уже хранит LF, поэтому после нормализации отдельного содержательного diff исходника нет. Подробности — [formatting.md](formatting.md).

## Метрики до и после

NLOC — строки кода без пустых строк и комментариев; CCN — цикломатическая сложность по одной версии Lizard. Сырые замеры проекта сохранены в [metrics-raw.md](metrics-raw.md); его стандартная заключительная строка о М03 является общим текстом инструмента.

| Фрагмент | CCN до | CCN после | NLOC до | NLOC после |
|---|---|---|---|---|
| Program.AddTask, 57–91 | 5 | 5 | 29 | 29 |
| TaskService.Add, до 19–38, после 19–30 | 4 | 2 | 16 | 9 |
| TaskService.ValidateTask, после 32–43 | отсутствует | 3 | отсутствует | 11 |

У Add стало проще отдельно проследить присвоение ID и добавление в список. Условия проверки не исчезли: они находятся в новом методе. Сумма CCN двух методов равна 5 против прежних 4 из-за базовой единицы новой функции; снижение общей сложности этим не доказывается. NLOC пары выросло с 16 до 20 из-за вызова, объявления и скобок нового метода.

Проект: 10 C#-файлов; строки кода 592 → 596; функций 37 → 38; средняя CCN 2,38 → 2,34; максимум остался 9 у HandleMenuChoice. Сборка выбранного .csproj до и после: 0 ошибок и предупреждений. dotnet format до и после: код выхода 0. Последняя проверка git ls-files --eol: i/lf и w/lf в обоих файлах; git diff --check — без замечаний. Информационное CA1510 в IDE не скрывается и не выдаётся за ошибку сборки.

## Повторение замеров

Использовать SDK 8.0.425 и Lizard 1.26.1. При нескольких SDK выбрать путь к исследованному dotnet.exe явно.

```powershell
dotnet build src/TaskTracker/TaskTracker.csproj --configuration Release
$root = (Get-Location).Path
dotnet format src/TaskTracker/TaskTracker.csproj --include (Join-Path $root 'src/TaskTracker/Program.cs') (Join-Path $root 'src/TaskTracker/Services/TaskService.cs') --verify-no-changes --no-restore
python -m lizard -l csharp src/TaskTracker/Program.cs src/TaskTracker/Services/TaskService.cs
git ls-files --eol -- src/TaskTracker/Program.cs src/TaskTracker/Services/TaskService.cs
git diff --check bc9060d
pwsh -NoProfile -File practice/m08/checks/run-checks.ps1
```

Повторил все 12 исходных случаев до и после на новых изолированных учебных данных. Сравнение записал в [regression.md](regression.md), первичные журналы и состояния сохранил в regression-evidence.zip. Ошибку C10 подтвердил как базовое поведение и описал в [задаче №10](https://github.com/kostaandreev486-create/TaskTracker/issues/10).
