CREATE TYPE category AS ENUM(
	'Electronics',
	'Periphery',
	'Software',
	'Other'
);


CREATE TYPE order_status AS ENUM(
	'processing',
	'sent',
	'delivered',
	'cancelled'
);


CREATE TABLE users(
	id SERIAL PRIMARY KEY,
	first_name VARCHAR(50) NOT NULL,
	last_name VARCHAR(50) NOT NULL,
	email VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE items(
	id SERIAL PRIMARY KEY,
	item_name VARCHAR(50) NOT NULL UNIQUE,
	category category NOT NULL,
	stock INT NOT NULL CHECK(stock >= 0),
	price DECIMAL(10,2) NOT NULL CHECK(price > 0)
	
);


CREATE TABLE orders(
	id SERIAL PRIMARY KEY,
	created_at DATE NOT NULL,
	status order_status NOT NULL,
	user_id INT NOT NULL,

	FOREIGN KEY(user_id) REFERENCES users(id)
);


CREATE TABLE order_items(
	id SERIAL PRIMARY KEY,

	quantity INT NOT NULL CHECK(quantity > 0),
	price DECIMAL(10,2) NOT NULL CHECK(price > 0),
	
	item_id INT NOT NULL,
	order_id INT NOT NULL,

	FOREIGN KEY(item_id) REFERENCES items(id),
	FOREIGN KEY(order_id) REFERENCES orders(id),
	
	UNIQUE(item_id, order_id)
	
);






