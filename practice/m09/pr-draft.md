# Выделить проверку задачи и уточнить имя локальной переменной

Опубликован [PR №11](https://github.com/kostaandreev486-create/TaskTracker/pull/11): practice/m09 → main. База main обновлена до одобренной версии М08 bc9060df7cba9130b8ade486c4e0f950cdfa7acc. По решению автора PR передан на слияние без ожидания входящего ревью.

Сценарий создания задачи содержит локальное имя task и смешивает проверки аргумента с присвоением ID и добавлением в список. В AddTask имя заменено на createdTask в трёх местах; из TaskService.Add выделен private static ValidateTask(TaskItem task). Сохранены порядок проверок и побочных эффектов, исключения, сообщения и формат JSON.

База: bc9060df7cba9130b8ade486c4e0f950cdfa7acc. Коммиты кода: 7ee7e41, 84e1198. Ограничение Restricted Mode в VS Code и фактически выполненный ручной вариант описаны в metrics.md; Extract Method и preview выполнены в Visual Studio.

Проверка: сборка .csproj SDK 8.0.425 и dotnet format с правилами М04 успешны; все 12 случаев М08 повторены до/после на одинаковых начальных данных. Сравнены поля и состояния JSON, ключевые сообщения и коды завершения. Add: CCN 4→2, NLOC 16→9; новый ValidateTask: CCN 3, NLOC 11.

Материалы: practice/m08/algorithm.md, practice/m09/metrics.md, metrics-raw.md, regression.md, review.md, formatting.md, regression-evidence.zip, screenshots.zip и отчёт Word. C10 по-прежнему подтверждает существующую необработанную ошибку сохранения; отдельное описание для Issue находится в issue-draft.md.

Для ревью: проверить область трёх переименований, контракт ValidateTask, порядок до присвоения ID/CreatedAt и ветви C03/C04/C11. Входящее ревью и ответы фиксируются после фактического обсуждения. Слияние по решению автора не подтверждает получение внешнего ревью.
