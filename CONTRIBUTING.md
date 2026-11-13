# Как работать с проектом

Инструкция для нового участника: от `git clone` до первого коммита. Проверено в чистом окружении
(новая папка и пустой профиль VS Code) — см. `practice/m04/README.md`.

## 1. Что установить

| Программа | Версия | Зачем |
|---|---|---|
| .NET SDK | 8.0.x (проверка: `dotnet --version` → `8.0.…`) | сборка, запуск и проверка стиля (`dotnet format` входит в SDK) |
| Git | 2.40 и новее | получить код и работать с ветками |
| VS Code | 1.95 и новее | основная среда; расширения проект предложит сам (раздел 3) |
| Visual Studio Community 2022 | 17.8 и новее, рабочая нагрузка «Разработка классических приложений .NET» | вторая среда (необязательно) |

Если `dotnet --version` пишет `No .NET SDKs were found`, в `PATH` найден только .NET Runtime:
установите .NET 8 SDK или добавьте в начало `PATH` каталог SDK
(например, `%LOCALAPPDATA%\Microsoft\dotnet`, если SDK поставило расширение C# для VS Code).

## 2. Как запустить проект

TaskTracker — консольное приложение без сервера и базы данных. Задачи хранятся в файле
`data/tasks.json` **относительно текущего каталога**, поэтому запускать нужно из `src/TaskTracker`.

```
git clone --branch practice/m04 https://github.com/kostaandreev486-create/TaskTracker.git
cd TaskTracker
dotnet restore src/TaskTracker/TaskTracker.csproj
dotnet build src/TaskTracker/TaskTracker.csproj
cd src/TaskTracker
dotnet run
```

В Windows то же самое делает `scripts\run.bat` (двойной щелчок).

Пока модуль не влит в `main`, при клонировании нужна ветка `practice/m04`:
в основной ветке ещё нет командных настроек. После слияния можно клонировать без `--branch`.
Команды явно указывают `.csproj`: в исходном `TaskTracker.sln` нет конфигураций сборки,
и `dotnet build TaskTracker.sln` может сообщить об успехе, ничего не собрав.

Данные:
- При первом запуске список задач пустой; файл `src/TaskTracker/data/tasks.json` создаётся при выходе (пункт меню «0»).
- Тестовые данные: скопируйте `data/tasks.example.json` в `src/TaskTracker/data/tasks.json` до запуска —
  в программе появятся две задачи-примера.
- Отчёт CSV (меню «8» → «3») сохраняется в `src/TaskTracker/reports/tasks.csv`.
- Пользователей и паролей в программе нет. `config/appsettings.example.json` программа не читает — это пример
  формата; личную копию называйте `config/appsettings.Development.json` (она в `.gitignore`).

Папки `data/` и `reports/` внутри `src/TaskTracker` — рабочие данные, в репозиторий они не попадают.

## 3. Настройки редактора

В корне проекта лежат общие настройки — их не нужно повторять руками:

| Файл | Что задаёт |
|---|---|
| `.editorconfig` | UTF-8, окончания строк LF, отступ 4 пробела (JSON и XML — 2), пустая строка в конце файла, правила форматирования C# и правила линтера |
| `.gitattributes` | в репозитории и в рабочей папке все текстовые файлы с LF, `.bat`/`.cmd`/`.sln` — с CRLF |
| `.vscode/settings.json` | то же для VS Code + форматтер C#, решение `TaskTracker.sln`, скрытые `bin/` и `obj/` |
| `.vscode/extensions.json` | рекомендуемые расширения: C# Dev Kit, C#, EditorConfig |

**VS Code.** File → Open Folder → корень проекта. В правом нижнем углу появится
«Do you want to install the recommended extensions…» → **Install**. Если окно не появилось:
Extensions (Ctrl+Shift+X) → в поиске `@recommended` → установить все три.
Если VS Code спрашивает о доверии к папке — **Yes, I trust the authors**, иначе C# Dev Kit не работает.
Проверка: откройте любой `.cs` файл — в строке состояния `Spaces: 4`, `UTF-8`, `LF`.

**Visual Studio 2022.** Откройте `TaskTracker.sln`. `.editorconfig` подхватывается автоматически,
отдельно ничего настраивать не нужно; форматирование документа — Ctrl+K, Ctrl+D.
Личные настройки среды (тема, шрифт, сочетания клавиш) — по желанию, в репозиторий не кладутся.
Пример экспорта: `practice/m04/vs-settings.vssettings`
(Средства → Импорт и экспорт параметров → Импортировать выбранные параметры среды).

## 4. Проверка стиля кода

Линтер — `dotnet format` (входит в .NET SDK) с правилами из `.editorconfig`. Команды — из корня проекта:

```
dotnet format src/TaskTracker/TaskTracker.csproj --verify-no-changes
dotnet format src/TaskTracker/TaskTracker.csproj
```

Первая команда только проверяет: код возврата 0 и пустой вывод — ошибок нет;
код 2 и строки `warning IDE…` — есть нарушения. Вторая команда исправляет всё, что можно исправить автоматически.

Перед каждым коммитом: сохраните файлы (форматирование — Shift+Alt+F в VS Code или Ctrl+K, Ctrl+D в Visual Studio),
выполните `dotnet format src/TaskTracker/TaskTracker.csproj --verify-no-changes`
и `dotnet build src/TaskTracker/TaskTracker.csproj` — обе команды без ошибок.

## 5. Ветки и коммиты

- Ветки: от `main`, имя по смыслу — `practice/m04`, `fix/task-id-reuse`, `feature/search-by-assignee`.
  В `main` — только через Pull Request.
- Сообщения коммитов: префикс и что сделано, по-русски — `fix: …`, `feature: …`, `refactor: …`,
  `style: …`, `docs: …`, `chore: …` (настройки, служебные файлы).
- Изменения форматирования и изменения логики — **в разных коммитах**: сначала `style: …` (только `dotnet format`),
  потом изменения кода. Так при ревью видно, что форматирование логику не меняло.

## 6. Чего не коммитить

- Результаты сборки: `bin/`, `obj/`.
- Личные файлы сред: `.vs/`, `*.user`, `*.suo`, файлы в `.vscode/` кроме `settings.json` и `extensions.json`
  (например, `launch.json` с личными путями).
- Рабочие данные программы: `src/TaskTracker/data/`, `src/TaskTracker/reports/`, `data/tasks.json`.
- Личные заметки и временные файлы: `notes_local.txt`, `temp/`, `*.tmp`, `*.log`.
- Пароли и личную конфигурацию: `config/appsettings.Development.json`.

Всё перечисленное уже есть в `.gitignore`; если `git status` показывает такой файл — не добавляйте его.
