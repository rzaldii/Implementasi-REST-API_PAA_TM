-- =========================
-- ENUM TYPES
-- =========================
CREATE TYPE user_role AS ENUM ('admin', 'user');
CREATE TYPE order_status AS ENUM ('pending', 'paid', 'cancelled');

-- =========================
-- USERS
-- =========================
CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    email VARCHAR(100) UNIQUE NOT NULL,
    password VARCHAR(255) NOT NULL,
    role user_role DEFAULT 'user',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL
);

CREATE INDEX idx_users_email ON users(email);

-- =========================
-- EVENTS
-- =========================
CREATE TABLE events (
    id SERIAL PRIMARY KEY,
    title VARCHAR(150) NOT NULL,
    description TEXT,
    date TIMESTAMP NOT NULL,
    location VARCHAR(150),
    created_by INT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT fk_events_user
    FOREIGN KEY (created_by) REFERENCES users(id)
);

CREATE INDEX idx_events_created_by ON events(created_by);

-- =========================
-- TICKETS
-- =========================
CREATE TABLE tickets (
    id SERIAL PRIMARY KEY,
    event_id INT,
    name VARCHAR(100),
    price DECIMAL(10,2),
    quota INT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT fk_tickets_event
    FOREIGN KEY (event_id) REFERENCES events(id)
);

CREATE INDEX idx_tickets_event_id ON tickets(event_id);

-- =========================
-- ORDERS
-- =========================
CREATE TABLE orders (
    id SERIAL PRIMARY KEY,
    user_id INT,
    total_price DECIMAL(10,2),
    status order_status DEFAULT 'pending',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT fk_orders_user
    FOREIGN KEY (user_id) REFERENCES users(id)
);

CREATE INDEX idx_orders_user_id ON orders(user_id);

-- =========================
-- ORDER DETAILS
-- =========================
CREATE TABLE order_details (
    id SERIAL PRIMARY KEY,
    order_id INT,
    ticket_id INT,
    quantity INT,
    price DECIMAL(10,2),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT fk_order_details_order
    FOREIGN KEY (order_id) REFERENCES orders(id),
    CONSTRAINT fk_order_details_ticket
    FOREIGN KEY (ticket_id) REFERENCES tickets(id)
);

CREATE INDEX idx_order_details_order_id ON order_details(order_id);
CREATE INDEX idx_order_details_ticket_id ON order_details(ticket_id);

-- =========================
-- SAMPLE DATA
-- =========================

-- USERS
INSERT INTO users (name, email, password, role) VALUES
('Admin', 'admin@gmail.com', 'admin123', 'admin'),
('Nopal', 'nopal@gmail.com', 'nopal123', 'user'),
('Rijal', 'rijal@gmail.com', 'rijal123', 'user'),
('Rohman', 'rohman@gmail.com', 'rohman123', 'user'),
('Iqbal', 'iqbal@gmail.com', 'iqbal123', 'user');

-- EVENTS
INSERT INTO events (title, description, date, location, created_by) VALUES
('Tech Conference 2026', 'Konferensi teknologi terbesar', '2026-06-10 09:00:00', 'Jakarta', 1),
('Music Festival', 'Festival musik tahunan', '2026-07-15 18:00:00', 'Bandung', 1),
('Startup Meetup', 'Networking startup', '2026-05-20 13:00:00', 'Surabaya', 2),
('Workshop AI', 'Belajar AI dasar', '2026-08-01 10:00:00', 'Yogyakarta', 2),
('Gaming Expo', 'Pameran game terbaru', '2026-09-12 11:00:00', 'Bali', 1);

-- TICKETS
INSERT INTO tickets (event_id, name, price, quota) VALUES
(1, 'VIP', 500000, 50),
(1, 'Regular', 200000, 200),
(2, 'Festival Pass', 300000, 150),
(3, 'General', 100000, 100),
(4, 'Workshop Seat', 250000, 80);

-- ORDERS
INSERT INTO orders (user_id, total_price, status) VALUES
(2, 500000, 'paid'),
(3, 200000, 'pending'),
(4, 300000, 'paid'),
(5, 100000, 'cancelled'),
(2, 250000, 'paid');

-- ORDER DETAILS
INSERT INTO order_details (order_id, ticket_id, quantity, price) VALUES
(1, 1, 1, 500000),
(2, 2, 1, 200000),
(3, 3, 1, 300000),
(4, 4, 1, 100000),
(5, 5, 1, 250000);

select * from users