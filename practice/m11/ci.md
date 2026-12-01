# М11 — проверка правила TaskTracker и репозитория

## Исходная версия и правило

Создал practice/m11 от main после М10, база c2f0837a98a37b9b8ca3641fc0cf121653f1ac68. Проверки начал 01.12.2026. Использовал Windows 10, .NET SDK 8.0.425, .NET Runtime 8.0.31, PowerShell 7.6.9 и Git Bash.

Взял правило Title из строки 2 [реестра М02](../m02/input-points.md). TaskTracker не использует HTTP: проверкой серверного слоя считаю правило логики TaskService. Проследил создание задачи через Program.AddTask → TaskService.Add → ValidateTask. Проверка выполняется до назначения ID, CreatedAt и добавления в список.

Запустил из корня проекта:

```powershell
./practice/m11/validator-smoke.ps1
```

При отдельной установке SDK передаю его исполняемый файл через параметр DotnetPath. Скрипт создаёт временный проверочный проект .NET 8 и вызывает реальный TaskService.Add; исходный код приложения не меняю.

| Случай | Вход | Ожидание | Получил |
|---|---|---|---|
| S01 | Учебная задача | Задача добавлена, ID 1 | PASS |
| S02 | Пустая строка | ArgumentException, список и поля задачи не изменены | PASS |
| S03 | Три пробела | ArgumentException, список и поля задачи не изменены | PASS |

Получил 3/3 PASS, .NET 8.0.31. Проверку сохранил в [validator-smoke.ps1](validator-smoke.ps1).

## Автоматическая проверка PR

Подготовил [.github/workflows/pp03-quality.yml](../../.github/workflows/pp03-quality.yml) для C#/.NET 8. Запускаю workflow PP03 quality на pull_request и push в main. Job PP03 .NET checks собирает src/TaskTracker/TaskTracker.csproj в Release и запускает validator-smoke.ps1. Зафиксировал SDK 8.0.425 и среду ubuntu-24.04. Выдал workflow только contents: read, сохранение учётных данных checkout отключил.
