# Proposal and SQL lecture mapping

The desktop station uses Windows Forms. Android and iPhone use shared C# .NET MAUI screens. Phone requests go to the ASP.NET Core Minimal Web API hosted by Windows. Both interfaces call the same controller and use SQL Server.

The proposal edition creates **GalabTeam7Course** and leaves the old database intact. Sample menu items are included. Accounts and order history start fresh.

## The 15 entities

| Proposal entity | SQL table and purpose |
|---|---|
| User | [User] stores the account and password hash. |
| Role | [Role] defines the four roles. |
| Category | Category groups food and drinks. |
| MenuItem | MenuItem stores the food name, price, description, and availability. |
| Order | Orders stores the customer, total, pickup time, and status. |
| OrderItem | OrderItem links an order and meal with a quantity and unit price. |
| Payment | Payment stores the method, amount, cashier, and authorized refund. |
| Ingredient | Ingredient stores stock and minimum stock. |
| Recipe | Recipe links a meal and its required ingredients. |
| Supplier | Supplier stores contact details. |
| Purchase | Purchase records a delivery from a supplier. |
| PurchaseItem | PurchaseItem records the quantity and cost of a purchased ingredient. |
| InventoryTransaction | InventoryTransaction stores movements and shortage reports. Usage and returns reference the order. |
| Pickup | Pickup records the cashier and handover time. |
| Feedback | Feedback stores a customer's rating and comment for a meal. |

## Required functions

| Role | What to check |
|---|---|
| Admin | Staff accounts; creating, editing and hiding meals; prices and categories; suppliers, recipes and stock; sales, purchases and orders; low-stock alerts; daily, weekly and monthly reports. |
| Customer | Registration, login and password changes; browse, search and view prices; bag and quantities; order and cancel while New; pickup time; status and history; rating a collected meal. |
| Kitchen | Incoming tickets and their contents; start preparation; mark ready or unavailable; report shortages; completed orders; popular meals. |
| Cashier | Awaiting-payment queue; record cash and simulated card; verify status; receipt printing; pickup; authorized refunds; daily summary. |

## SQL patterns from the lectures

- **L04 Basic SQL**. Schema.sql uses CREATE TABLE, primary keys, foreign keys and CHECK constraints. Seed.sql uses INSERT. The controller uses straightforward SELECT, INSERT, UPDATE and DELETE statements with parameters.
- **L07 More SQL**. JOIN relates orders to their meals, purchases to suppliers and meals to ingredients. LEFT JOIN identifies an order line with a missing recipe. GROUP BY and SUM combine the amount of each ingredient needed for an order. MIN calculates the number of portions available. CheckOrder.sql shows joins, filtering, grouping and a stock comparison.
- Checkout updates stock and records the movement in one database transaction. If a recipe is missing or stock runs short, the whole order rolls back. Cancellation and kitchen rejection restore the quantities recorded at checkout. Beginning preparation does not charge stock again.
- The previous OrderExtra, OrderStock and CheckoutRequest tables were removed. An internal request ID on Orders makes phone retries safe. Meal customization, add-on upgrades, and the separate decline simulation were removed. Standard menu items, including fixed meals with more than one component, are available as normal menu rows.

## Mobile API

The native app pairs through GET /join/{code}. It sends JSON requests to POST /api/{action}. The actions are dashboard, register, login, logout, password, order, cancel and rate. The ASP.NET Core server maintains the paired session and permits customer operations. SQL credentials stay on Windows.

## Live acceptance check

1. Run the EXE on Windows with SQL Server running and register the initial administrator. Create a kitchen and cashier account. Pair Android and register a customer.
2. Place an order and look for it in the kitchen queue. Run CheckOrder.sql to inspect the line, quantity and stock movement.
3. Cancel a New order and confirm stock is restored. On another ticket choose Prepare and Ready, then pay, print a receipt, and confirm pickup.
4. Rate the collected meal, test an authorized refund and compare the cashier and admin report totals.
