# Отчёт ЛР10

## Цель
Подключить Entity Framework Core к PostgreSQL и перевести хранение заявок с памяти на базу данных.

## Что сделано
- Установлены пакеты `Microsoft.EntityFrameworkCore.Design`, `Npgsql.EntityFrameworkCore.PostgreSQL` и инструмент `dotnet-ef`.
- Создан `AppDbContext` и настроена строка подключения в `appsettings.json` (порт 5433, база `course_requests`).
- Создана и применена миграция `InitialCreate`.
- Сервис `RequestService` переведён на работу с `AppDbContext`.

## Рестарт-тест
1. Создана заявка через POST (получен `id: 1`).
2. Сервер остановлен (Ctrl+C) и запущен заново.
3. Заявка запрошена через GET по `id: 1` — данные сохранились.

### Скриншоты
![Создание заявки](lab10-post.png)
![Получение заявки после перезапуска](lab10-get-after-restart.png)