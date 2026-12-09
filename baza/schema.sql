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
	last_name VARCHAR(50) NOT NULL
	email VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE items(
	id SERIAL PRIMARY KEY,
	item_name VARCHAR(50) NOT NULL UNIQUE,
	category category NOT NULL,
	stock INT NOT NULL CHECK(stock >= 0),
	price DECIMAL(10,2) NOT NULL CHECK(price >= 0)
	
);





