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