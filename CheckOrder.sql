-- Read-only examples. Select GalabTeam7Course in SSMS before running.
DECLARE @orderId INT;
SELECT @orderId = MAX(id) FROM Orders;

-- Lecture 04. Select order contents by joining matching IDs.
SELECT o.id, o.status, o.due, m.name AS Meal, l.qty, l.price
FROM Orders o
JOIN OrderItem l ON l.ord = o.id
JOIN MenuItem m ON m.id = l.item
WHERE o.id = @orderId;

-- Lecture 07. Group movements by ingredient.
SELECT i.name AS Ingredient, SUM(t.delta) AS NetChange
FROM InventoryTransaction t
JOIN Ingredient i ON i.id = t.ingredient
WHERE t.ord = @orderId
GROUP BY i.name;

-- Lecture 04. Use a comparison in a WHERE clause.
SELECT name, stock, minimum
FROM Ingredient
WHERE stock <= minimum
ORDER BY stock;
