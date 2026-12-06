# М13 — проверка индексированного C#-кода перед коммитом

## Настройка

06.12.2026 проверил [pre-commit](hooks/pre-commit) в отдельном локальном клоне TaskTracker. Использовал Windows 10, Git Bash 5.3.15, .NET SDK 8.0.425. В рабочем проекте до настройки core.hooksPath не был задан; существующие пользовательские хуки не заменял. Учебный файл M13HookDemo.cs сохранил только в пробном клоне.

В Git Bash выполнил:

```bash
export PATH="$(cygpath -u "$LOCALAPPDATA")/Microsoft/dotnet:$PATH"
export DOTNET_ROOT="$LOCALAPPDATA/Microsoft/dotnet"
export DOTNET_ROOT_X64="$DOTNET_ROOT"
dotnet --version
lab="$(mktemp -d)"
git clone --local . "$lab/demo"
cd "$lab/demo"
chmod +x practice/m13/hooks/pre-commit
git config --local core.hooksPath practice/m13/hooks
git config --get core.hooksPath
```

Получил practice/m13/hooks. Выбрал установленный .NET SDK 8.0.425 через PATH этой сессии. Для повторения использую Git Bash с доступным dotnet --version и SDK для net8.0. Файл хука сохранил без BOM, с LF и режимом Git 100755.

Хук проверяет изменения src и файлов настройки сборки. Экспортирую полный индекс через git checkout-index во временный каталог и вызываю dotnet build для TaskTracker.csproj из этой копии. Рабочие файлы, индекс и HEAD самой проверкой не изменяю. Сборка проверяет синтаксис и связанные ошибки компиляции; учебные коммиты с ошибками не отправляю на GitHub.

## Три проверки

| Случай | Индекс и рабочий файл | Фактический результат |
|---|---|---|
| Обычный коммит | Оба содержат корректный Value() => 1 | Код 0; staged build passed; создан c748912 |
| Ошибка только в индексе | В индексе Value( => 1; рабочий файл уже исправлен на Value() => 2 | Код 1; ошибки CS1001 и CS1026; HEAD остался c748912 |
| Исправленный коммит | Повторно добавил исправление через git add | Код 0; staged build passed; создан 742627f |

Для второго случая выполнил:

```bash
printf 'namespace TaskTracker;\ninternal static class M13HookDemo { public static int Value( => 1; }\n' > src/TaskTracker/M13HookDemo.cs
git add -- src/TaskTracker/M13HookDemo.cs
printf 'namespace TaskTracker;\ninternal static class M13HookDemo { public static int Value() => 2; }\n' > src/TaskTracker/M13HookDemo.cs
git diff --cached -- src/TaskTracker/M13HookDemo.cs
git diff -- src/TaskTracker/M13HookDemo.cs
git commit -m "М13: учебная ошибка в индексе"
echo $?
git add -- src/TaskTracker/M13HookDemo.cs
git commit -m "М13: исправленный учебный коммит"
echo $?
```

Зафиксировал существенные строки вывода; пути временных каталогов и время сборки опустил:

```text
HOOKS=practice/m13/hooks
NORMAL_EXIT=0
NORMAL_HEAD=c74891217a11d4135cf36b8f5a14f66ca97cb0bb
pre-commit: staged build passed.
error CS1001: Требуется идентификатор.
error CS1026: Требуется ")"
pre-commit: commit rejected; fix and stage the C# changes.
REJECTED_EXIT=1
REJECTED_HEAD_UNCHANGED=yes
CORRECTED_EXIT=0
CORRECTED_HEAD=742627f3b6113ffc47d77a327b908eb75724c424
pre-commit: staged build passed.
```

Сравнил HEAD до и после отклонения: новый коммит не появился. После успешного повтора рабочее дерево пробного клона чистое. Синтаксическую ошибку в основной проект не переносил.

## Связь с CI М11

Локальный pre-commit проверяет индекс перед созданием коммита на моём компьютере. При изменениях только документации сборку пропускает. Хук не выполняет тесты контракта и не заменяет серверный контроль.

[Workflow М11](../../.github/workflows/pp03-quality.yml) независимо собирает TaskTracker на GitHub и дополнительно проверяет три случая валидатора. Хук можно не установить или обойти локально, поэтому для main сохраняю обязательный PR и успешный PP03 .NET checks. Реальные успешный, ошибочный и исправленный прогоны CI описал в [М11](../m11/ci.md).
