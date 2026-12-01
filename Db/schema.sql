-- Чистая схема (3НФ)
DROP TABLE IF EXISTS order_items, orders, stock_items, products, subcategories, categories, users, roles, sizes CASCADE;

CREATE TABLE roles (
    id   SERIAL PRIMARY KEY,
    name VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE users (
    id         SERIAL PRIMARY KEY,
    last_name  VARCHAR(100) NOT NULL,
    first_name VARCHAR(100) NOT NULL,
    middle_name VARCHAR(100),
    login      VARCHAR(50) NOT NULL UNIQUE,
    role_id    INT NOT NULL REFERENCES roles(id)
);

CREATE TABLE categories (
    id   SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE subcategories (
    id          SERIAL PRIMARY KEY,
    category_id INT NOT NULL REFERENCES categories(id),
    name        VARCHAR(100) NOT NULL,
    UNIQUE (category_id, name)
);

CREATE TABLE products (
    id             SERIAL PRIMARY KEY,
    subcategory_id INT NOT NULL REFERENCES subcategories(id),
    name           VARCHAR(200) NOT NULL,
    production     VARCHAR(150),
    image          VARCHAR(200),
    description    TEXT,
    composition    TEXT,
    price          NUMERIC(12,2) NOT NULL CHECK (price >= 0),
    UNIQUE (name, production)
);

CREATE TABLE sizes (
    id   SERIAL PRIMARY KEY,
    value NUMERIC(4,1) NOT NULL UNIQUE CHECK (value > 0)
);

CREATE TABLE stock_items (
    id         SERIAL PRIMARY KEY,
    product_id INT NOT NULL REFERENCES products(id) ON DELETE CASCADE,
    size_id    INT NOT NULL REFERENCES sizes(id),
    quantity   INT NOT NULL CHECK (quantity >= 0),
    UNIQUE (product_id, size_id)
);

CREATE TABLE orders (
    id         SERIAL PRIMARY KEY,
    order_date TIMESTAMP NOT NULL DEFAULT now(),
    user_id    INT NOT NULL REFERENCES users(id)
);

CREATE TABLE order_items (
    id         SERIAL PRIMARY KEY,
    order_id   INT NOT NULL REFERENCES orders(id) ON DELETE CASCADE,
    product_id INT NOT NULL REFERENCES products(id),
    size_id    INT NOT NULL REFERENCES sizes(id),
    quantity   INT NOT NULL CHECK (quantity > 0),
    unit_price NUMERIC(12,2) NOT NULL CHECK (unit_price >= 0)
);