# Выделить проверку задачи и уточнить имя локальной переменной

Опубликовал изменения в [PR №11](https://github.com/kostaandreev486-create/TaskTracker/pull/11): practice/m09 → main. PR слит в main и закрыт. В качестве базы использовал версию М08 bc9060df7cba9130b8ade486c4e0f950cdfa7acc.

В AddTask переименовал локальную переменную task в createdTask в трёх местах; из TaskService.Add выделил private static ValidateTask(TaskItem task). Сохранил порядок проверок и побочных эффектов, исключения, сообщения и формат JSON.

База: bc9060df7cba9130b8ade486c4e0f950cdfa7acc. Коммиты кода: 7ee7e41, 84e1198. Ограничение Restricted Mode в VS Code и выполненный ручной вариант описал в metrics.md; Extract Method и preview выполнил в Visual Studio.

Проверил сборку .csproj SDK 8.0.425 и dotnet format с правилами М04; обе проверки успешны. Повторил все 12 случаев М08 до и после на одинаковых начальных данных. Сравнил поля и состояния JSON, ключевые сообщения и коды завершения. Add: CCN 4→2, NLOC 16→9; новый ValidateTask: CCN 3, NLOC 11.

Материалы: practice/m08/algorithm.md, practice/m09/metrics.md, metrics-raw.md, regression.md, formatting.md, regression-evidence.zip, screenshots.zip и отчёт Word. В C10 повторно подтвердил существующую необработанную ошибку сохранения и описал её в [задаче №10](https://github.com/kostaandreev486-create/TaskTracker/issues/10). Исправление этой ошибки в изменения М09 не включал.

В самопроверке отдельно проверил область трёх переименований, контракт ValidateTask, порядок до присвоения ID/CreatedAt и ветви C03/C04/C11.
