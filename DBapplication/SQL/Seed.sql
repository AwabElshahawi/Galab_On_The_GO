-- Run once on the new, empty database after Schema.sql.

-- The cafeteria menu is sample data. Replace prices and recipes through the app.



INSERT INTO [Role] (name) VALUES ('Admin'), ('Customer'), ('Kitchen'), ('Cashier');

INSERT INTO Supplier (name, contact) VALUES (N'Campus food supplier', N'Demo supplier');

INSERT INTO Category (name) VALUES
    (N'Hot Sandwiches'),
    (N'Burgers'),
    (N'Wraps & Crepes'),
    (N'Breakfast'),
    (N'Pizza'),
    (N'Rizo & Pasta'),
    (N'Hot Drinks'),
    (N'Cold Drinks'),
    (N'Sides & Extras'),
    (N'Combos'),
    (N'Sweets'),
    (N'Egyptian Meals');

DECLARE @categoryId INT;

SELECT @categoryId = id FROM Category WHERE name = N'Hot Sandwiches';
INSERT INTO MenuItem (category, name, description, price) VALUES
    (@categoryId, N'Alexandrian Liver', N'Kebda with garlic and peppers', 40),
    (@categoryId, N'Oriental Sausage', N'Sogo2 with onions and peppers', 45),
    (@categoryId, N'Chicken Zinger', N'Crispy chicken, lettuce and mayo', 65),
    (@categoryId, N'Chicken Ranch', N'Grilled chicken with ranch dressing', 70),
    (@categoryId, N'Chicken Pane', N'Breaded chicken with lettuce', 55),
    (@categoryId, N'Chicken Fajita', N'Chicken strips with peppers and onions', 75),
    (@categoryId, N'Chicken Shawarma', N'Chicken, garlic sauce and pickles', 75),
    (@categoryId, N'Beef Shawarma', N'Thinly sliced beef and tahini', 85),
    (@categoryId, N'Grilled Kofta', N'Chargrilled kofta in baladi bread', 65),
    (@categoryId, N'Hawawshi', N'Baladi bread filled with spiced minced beef', 45),
    (@categoryId, N'Hot Dog', N'Beef frankfurter in a soft roll', 45),
    (@categoryId, N'Shish Tawook', N'Marinated grilled chicken and garlic', 75);

SELECT @categoryId = id FROM Category WHERE name = N'Burgers';
INSERT INTO MenuItem (category, name, description, price) VALUES
    (@categoryId, N'Classic Beef Burger', N'Beef patty, lettuce and tomato', 65),
    (@categoryId, N'Cheese Burger', N'Beef patty with melted cheddar', 75),
    (@categoryId, N'Double Beef Burger', N'Two beef patties and house sauce', 100),
    (@categoryId, N'Chicken Burger', N'Chicken patty and lettuce', 60),
    (@categoryId, N'Crispy Chicken Burger', N'Crunchy chicken with mayo', 75),
    (@categoryId, N'Mushroom Burger', N'Beef patty and sautéed mushrooms', 85),
    (@categoryId, N'BBQ Beef Burger', N'Beef patty, onions and BBQ sauce', 85);

SELECT @categoryId = id FROM Category WHERE name = N'Wraps & Crepes';
INSERT INTO MenuItem (category, name, description, price) VALUES
    (@categoryId, N'Syrian Fries Sandwich', N'Batats Sory with garlic sauce and pickles', 30),
    (@categoryId, N'Zinger Crepe', N'Crispy chicken in a folded crepe', 75),
    (@categoryId, N'Chicken Pane Crepe', N'Breaded chicken and cheese', 65),
    (@categoryId, N'Mix Cheese Crepe', N'A blend of three cheeses', 60),
    (@categoryId, N'Chicken Shawarma Crepe', N'Shawarma, pickles and garlic sauce', 80),
    (@categoryId, N'Mix Chicken Crepe', N'Grilled and crispy chicken', 90);

SELECT @categoryId = id FROM Category WHERE name = N'Breakfast';
INSERT INTO MenuItem (category, name, description, price) VALUES
    (@categoryId, N'Ful Sandwich', N'Fava beans, lemon and cumin', 25),
    (@categoryId, N'Falafel Sandwich', N'Egyptian taameya with salad', 30),
    (@categoryId, N'Shamy Fries Sandwich', N'Batats Shamy in soft pita bread', 15),
    (@categoryId, N'Egg Sandwich', N'Egg and cumin in baladi bread', 20),
    (@categoryId, N'White Cheese & Tomato', N'White cheese and sliced tomatoes', 20),
    (@categoryId, N'Roumy Cheese Sandwich', N'Egyptian aged cheese', 30),
    (@categoryId, N'Omelette Sandwich', N'Omelette with fresh herbs', 30),
    (@categoryId, N'Ful with Eggs', N'Seasoned fava beans and egg', 35),
    (@categoryId, N'Falafel with Cheese', N'Crispy taameya and white cheese', 35);

SELECT @categoryId = id FROM Category WHERE name = N'Pizza';
INSERT INTO MenuItem (category, name, description, price) VALUES
    (@categoryId, N'Margherita Pizza', N'Tomato, mozzarella and basil', 65),
    (@categoryId, N'Chicken Ranch Pizza', N'Grilled chicken and ranch', 85),
    (@categoryId, N'Chicken Zinger Pizza', N'Crispy chicken and mozzarella', 90),
    (@categoryId, N'Zinger Ranch Pizza', N'Crispy chicken with a ranch drizzle', 95),
    (@categoryId, N'Mix Cheese Pizza', N'Mozzarella, roumy and cheddar', 80),
    (@categoryId, N'Chicken BBQ Pizza', N'Grilled chicken, onion and BBQ sauce', 85);

SELECT @categoryId = id FROM Category WHERE name = N'Rizo & Pasta';
INSERT INTO MenuItem (category, name, description, price) VALUES
    (@categoryId, N'Original Rizo', N'Seasoned rice and crispy chicken', 80),
    (@categoryId, N'Spicy Rizo', N'Chicken and rice with hot sauce', 85),
    (@categoryId, N'Ranch Rizo', N'Chicken and rice with creamy ranch', 90),
    (@categoryId, N'Zinger Pasta Small', N'Makarona Zinger with crispy chicken', 50),
    (@categoryId, N'Zinger Pasta Large', N'Large portion of Makarona Zinger', 70);

SELECT @categoryId = id FROM Category WHERE name = N'Hot Drinks';
INSERT INTO MenuItem (category, name, description, price) VALUES
    (@categoryId, N'Black Tea', N'Egyptian black tea', 20),
    (@categoryId, N'Mint Tea', N'Black tea with fresh mint', 25),
    (@categoryId, N'Green Tea', N'Light green tea', 25),
    (@categoryId, N'Milk Tea', N'Black tea with milk', 30),
    (@categoryId, N'Turkish Coffee', N'Traditional finely ground coffee', 30),
    (@categoryId, N'French Coffee', N'Smooth coffee with milk', 40),
    (@categoryId, N'Hazelnut Coffee', N'Coffee with toasted hazelnut flavour', 45),
    (@categoryId, N'Espresso', N'Single espresso shot', 35),
    (@categoryId, N'Cappuccino', N'Espresso and foamed milk', 45),
    (@categoryId, N'Nescafe', N'Classic instant coffee', 35),
    (@categoryId, N'Hot Chocolate', N'Cocoa and steamed milk', 45);

SELECT @categoryId = id FROM Category WHERE name = N'Cold Drinks';
INSERT INTO MenuItem (category, name, description, price) VALUES
    (@categoryId, N'Iced Coffee', N'Chilled coffee over ice', 50),
    (@categoryId, N'Iced Latte', N'Espresso, milk and ice', 55),
    (@categoryId, N'Spanish Latte', N'Espresso with condensed milk', 65),
    (@categoryId, N'Mango Juice', N'Chilled mango juice', 35),
    (@categoryId, N'Lemon Mint', N'Fresh lemon and mint', 30),
    (@categoryId, N'Pepsi', N'Chilled can', 20),
    (@categoryId, N'Water', N'Bottled water', 10);

SELECT @categoryId = id FROM Category WHERE name = N'Sides & Extras';
INSERT INTO MenuItem (category, name, description, price) VALUES
    (@categoryId, N'Regular Fries', N'Golden potato fries', 25),
    (@categoryId, N'Large Fries', N'Large portion of fries', 40),
    (@categoryId, N'Cheesy Fries', N'Fries topped with cheddar', 45),
    (@categoryId, N'Extra Cheese', N'One extra portion of cheese', 10),
    (@categoryId, N'Extra Chicken', N'One extra portion of chicken', 25),
    (@categoryId, N'Ranch Sauce', N'Creamy ranch dip', 10),
    (@categoryId, N'Garlic Sauce', N'Garlic dip', 5),
    (@categoryId, N'BBQ Sauce', N'Smoky barbecue dip', 10),
    (@categoryId, N'Ketchup', N'Tomato ketchup', 5);

SELECT @categoryId = id FROM Category WHERE name = N'Combos';
INSERT INTO MenuItem (category, name, description, price) VALUES
    (@categoryId, N'Zinger Combo', N'Chicken Zinger + fries + Pepsi', 100),
    (@categoryId, N'Burger Combo', N'Classic Beef Burger + fries + Pepsi', 100),
    (@categoryId, N'Shawarma Combo', N'Chicken Shawarma + fries + Pepsi', 110),
    (@categoryId, N'Student Combo', N'2 falafel sandwiches + Shamy fries sandwich + black tea', 80),
    (@categoryId, N'Breakfast Combo', N'Ful + falafel sandwich + black tea', 65),
    (@categoryId, N'Rizo Combo', N'Original Rizo + Pepsi', 90),
    (@categoryId, N'Pizza Combo', N'Margherita Pizza + fries + Pepsi', 100);

SELECT @categoryId = id FROM Category WHERE name = N'Sweets';
INSERT INTO MenuItem (category, name, description, price) VALUES
    (@categoryId, N'Nutella Crepe', N'Warm crepe with Nutella', 50),
    (@categoryId, N'Nutella Banana Crepe', N'Nutella and fresh banana slices', 60);

SELECT @categoryId = id FROM Category WHERE name = N'Egyptian Meals';
INSERT INTO MenuItem (category, name, description, price) VALUES
    (@categoryId, N'Koshari', N'Rice, lentils, pasta and crispy onions', 45),
    (@categoryId, N'Beef Kofta', N'Kofta platter with rice', 85);

-- Opening stock uses prepared portions for this sample. Add real ingredients
-- and quantities in the Recipe editor during a demonstration.
INSERT INTO Ingredient (name, unit, stock, minimum)
SELECT name + N' portion', 'portion', 60, 5
FROM MenuItem
WHERE category <> (SELECT id FROM Category WHERE name = N'Combos');

INSERT INTO Recipe (item, ingredient, qty)
SELECT m.id, i.id, 1
FROM MenuItem m
JOIN Ingredient i ON i.name = m.name + N' portion';

INSERT INTO Recipe (item, ingredient, qty)
SELECT m.id, i.id, 1
FROM MenuItem m
JOIN Ingredient i ON i.name = N'Chicken Zinger portion'
WHERE m.name = N'Zinger Combo';

INSERT INTO Recipe (item, ingredient, qty)
SELECT m.id, i.id, 1
FROM MenuItem m
JOIN Ingredient i ON i.name = N'Regular Fries portion'
WHERE m.name = N'Zinger Combo';

INSERT INTO Recipe (item, ingredient, qty)
SELECT m.id, i.id, 1
FROM MenuItem m
JOIN Ingredient i ON i.name = N'Pepsi portion'
WHERE m.name = N'Zinger Combo';

INSERT INTO Recipe (item, ingredient, qty)
SELECT m.id, i.id, 1
FROM MenuItem m
JOIN Ingredient i ON i.name = N'Classic Beef Burger portion'
WHERE m.name = N'Burger Combo';

INSERT INTO Recipe (item, ingredient, qty)
SELECT m.id, i.id, 1
FROM MenuItem m
JOIN Ingredient i ON i.name = N'Regular Fries portion'
WHERE m.name = N'Burger Combo';

INSERT INTO Recipe (item, ingredient, qty)
SELECT m.id, i.id, 1
FROM MenuItem m
JOIN Ingredient i ON i.name = N'Pepsi portion'
WHERE m.name = N'Burger Combo';

INSERT INTO Recipe (item, ingredient, qty)
SELECT m.id, i.id, 1
FROM MenuItem m
JOIN Ingredient i ON i.name = N'Chicken Shawarma portion'
WHERE m.name = N'Shawarma Combo';

INSERT INTO Recipe (item, ingredient, qty)
SELECT m.id, i.id, 1
FROM MenuItem m
JOIN Ingredient i ON i.name = N'Regular Fries portion'
WHERE m.name = N'Shawarma Combo';

INSERT INTO Recipe (item, ingredient, qty)
SELECT m.id, i.id, 1
FROM MenuItem m
JOIN Ingredient i ON i.name = N'Pepsi portion'
WHERE m.name = N'Shawarma Combo';

INSERT INTO Recipe (item, ingredient, qty)
SELECT m.id, i.id, 2
FROM MenuItem m
JOIN Ingredient i ON i.name = N'Falafel Sandwich portion'
WHERE m.name = N'Student Combo';

INSERT INTO Recipe (item, ingredient, qty)
SELECT m.id, i.id, 1
FROM MenuItem m
JOIN Ingredient i ON i.name = N'Shamy Fries Sandwich portion'
WHERE m.name = N'Student Combo';

INSERT INTO Recipe (item, ingredient, qty)
SELECT m.id, i.id, 1
FROM MenuItem m
JOIN Ingredient i ON i.name = N'Black Tea portion'
WHERE m.name = N'Student Combo';

INSERT INTO Recipe (item, ingredient, qty)
SELECT m.id, i.id, 1
FROM MenuItem m
JOIN Ingredient i ON i.name = N'Ful Sandwich portion'
WHERE m.name = N'Breakfast Combo';

INSERT INTO Recipe (item, ingredient, qty)
SELECT m.id, i.id, 1
FROM MenuItem m
JOIN Ingredient i ON i.name = N'Falafel Sandwich portion'
WHERE m.name = N'Breakfast Combo';

INSERT INTO Recipe (item, ingredient, qty)
SELECT m.id, i.id, 1
FROM MenuItem m
JOIN Ingredient i ON i.name = N'Black Tea portion'
WHERE m.name = N'Breakfast Combo';

INSERT INTO Recipe (item, ingredient, qty)
SELECT m.id, i.id, 1
FROM MenuItem m
JOIN Ingredient i ON i.name = N'Original Rizo portion'
WHERE m.name = N'Rizo Combo';

INSERT INTO Recipe (item, ingredient, qty)
SELECT m.id, i.id, 1
FROM MenuItem m
JOIN Ingredient i ON i.name = N'Pepsi portion'
WHERE m.name = N'Rizo Combo';

INSERT INTO Recipe (item, ingredient, qty)
SELECT m.id, i.id, 1
FROM MenuItem m
JOIN Ingredient i ON i.name = N'Margherita Pizza portion'
WHERE m.name = N'Pizza Combo';

INSERT INTO Recipe (item, ingredient, qty)
SELECT m.id, i.id, 1
FROM MenuItem m
JOIN Ingredient i ON i.name = N'Regular Fries portion'
WHERE m.name = N'Pizza Combo';

INSERT INTO Recipe (item, ingredient, qty)
SELECT m.id, i.id, 1
FROM MenuItem m
JOIN Ingredient i ON i.name = N'Pepsi portion'
WHERE m.name = N'Pizza Combo';
