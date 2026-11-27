-- 1. Фильтр и сортировка
SELECT number, title, status, created_at
FROM service_requests
WHERE status = 'New'
ORDER BY created_at DESC;

-- 2. JOIN
SELECT r.number, r.title, c.name AS category_name, r.status
FROM service_requests AS r
JOIN service_categories AS c ON c.id = r.category_id
ORDER BY r.created_at DESC;

-- 3. GROUP BY
SELECT status, COUNT(*) AS count
FROM service_requests
GROUP BY status
ORDER BY status;

-- 4. LEFT JOIN
SELECT r.number, r.status, u.name AS assignee_name
FROM service_requests AS r
LEFT JOIN users AS u ON u.id = r.assignee_user_id
ORDER BY r.number;
