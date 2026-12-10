//3
CREATE FUNCTION update_stock_trigger()
	RETURNS TRIGGER
	LANGUAGE PLPGSQL
AS $$
BEGIN
	UPDATE items
	SET stock = stock - NEW.quantity
	WHERE id = NEW.item_id;
	RETURN NEW;
END;
$$;

CREATE TRIGGER update_stock
AFTER INSERT on order_items
FOR EACH ROW
EXECUTE FUNCTION update_stock_trigger();






CREATE FUNCTION calculate_order_item_price()
	RETURNS TRIGGER
	LANGUAGE PLPGSQL
AS $$
BEGIN
	SELECT price * NEW.quantity
	INTO NEW.price
	FROM items
	WHERE id = NEW.item_id;
	RETURN NEW;
END;
$$;

CREATE TRIGGER calculate_price_trigger
BEFORE INSERT ON order_items
FOR EACH ROW
EXECUTE FUNCTION calculate_order_item_price();



//1
SELECT first_name,last_name,COUNT(order_items.quantity) AS item_count ,SUM(order_items.price) AS total_price FROM users
INNER JOIN orders
ON users.id = orders.user_id
INNER JOIN order_items 
ON orders.id = order_items.order_id
GROUP BY users.id
ORDER BY users.id;


//2
SELECT items.id,item_name,category,stock,items.price,SUM(quantity) AS total_sold FROM items
INNER JOIN order_items
ON items.id = order_items.item_id
GROUP BY items.id
ORDER BY SUM(quantity) DESC
LIMIT 5;


//4
CREATE OR REPLACE FUNCTION calculate_price(p_user_id INT)
RETURNS DECIMAL
LANGUAGE PLPGSQL
AS $$
DECLARE
    total DECIMAL;
BEGIN
    SELECT SUM(order_items.price)
    INTO total
    FROM users
    INNER JOIN orders
        ON users.id = orders.user_id
    INNER JOIN order_items
        ON orders.id = order_items.order_id
    WHERE users.id = p_user_id;

    RETURN COALESCE(total, 0);
END;
$$;





















	

