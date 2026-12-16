# Отчёт ЛР12

## Цель
Собрать сквозной стенд: Vue на 5173, ASP.NET Core API на 5000, PostgreSQL на 5433. Проверить один ID в UI, Network и SQL, сохранение после рестарта API.

## Стенд

- Frontend: http://localhost:5173 (Vite, Vue 3)
- Backend: http://localhost:5000 (ASP.NET Core, EF Core)
- PostgreSQL: localhost:5433, база `course_requests`

## Что сделано

1. Проверено подключение backend к PostgreSQL 19 (порт 5433, база `course_requests`).
2. Frontend запущен на порту 5173, mock отключён (запросы идут на реальный API).
3. CORS настроен на `http://localhost:5173`.
4. Исправлены дефекты (см. `docs/known-defects.md`):
   - ID исполнителей в списке (2 и 3 вместо 3 и 4);
   - сохранение роли в сессии;
   - добавлена колонка ID в таблицу;
   - CORS оставлен только для 5173.
5. Пройден сквозной сценарий на одном ID (5): Customer создаёт → Manager назначает → Executor переводит в InProgress.
6. Проверено сохранение после рестарта API.

## Сквозной сценарий (ID 5)

| Шаг | Действие | Результат |
|---|---|---|
| 1 | Customer создаёт заявку «Сквозная сборка ЛР12» | POST 201, id = 5, number = ЗЯВ-0005 |
| 2 | Manager назначает исполнителя Иванова (ID 2) | PATCH 200, assignee_user_id = 2 |
| 3 | Executor переводит в InProgress | PATCH 200, status = InProgress |
| 4 | Проверка в PostgreSQL | Id 5, status InProgress, assignee 2, created_by 4 |
| 5 | Рестарт API (Ctrl+C → dotnet run) | Заявка осталась, статус InProgress |

## Три доказательства одного ID

- **UI:** колонка ID — 5 (ЗЯВ-0005, InProgress).
- **Network:** POST 201 Created; PATCH 200 OK.
- **SQL:** `SELECT ... WHERE "Id" = 5;` → `5 | ЗЯВ-0005 | Сквозная сборка ЛР12 | InProgress | 2 | 4`.

## Безопасность

- POST без токена → 401 Unauthorized.
- Чужой исполнитель (executor2) запрашивает заявку 5 → 403 Forbidden.

## Скриншоты

1. lab12-ui-list.png — список заявок с ID 5, InProgress.
2. lab12-sql-id5.png — SQL-запрос по ID 5.
3. lab12-swagger.png — Swagger.
4. lab12-network-post.png — POST 201 Created.
5. lab12-network-patch.png — PATCH 200 OK.
6. lab12-401.png — 401 Unauthorized (гость).
7. lab12-403.png — 403 Forbidden (чужой исполнитель).

## Вывод

Стенд работает: создание, назначение и перевод в InProgress проходят через UI и сохраняются в PostgreSQL. Один и тот же ID виден в интерфейсе, запросе и базе. После рестарта API данные сохраняются. Проверки 401 и 403 подтверждают разграничение доступа.