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
);








