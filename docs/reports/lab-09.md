# Отчёт ЛР9

## Схема

Три таблицы: service_categories (справочник), users, service_requests (главный объект).
Связи: service_requests.category_id → service_categories.id, created_by_user_id и assignee_user_id → users.id.
assignee_user_id допускает NULL: у новой заявки исполнителя нет.
Статусы ограничены CHECK: New, InProgress, Closed, Cancelled.
Индексы: по status и по category_id.

## Результаты запросов

| Запрос | Что показывает |
|---|---|
| Фильтр и сортировка | заявки New, сначала новые |
| JOIN | название категории рядом с заявкой |
| GROUP BY | количество заявок по четырём статусам |

### Скриншот выполнения запросов
![Результаты запросов](lab9-queries.png)

## Проверка CHECK

Вставка со статусом Done отклонена: violates check constraint "service_requests_status_check".

### Скриншот ошибки CHECK
![Ошибка CHECK](lab9-check-error.png)

## Пересоздание схемы

Скрипты успешно запущены повторно. schema.sql начинается с DROP TABLE IF EXISTS ... CASCADE и запускается повторно без ошибок.

### Скриншот повторного запуска
![Пересоздание схемы](lab9-recreate.png)

## Данные после перезапуска

После остановки и запуска PostgreSQL в таблице service_requests по-прежнему 6 строк.

### Скриншот проверки после перезапуска
![Данные после перезапуска](lab9-restart.png)