# Итоги практики ПП.03 по TaskTracker

Собрал результаты М01–М13. Материалы М01–М12 включены в main на базе 3cb674cc24723b76b80ada57028db11cd9996129. М13 подготовил 06.12.2026 в practice/m13 и опубликовал в [PR №19](https://github.com/kostaandreev486-create/TaskTracker/pull/19). Оценку и факт защиты практики здесь не фиксирую.

| Модуль | Полученный результат | Доказательство | PR или подтверждение истории |
|---|---|---|---|
| М01 | Исследовал репозиторий, описал стек, структуру и историю проекта | [паспорт](../m01/passport.md), [отчёт](../m01/ISPO332_Andreev_M01.docx) | Отдельный PR не найден; [коммит 5ddcf90](https://github.com/kostaandreev486-create/TaskTracker/commit/5ddcf901491b81e9eb4d6e56045db30ab3c8630b) |
| М02 | Построил DFD, проследил создание и поиск задачи, составил реестр ввода | [трассировки](../m02/trace.md), [отчёт](../m02/ISPO332_Andreev_M02.docx) | Отдельный PR не найден; [коммит 2ddb67a](https://github.com/kostaandreev486-create/TaskTracker/commit/2ddb67a3a068e315a99cca8cd2bd8f74fe65102d) |
| М03 | Измерил характеристики и выполнил рефакторинг в двух IDE | [метрики](../m03/metrics.md), [отчёт](../m03/ISPO332_Andreev_M03.docx) | Отдельный PR не найден; [коммит 20bf73d](https://github.com/kostaandreev486-create/TaskTracker/commit/20bf73dfb7d9ebb5cab79d26498b41d23a54a8bf) |
| М04 | Сохранил общие правила и экспорты IDE, проверил чистое окружение | [проверка настроек](../m04/checks.md), [отчёт](../m04/ISPO332_Andreev_M04.docx) | Отдельный PR не найден; [коммит 26d0b39](https://github.com/kostaandreev486-create/TaskTracker/commit/26d0b39b9381279014a51aef70b160b148dc0b08) |
| М05 | Сравнил три офисных пакета на DOCX, CSV и XLSX | [сравнение](../m05/comparison.md), [отчёт](../m05/ISPO332_Andreev_M05.docx) | Отдельный PR не найден; [коммит bde82b9](https://github.com/kostaandreev486-create/TaskTracker/commit/bde82b9bb9c9f82b13a7464e0a32cd044445b640) |
| М06 | Сравнил три браузера; веб-сценарии TaskTracker отметил как неприменимые | [матрица и замеры](../m06/compat-matrix.md), [отчёт](../m06/ISPO332_Andreev_M06.docx) | Отдельный PR не найден; [коммит ac989bb](https://github.com/kostaandreev486-create/TaskTracker/commit/ac989bbd89127fe9ce2551e990fdec286bbe7cb7) |
| М07 | Подготовил видео сценария, сравнил форматы и проигрыватели | [видео и стандарт](../m07/video-standard.md), [отчёт](../m07/ISPO332_Andreev_M07.docx) | Отдельный PR не найден; [коммит ea89d9b](https://github.com/kostaandreev486-create/TaskTracker/commit/ea89d9b7bf956e4aed66cfc633c96f3aed47c317) |
| М08 | Восстановил алгоритм создания задачи, построил модели и проверил 12 случаев | [алгоритм и схемы](../m08/algorithm.md), [отчёт](../m08/ISPO332_Andreev_M08.docx) | Отдельный PR не найден; [коммит 05a1baa](https://github.com/kostaandreev486-create/TaskTracker/commit/05a1baaad9172f40a21eb319b6a4b8c77c9c1aa9) |
| М09 | Выполнил рефакторинг ValidateTask и сопоставил регрессию до и после | [метрики и ревью](../m09/metrics.md), [отчёт](../m09/ISPO332_Andreev_M09.docx) | [PR №12](https://github.com/kostaandreev486-create/TaskTracker/pull/12) |
| М10 | Исправил сохранение, снизил выделения сводки на 33,22% и защитил CSV | [правки и проверки](../m10/fix-log.md), [отчёт](../m10/ISPO332_Andreev_M10.docx) | [PR №13](https://github.com/kostaandreev486-create/TaskTracker/pull/13) |
| М11 | Настроил CI, защиту main и проверил серверный Git-хук | [контракт и CI](../m11/ci.md), [отчёт](../m11/ISPO332_Andreev_M11.docx) | [PR №14](https://github.com/kostaandreev486-create/TaskTracker/pull/14); [дополнение №16](https://github.com/kostaandreev486-create/TaskTracker/pull/16) |
| М12 | Провёл инспекцию с независимым участником; I01 перенёс в Issue №18 | [журнал инспекции](../m12/defects.md), [отчёт](../m12/ISPO332_Andreev_M12.docx) | [PR №17](https://github.com/kostaandreev486-create/TaskTracker/pull/17) |
| М13 | Проверил правило Title и индексированный код; подготовил итоговый комплект | [локальный хук](hook-check.md), [отчёт](../m13/ISPO332_Andreev_M13.docx) | [PR №19](https://github.com/kostaandreev486-create/TaskTracker/pull/19) |

## Цепочка выбранного сценария

Для демонстрации выбрал создание задачи. В [М08](../m08/algorithm.md) восстановил порядок ввода, проверки, добавления и записи; [12 исходных случаев](../m08/characterization.md) сохранили поведение той версии, включая отказ записи C10. В [М09](../m09/metrics.md) выделил ValidateTask и проверил сохранение поведения. В [М10](../m10/fix-log.md) перенёс запись перед подтверждением, обработал отказ и повторно проверил C10 и E01. В [М11](../m11/ci.md) закрепил контракт валидатора в независимом CI. В [М12](../m12/defects.md) получил заключение инспектора и перенёс отдельный дефект I01 в [Issue №18](https://github.com/kostaandreev486-create/TaskTracker/issues/18). В М13 проверил [четыре значения Title](client-validation.md) и [отклонение коммита с ошибкой в индексе](hook-check.md).

## Итоговая проверка файлов

Запустил штатный tools/check_practice.py без --module: М13 готов по файловой проверке, общий результат — 9 из 13. Скрипт проверяет имена файлов и количество коммитов; приёмку руководителем этим не подтверждаю. Для М02 HAR неприменим к консоли: сохранил scenario1-storage.json. В М04 результаты проверки содержатся в checks.md, отдельного README.md нет. В М06 Lighthouse проекта неприменим, а снимки находятся в screenshots.zip. В М09 отдельного review.md нет: результаты и ссылка на независимое участие находятся в материалах и PR №12. Эти четыре расхождения с фиксированными именами скрипта указываю явно. После слияния М13 повторю общую проверку и обновлю статус в practice/README.md.

## Демонстрация и документы

Подготовил следующий порядок показа: сводка → схема М08 → изменения М09–М10 → результаты C10/E01 и CI М11 → решение I01 в М12 → проверка Title и отклонённый учебный коммит М13. Для безопасного показа запускаю приложение в отдельном каталоге с учебными задачами. Отдельно заполнил свою часть индивидуального задания и дневника по бланку ПП03. Подписи, оценки, передачу руководителю и защиту оставляю фактическими действиями при сдаче.
