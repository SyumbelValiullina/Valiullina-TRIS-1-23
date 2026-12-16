# Приёмочная проверка ЛР12

## Стенд

- Vue: http://localhost:5173
- API: http://localhost:5000
- PostgreSQL: localhost:5433, база `course_requests`

## Сквозной сценарий на одном ID

| Шаг | Действие | Результат |
|---|---|---|
| 1 | Customer создаёт заявку через UI | POST /api/requests → 201 Created |
| 2 | Manager назначает исполнителя | PATCH /api/requests/5/assignee → 200 OK |
| 3 | Executor переводит в InProgress | PATCH /api/requests/5/status → 200 OK |
| 4 | Проверка в PostgreSQL | Id = 5, status = InProgress, assignee_user_id = 2 |
| 5 | Рестарт API (Ctrl+C → dotnet run) | Заявка сохранилась, статус InProgress |

## Три доказательства одного ID

- **UI:** колонка ID в списке заявок (ЗЯВ-0005, ID 5 — InProgress).
- **Network:** POST 201 (создание), PATCH 200 (назначение, статус).
- **SQL:** `SELECT "Id", number, title, status, assignee_user_id, created_by_user_id FROM service_requests WHERE "Id" = 5;` → `5 | ЗЯВ-0005 | Сквозная сборка ЛР12 | InProgress | 2 | 4`.

## Безопасность

- POST без токена → 401 Unauthorized.
- Чужой исполнитель (executor2) запрашивает заявку 5 → 403 Forbidden.

## Сохранность после рестарта

После остановки и повторного запуска API (`dotnet run`) заявка с ID 5 осталась в списке со статусом InProgress.

## Скриншоты

![Список заявок с ID 5](reports/lab12-ui-list.png)
![SQL по ID 5](reports/lab12-sql-id5.png)
![Swagger](reports/lab12-swagger.png)
![Network POST 201](reports/lab12-network-post.png)
![Network PATCH 200](reports/lab12-network-patch.png)
![401 Unauthorized](reports/lab12-401.png)
![403 Forbidden](reports/lab12-403.png)