-- Схема учебной БД: платформа заявок на услуги для малого бизнеса.
DROP TABLE IF EXISTS service_requests CASCADE;
DROP TABLE IF EXISTS users CASCADE;
DROP TABLE IF EXISTS service_categories CASCADE;

-- Справочник: категория услуги. Название хранится здесь один раз (3НФ).
CREATE TABLE service_categories (
    id   integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name varchar(100) NOT NULL UNIQUE
);

-- Пользователи: заказчик, менеджер платформы, исполнитель.
CREATE TABLE users (
    id    integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    login varchar(50) NOT NULL UNIQUE,
    name  varchar(100) NOT NULL,
    role  varchar(20) NOT NULL CHECK (role IN ('Customer', 'Manager', 'Executor'))
);

-- Главный объект: заявка на услугу.
CREATE TABLE service_requests (
    id                 integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    number             varchar(32) NOT NULL UNIQUE,
    title              varchar(80) NOT NULL CHECK (char_length(title) BETWEEN 5 AND 80),
    description        varchar(500) NOT NULL CHECK (char_length(description) BETWEEN 10 AND 500),
    category_id        integer NOT NULL REFERENCES service_categories (id),
    status             varchar(16) NOT NULL DEFAULT 'New'
                       CONSTRAINT service_requests_status_check
                       CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled')),
    created_at         timestamptz NOT NULL DEFAULT now(),
    created_by_user_id integer NOT NULL REFERENCES users (id),
    assignee_user_id   integer REFERENCES users (id)  -- NULL: исполнитель ещё не назначен
);

-- Индекс по статусу: ускоряет WHERE status = 'New' и GROUP BY status.
CREATE INDEX service_requests_status_idx ON service_requests (status);

-- Индекс по категории: ускоряет JOIN со справочником и фильтр по категории.
CREATE INDEX service_requests_category_id_idx ON service_requests (category_id);