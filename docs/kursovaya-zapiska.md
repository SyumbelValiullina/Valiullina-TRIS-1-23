# Курсовая записка

**Студент:** Валиуллина Сюмбель Шаукатовна  
**Группа:** ТРИС-1-23  
**Тема:** Разработка маркетплейса услуг для малого бизнеса  
**Стек:** Vue 3 + ASP.NET Core + PostgreSQL

## 1. Введение

Цель проекта — разработать веб-платформу, где заказчики (малый бизнес) создают заявки на услуги, менеджер платформы назначает исполнителей, а исполнители выполняют заявки и меняют их статус.

## 2. Архитектура

- **Frontend:** Vue 3 (Vite), порт 5173. Страницы: вход, список заявок, создание заявки.
- **Backend:** ASP.NET Core (порт 5000), EF Core, JWT-авторизация, роли Customer / Manager / Executor.
- **База данных:** PostgreSQL (порт 5433, база `course_requests`), таблицы `users`, `service_requests`, `__EFMigrationsHistory`.
- **Миграции:** `InitialCreate`, `AddAuthenticationAndOwnership`.

Связи:
- `service_requests.category_id` → категория (в текущей модели хранится числом).
- `service_requests.created_by_user_id` → `users.Id` (заказчик).
- `service_requests.assignee_user_id` → `users.Id` (исполнитель, может быть NULL).

## 3. Роли и права

- **Customer** — создаёт заявки, видит только свои.
- **Manager** — видит все заявки, назначает исполнителя.
- **Executor** — видит только назначенные ему заявки, меняет статус своей заявки (New → InProgress → Closed/Cancelled).
- **Гость** — не имеет доступа (401).

Матрица ролей: `docs/role-matrix.md`.

## 4. Основной сценарий

1. Customer входит, создаёт заявку (POST /api/requests → 201).
2. Manager входит, назначает исполнителя (PATCH /api/requests/{id}/assignee → 200).
3. Executor входит, переводит заявку в InProgress (PATCH /api/requests/{id}/status → 200).
4. Тот же ID виден в UI, Network и PostgreSQL.
5. После рестарта API заявка сохраняется.

## 5. Безопасность

- JWT Bearer, пароли — хэши ASP.NET Identity PasswordHasher.
- Секреты (`Jwt:Key`, `DemoUsers:Password`) — в .NET User Secrets, не в Git.
- 401 без входа, 403 при нарушении прав.
- Защита от XSS: Vue-интерполяция `{{ }}` без `v-html`.

## 6. Тестирование

- Приёмочная проверка: `docs/acceptance-check.md`.
- Известные дефекты и исправления: `docs/known-defects.md`.
- Отчёты: `docs/reports/lab-08.md` … `lab-13.md`.

## 7. Ограничения

- PostgreSQL на порту 5433 (5432 занят другим сервером).
- Нет отдельного справочника категорий в актуальной модели EF (категория хранится числом).
- Демо укладывается в 7 минут (план — в `docs/predefense-check.md`).

## 8. Заключение

Стенд разворачивается по README, три критерия (создание, назначение, InProgress) проходят на одном ID, безопасность и сохранность подтверждены. Проект готов к предзащите.