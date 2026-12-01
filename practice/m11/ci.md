# М11 — проверка правила TaskTracker и репозитория

## Исходная версия и правило

Создал practice/m11 от main после М10, база c2f0837a98a37b9b8ca3641fc0cf121653f1ac68. Проверки начал 01.12.2026. Использовал Windows 10, .NET SDK 8.0.425, .NET Runtime 8.0.31, PowerShell 7.6.9 и Git Bash.

Взял правило Title из строки 2 [реестра М02](../m02/input-points.md). TaskTracker не использует HTTP: проверкой серверного слоя считаю правило логики TaskService. Проследил создание задачи через Program.AddTask → TaskService.Add → ValidateTask: вызов сервиса находится в Program.cs:93, проверка — в TaskService.cs:21, условие пустого названия — в TaskService.cs:39. Проверка выполняется до назначения ID, CreatedAt и добавления в список.

Проверку разместил непосредственно в шаге Check validator contract файла pp03-quality.yml. Для локального повтора выполняю из корня проекта в PowerShell 7 при доступном в PATH .NET SDK:

```powershell
$workflow = Get-Content .github/workflows/pp03-quality.yml -Raw
$step = ($workflow -split '(?m)^        run: \|\r?$')[-1]
$step = $step -replace '(?m)^          ', ''
& ([scriptblock]::Create($step))
```

Шаг создаёт временный проверочный проект .NET 8 и вызывает реальный TaskService.Add; исходный код приложения не меняю.

| Случай | Вход | Ожидание | Получил |
|---|---|---|---|
| S01 | Учебная задача | Задача добавлена, ID 1 | PASS |
| S02 | Пустая строка | ArgumentException, список и поля задачи не изменены | PASS |
| S03 | Три пробела | ArgumentException, список и поля задачи не изменены | PASS |

Получил 3/3 PASS, .NET 8.0.31. Код трёх случаев сохранил внутри [workflow](../../.github/workflows/pp03-quality.yml).

## Автоматическая проверка PR

Подготовил [.github/workflows/pp03-quality.yml](../../.github/workflows/pp03-quality.yml) для C#/.NET 8. Запускаю workflow PP03 quality на pull_request и push в main. Job PP03 .NET checks собирает src/TaskTracker/TaskTracker.csproj в Release и проверяет контракт сервиса кодом внутри workflow. Зафиксировал SDK 8.0.425 и среду ubuntu-24.04. Выдал workflow только contents: read, сохранение учётных данных checkout отключил.

В журнале CI получил .NET Runtime 8.0.34, локально — 8.0.31. SDK в обоих случаях 8.0.425; контракт трёх случаев прошёл в обеих средах.

| Этап | SHA | Результат и ссылка |
|---|---|---|
| Основной PR №14 | d4fc8104dfa3e9d9582c9b4922edbee5493d0594 | [Успешная сборка и 3/3 проверки](https://github.com/kostaandreev486-create/TaskTracker/actions/runs/46634240671) |
| Учебная ошибка в PR №15 | 92c8b3a750ec2f2f0d28d777074fd76b95d7593c | [Ожидаемый отказ сборки](https://github.com/kostaandreev486-create/TaskTracker/actions/runs/46634332462) |
| Исправленный учебный пример | 1909d211b1624cc1293c05cdc63b631ffca8d0a4 | [Успешный повторный прогон](https://github.com/kostaandreev486-create/TaskTracker/actions/runs/46634609759) |
| Проверка внутри workflow | 72e1c4b466204713af629bd19086f656db3c0942 | [Успешный CI без отдельного файла теста](https://github.com/kostaandreev486-create/TaskTracker/actions/runs/46637026437) |

В practice/m11-ci-demo добавил отдельный M11CiDemo.cs с незакрытой скобкой. Шаг Build TaskTracker обнаружил CS1513: } expected; проверка валидатора не запускалась после ошибки сборки. Удалил только учебный файл и получил зелёный повтор с 3/3 PASS. Временный PR №15 закрыл без слияния; ошибочного файла в practice/m11 нет.

## Доступ и защита main

Использовал публичный учебный репозиторий [TaskTracker](https://github.com/kostaandreev486-create/TaskTracker). Проверил фактические роли:

| Учётная запись | Роль | Возможности |
|---|---|---|
| kostaandreev486-create | admin | Отправка рабочих веток, ревью, слияние PR; настройка доступа и правил |
| MelnikovAnton2004 | write | Отправка рабочих веток, ревью и слияние PR при выполнении правил |
| AlexandrAndreevichB | write | Отправка рабочих веток, ревью и слияние PR при выполнении правил |

Просмотр публичного репозитория доступен всем; права записи этим не предоставляются. После первого успешного CI применил к main классическое правило защиты через GitHub API. Проверил в ответе API:

- required_pull_request_reviews присутствует: изменения в main проходят через PR;
- required_status_checks.contexts содержит PP03 .NET checks;
- strict: true — ветка PR должна быть актуальна относительно main;
- enforce_admins.enabled: true — правила действуют и для администратора;
- allow_force_pushes.enabled и allow_deletions.enabled: false;
- required_approving_review_count: 0 — отдельное одобрение ревью не требуется.

Настройку проверяю в [Settings → Branches](https://github.com/kostaandreev486-create/TaskTracker/settings/branches) под учётной записью администратора или запросом GET /repos/kostaandreev486-create/TaskTracker/branches/main/protection. Применение правила сопоставляю с состоянием [PR №14](https://github.com/kostaandreev486-create/TaskTracker/pull/14). GitHub-контроль основной ветки и локальный pre-receive проверяю раздельно.

## Локальный серверный Git-хук

В Git Bash создал отдельные work и remote.git. Сначала отправил baseline в main, затем установил [pre-receive](pre-receive) в remote.git/hooks/pre-receive и назначил право исполнения. На принимающей стороне хук вывел путь /tmp/TaskTracker-M11-hook-CEbCHP4d/remote.git, что подтверждает выполнение в bare-репозитории, а не в отправителе.

| Проверка | Команда из work | Результат |
|---|---|---|
| Рабочая ветка | git push ../remote.git HEAD:refs/heads/practice/demo | Принята, код 0 |
| Прямое обновление main | git push ../remote.git HEAD:refs/heads/main | Отклонено: pre-receive hook declined, код 1 |

Сопоставил SHA:

```text
main до:       e2ecf3e0a4ede042d28fd1cfa883ae9f6865bbb2
probe:         1f1943aaa89d8ac2b235fcb213925973fd85f43d
main после:    e2ecf3e0a4ede042d28fd1cfa883ae9f6865bbb2
practice/demo: 1f1943aaa89d8ac2b235fcb213925973fd85f43d
```

Для повтора выполняю из корня проекта в Git Bash:

```bash
lab="$(mktemp -d)"
git init -b main "$lab/work"
git -C "$lab/work" config user.name "Андреев Константин Викторович"
git -C "$lab/work" config user.email "lab@example.test"
git -C "$lab/work" commit --allow-empty -m baseline
git init --bare -b main "$lab/remote.git"
git -C "$lab/work" push "$lab/remote.git" main
git -C "$lab/remote.git" rev-parse main
cp practice/m11/pre-receive "$lab/remote.git/hooks/pre-receive"
chmod +x "$lab/remote.git/hooks/pre-receive"
git -C "$lab/work" commit --allow-empty -m probe
git -C "$lab/work" push "$lab/remote.git" HEAD:refs/heads/practice/demo
echo $?
git -C "$lab/work" push "$lab/remote.git" HEAD:refs/heads/main
echo $?
git -C "$lab/remote.git" rev-parse main
git -C "$lab/remote.git" rev-parse practice/demo
```

Ожидаю код 0 у рабочей ветки и ненулевой код у main; main сохраняет исходный SHA. GitHub.com не исполняет этот файл из practice/m11: там действует настроенное правило ветки.

## Контроль основного PR

Для версии 8dbe2204d08b543a1b738eb39f617df6c10e4cb6 получил [успешный CI основного PR](https://github.com/kostaandreev486-create/TaskTracker/actions/runs/46635161856). Повторным чтением API подтвердил правило main, обязательный PP03 .NET checks и действие правила для администратора. PR №14 открыт из practice/m11 в main; ветка актуальна, GitHub показывает возможность слияния после выполнения условий. Обязательное одобрение ревью не включено.
