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
$$

CREATE TRIGGER update_stock
AFTER INSERT on order_items
FOR EACH ROW
EXECUTE FUNCTION update_stock_trigger();







	

