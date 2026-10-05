# TaskTracker

## Описание

TaskTracker — учебный проект для хранения и просмотра списка задач.
Приложение написано на C# и представляет собой консольную программу для платформы .NET 8.
При запуске программа создаёт демонстрационный список задач и выводит в консоль номер, название и признак выполнения каждой задачи.
Проект используется в практических работах для изучения аудита, очистки и документирования репозитория, а также работы с Git и GitHub.

Текущая версия программы: **1.3**.

## Используемые технологии

- C#
- .NET 8 (`net8.0`)
- Git
- GitHub

## Требования

- .NET 8 SDK (проверка: `dotnet --version` должна выводить версию 8.x).
- Git — для получения исходного кода и работы с репозиторием.
- Операционная система, поддерживаемая .NET 8 (Windows, Linux или macOS).

## Структура проекта

```text
TaskTracker_AuditProject/
│
├── src/
│   └── TaskTracker/            исходный код приложения
│       ├── Models/             модель задачи (TaskItem)
│       ├── Services/           работа со списком задач (TaskService)
│       ├── Utils/              вспомогательные классы (FileHelper)
│       ├── Program.cs          точка входа
│       └── TaskTracker.csproj  файл проекта (.NET 8)
│
├── docs/                       документация (USER_GUIDE.md, TODO.md)
├── config/                     пример конфигурации (appsettings.example.json)
├── data/                       пример данных (tasks.json)
├── scripts/                    скрипт запуска run.bat
│
├── TaskTracker.sln
├── README.md
├── CHANGELOG.md
└── .gitignore
```

## Запуск

1. Установить .NET 8 SDK.
2. Открыть терминал в корневом каталоге проекта `TaskTracker_AuditProject`.
3. Перейти в каталог приложения:

   ```bash
   cd src/TaskTracker
   ```

4. Восстановить зависимости:

   ```bash
   dotnet restore
   ```

5. Собрать проект:

   ```bash
   dotnet build
   ```

6. Запустить:

   ```bash
   dotnet run
   ```

В Windows можно также запустить файл `scripts/run.bat`.

Если команда `dotnet --version` сообщает `No .NET SDKs were found`, значит в `PATH` найден только .NET Runtime без SDK. Установите .NET 8 SDK или добавьте в начало `PATH` каталог, где установлен SDK (например, `%LOCALAPPDATA%\Microsoft\dotnet`, если SDK установлен расширением C# для VS Code).

Для локальной настройки скопируйте `config/appsettings.example.json` в `config/appsettings.Development.json` и укажите свои значения. Файл `appsettings.Development.json` исключён из Git и не должен публиковаться.

## Основные возможности

- вывод версии программы при запуске;
- формирование демонстрационного списка задач;
- вывод списка задач в консоль: номер, название, признак выполнения.

Подробнее — в [руководстве пользователя](docs/USER_GUIDE.md). История изменений — в [CHANGELOG.md](CHANGELOG.md).
