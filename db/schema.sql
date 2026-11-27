-- Схема учебной БД: платформа заявок на услуги для малого бизнеса.
DROP TABLE IF EXISTS service_requests CASCADE;
DROP TABLE IF EXISTS users CASCADE;
DROP TABLE IF EXISTS service_categories CASCADE;

CREATE TABLE service_categories (
    id   integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name text NOT NULL UNIQUE
);

CREATE TABLE users (
    id    integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    login text NOT NULL UNIQUE,
    name  text NOT NULL,
    role  text NOT NULL CHECK (role IN ('Customer', 'Manager', 'Executor'))
);

CREATE TABLE service_requests (
    id                 integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    number             text NOT NULL UNIQUE,
    title              text NOT NULL CHECK (char_length(title) BETWEEN 5 AND 80),
    description        text NOT NULL CHECK (char_length(description) BETWEEN 10 AND 500),
    category_id        integer NOT NULL REFERENCES service_categories (id),
    status             text NOT NULL DEFAULT 'New'
                       CONSTRAINT service_requests_status_check
                       CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled')),
    created_at         timestamptz NOT NULL DEFAULT now(),
    created_by_user_id integer NOT NULL REFERENCES users (id),
    assignee_user_id   integer REFERENCES users (id)
);

CREATE INDEX service_requests_status_idx ON service_requests (status);
CREATE INDEX service_requests_category_id_idx ON service_requests (category_id);
