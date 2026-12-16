   # Курсовая по информационным системам

   - Студент: Валиуллина Сюмбель Шаукатовна
   - Группа: ТРИС-1-23
   - Тема: Разработка маркетплейса услуг для малого бизнеса
   - Стек: Vue 3 + ASP.NET Core + PostgreSQL 
   - Статус темы: на проверке


## Запуск клиента (Vue)

cd frontend
npm install
npm run dev

Открыть адрес, который покажет терминал (обычно http://localhost:5173).

## Запуск сервера (ASP.NET Core)

Нужен .NET SDK 8 или новее.

cd backend
dotnet restore
dotnet run

- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger
- Проверка живости: http://localhost:5000/health
- Сведения о приложении: http://localhost:5000/info
- Данные заявок пока в памяти, после перезапуска пропадут.
- /health проверяет только доступность процесса (liveness), а не создание заявки.
- Настоящее создание заявок появится в ЛР8.


## REST API заявок (ЛР8)

Базовый адрес: http://localhost:5000

| Метод и путь | Что делает | Успех |
|---|---|---|
| POST /api/requests | создать заявку | 201 |
| GET /api/requests | список заявок | 200 |
| GET /api/requests/{id} | одна заявка | 200 |
| PATCH /api/requests/{id}/assignee | назначить исполнителя | 200 |
| PATCH /api/requests/{id}/status | изменить статус | 200 |

Отказы: 400 (поля не прошли проверку), 404 (нет такого id), 409 (нарушено правило процесса).

Данные пока хранятся в памяти: после перезапуска сервера они пропадают. База появится в ЛР9.

Коллекция запросов: docs/api-collection/requests.postman_collection.json


## База данных (PostgreSQL, ЛР9)

Файлы в папке db: schema.sql (схема), seed.sql (учебные данные), queries.sql (запросы).

*Внимание: так как порт 5432 был занят, Postgres.app запущен на порту 5433. Поэтому во всех командах используется флаг `-p 5433`.*

createdb -p 5433 course_requests
psql -p 5433 -d course_requests -f db/schema.sql
psql -p 5433 -d course_requests -f db/seed.sql
psql -p 5433 -d course_requests -f db/queries.sql

Схему можно запускать повторно: schema.sql сам удаляет свои таблицы.
Пароли и дампы с локальными пользователями в репозиторий не кладутся.

## Авторизация и роли (ЛР11)

Для авторизации используется JWT Bearer.

Пароли обрабатываются через ASP.NET Identity PasswordHasher и хранятся в PostgreSQL в виде хэшей.

### Учебные пользователи

| Логин | Роль | Учебный пароль |
|---|---|---|
| customer1 | Customer | Passw0rd! |
| manager1 | Manager | Passw0rd! |
| executor1 | Executor | Passw0rd! |
| executor2 | Executor | Passw0rd! |

### Запуск Backend

Из папки `backend`:

```bash
dotnet restore
dotnet run
```

### Запуск Frontend

Из папки `frontend`:

```bash
npm install
npm run dev
```

### Вход

Авторизация выполняется через `POST /api/auth/login`.

Для защищённых API-запросов передаётся заголовок:

```http
Authorization: Bearer <token>
```

Матрица ролей: `docs/role-matrix.md`

Отчёт: `docs/reports/lab-11.md`

## Сквозная сборка (ЛР12)

Стенд: Vue на 5173, ASP.NET Core на 5000, PostgreSQL на 5433 (база `course_requests`).

Данные хранятся в PostgreSQL — после перезапуска API заявки сохраняются.

Сценарий проверки: Customer создаёт → Manager назначает исполнителя → Executor переводит в InProgress. Один и тот же ID виден в UI, Network и SQL.

- Приёмочная проверка: `docs/acceptance-check.md`
- Известные дефекты: `docs/known-defects.md`
- Отчёт: `docs/reports/lab-12.md`