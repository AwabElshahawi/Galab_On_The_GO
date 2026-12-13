using System.Globalization;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace DBapplication;

// All ten Windows forms use the same desktop session.
// The phone host creates a separate controller for each incoming request.
public sealed class Controller
{
    private DBManager db = null!;
    private Dictionary<string,string> data = new();
    private int uid;
    public int UserId { get; private set; }

    public Controller(int userId = 0) => UserId = userId;

    #region Public methods used by the Windows forms
    public void Login(string email, string password) =>
        Execute(new() { ["action"]="login", ["email"]=email, ["password"]=password });

    public void Register(string name, string phone, string email, string password, string username = "") =>
        Execute(new() { ["action"]="register", ["name"]=name, ["phone"]=phone, ["username"]=username, ["email"]=email, ["password"]=password });

    public void SaveCategory(string id, string name) =>
        Execute(new() { ["action"] = "category", ["id"] = id, ["name"] = name });

    public void SaveSupplier(string id, string name, string contact) =>
        Execute(new() { ["action"] = "vendor", ["id"] = id, ["name"] = name, ["contact"] = contact });

    public void SaveIngredient(string id, string name, string unit, string minimum) =>
        Execute(new() { ["action"] = "ingredient", ["id"] = id, ["name"] = name, ["unit"] = unit, ["minimum"] = minimum });

    public void SaveRecipe(string item, string ingredient, string quantity) =>
        Execute(new() { ["action"] = "recipe", ["item"] = item, ["ingredient"] = ingredient, ["qty"] = quantity });

    public void Logout() => UserId = 0;
    public object GetDashboard() => Execute(new());

    public void PlaceOrder(string cart, DateTime pickup) =>
        Execute(new() { ["action"]="order", ["cart"]=cart, ["requestId"]=Guid.NewGuid().ToString(),
            ["due"]=pickup.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture) });

    public void UpdateOrder(string id,string action,string method = "") =>
        Execute(new() { ["action"]=action, ["id"]=id, ["method"]=method });

    public void SaveMeal(string id,string name,string category,string description,string price) =>
        Execute(new() { ["action"]="meal", ["id"]=id, ["name"]=name, ["category"]=category,
            ["description"]=description, ["price"]=price });

    public void ToggleMeal(string id) => Execute(new() { ["action"]="hide", ["id"]=id });

    public void CreateEmployee(string name,string email,string password,string role,string username="") =>
        Execute(new() { ["action"]="employee", ["username"]=username, ["name"]=name, ["email"]=email,
            ["password"]=password, ["role"]=role });

    public void ToggleEmployee(string id) => Execute(new() { ["action"]="toggle", ["id"]=id });

    public void UpdateInventory(string action,string ingredient,string supplier,string quantity,string cost,string note) =>
        Execute(new() { ["action"]=action, ["ingredient"]=ingredient, ["supplier"]=supplier,
            ["qty"]=quantity, ["cost"]=cost, ["note"]=note });

    public void ChangePassword(string current, string replacement) =>
        Execute(new() { ["action"]="password", ["old"]=current, ["password"]=replacement });

    public void RateMeal(string item, int rating, string comment) =>
        Execute(new() { ["action"]="rate", ["id"]=item, ["rating"]=rating.ToString(), ["comment"]=comment });
    #endregion

    #region Authorization, validation and account operations
    // Both interfaces use the same authorization checks and SQL transaction.
    private readonly object gate = new();
    internal object Execute(Dictionary<string,string> fields, bool customerOnly = false)
    {
        lock (gate)
        {
            uid = UserId;
            data = fields;
            using var manager = new DBManager();
            db = manager;
            try
            {
                var result = HandleRequest(customerOnly);
                manager.Commit();
                return result;
            }
            catch { UserId=uid; throw; }
            finally { data = new(); db = null!; }
        }
    }

    string role = "";
    bool Admin => role == "Admin";
    string Field(string key) => (data.GetValueOrDefault(key) ?? "").Trim();
    static void Require(bool ok, string message = "This action is unavailable. Refresh and try again.")
    {
        if (!ok) throw new RuleException(message);
    }
    string Required(string key)
    {
        string value = Field(key);
        Require(value.Length is > 0 and <= 250, "Check the required fields (maximum 250 characters).");
        return value;
    }
    int Number(string key, int min = 1, int max = 1000000)
    {
        Require(int.TryParse(Required(key), out int n) && n >= min && n <= max, "Check " + key + ".");
        return n;
    }
    int Id => Number("id", 1, int.MaxValue);
    decimal Price(string key)
    {
        Require(decimal.TryParse(Required(key), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal value)
            && value > 0 && value < 1000000 && value == decimal.Round(value, 2), "Enter a positive amount with up to two decimal places.");
        return value;
    }

    static string Hash(string password)
    {
        Require(password.Length >= 8, "Use at least eight characters.");
        var salt = RandomNumberGenerator.GetBytes(16);
        var key = Rfc2898DeriveBytes.Pbkdf2(password, salt, 600000, HashAlgorithmName.SHA256, 32);
        return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(key);
    }

    static bool Matches(string password, string hash)
    {
        var parts = hash.Split(':');
        return parts.Length == 2 && CryptographicOperations.FixedTimeEquals(
            Rfc2898DeriveBytes.Pbkdf2(password, Convert.FromBase64String(parts[0]), 600000, HashAlgorithmName.SHA256, 32),
            Convert.FromBase64String(parts[1]));
    }

    private object HandleRequest(bool customerOnly)
    {
        UserId = uid;
        string action = Field("action");
        var user = db.ExecuteReader("SELECT id,name,role,email,username FROM [User] WHERE id=@p0 AND active=1", uid).SingleOrDefault();
        role = user?["role"] as string ?? "";
        if (customerOnly && user != null) Require(role == "Customer", "Use a customer account on your phone.");
        if (user == null) UserId = 0;
        bool setup = !customerOnly && db.ExecuteReader("SELECT TOP 1 id FROM [User]").Count == 0;
        switch (action)
        {
            case "": return user == null ? new { setup } : Dashboard(user);
            case "logout": UserId = 0; break;
            case "login":
                var account = db.ExecuteReader("SELECT id,hash,role FROM [User] WHERE (email=@p0 OR username=@p0) AND active=1", Required("email")).SingleOrDefault();
                Require(account != null && Matches(Required("password"), (string)account["hash"]!), "Incorrect email or password.");
                if (customerOnly) Require(Equals(account!["role"], "Customer"), "Use a customer account on your phone.");
                UserId = (int)account!["id"]!;
                break;
            case "register":
            case "employee":
                bool employee = action == "employee";
                Require(!employee || Admin);
                var assigned = employee ? Required("role") : setup ? "Admin" : "Customer";
                Require(!employee || assigned is "Admin" or "Kitchen" or "Cashier");
                var email = Required("email");
                Require(Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.\w+$") && !email.EndsWith("@example.invalid", StringComparison.OrdinalIgnoreCase), "Enter a valid email address.");
                var username = Field("username");
                Require(username=="" || Regex.IsMatch(username,@"^[A-Za-z0-9_.-]{3,40}$"),"Use 3 to 40 letters, digits, dots, underscores or hyphens in the username.");
                if(username=="") username=email;
                int id = db.InsertAndGetId("INSERT INTO [User](role,name,email,hash,phone,username) VALUES(@p0,@p1,@p2,@p3,@p4,@p5)",
                    assigned, Required("name"), email, Hash(Required("password")), Field("phone"), username);
                if (!employee) UserId = id;
                break;
            case "password":
                Require(user != null && Matches(Required("old"), (string)db.ExecuteReader("SELECT hash FROM [User] WHERE id=@p0", uid).Single()["hash"]!), "Check your current password.");
                db.ExecuteNonQuery("UPDATE [User] SET hash=@p0 WHERE id=@p1", Hash(Required("password")), uid);
                break;
            case "order": return new { orderId = InsertOrder() };
            case "rate":
                Require(role == "Customer" && db.ExecuteReader("SELECT TOP 1 o.id FROM Orders o JOIN OrderItem l ON o.id=l.ord WHERE customer=@p0 AND item=@p1 AND status='Collected'", uid, Id).Count > 0);
                int rating = Number("rating", 1, 5);
                string comment = Field("comment");
                Require(comment.Length <= 250, "Keep the comment within 250 characters.");
                int changed = db.ExecuteNonQuery("UPDATE Feedback SET rating=@p2,comment=@p3,created=SYSDATETIME() WHERE customer=@p0 AND item=@p1",
                    uid, Id, rating, comment);
                if (changed == 0)
                    db.ExecuteNonQuery("INSERT INTO Feedback(customer,item,rating,comment,created) VALUES(@p0,@p1,@p2,@p3,SYSDATETIME())",
                        uid, Id, rating, comment);
                break;
            case "shortage":
                Require(role == "Kitchen");
                db.ExecuteNonQuery("INSERT INTO InventoryTransaction(ingredient,staff,kind,delta,created,note) VALUES(@p0,@p1,'Shortage',0,SYSDATETIME(),@p2)", Number("ingredient"), uid, Required("note"));
                break;
            case "cancel" or "prepare" or "reject" or "ready" or "pay" or "collect" or "approve" or "refund":
                ChangeOrder(action); break;
            default: Manage(action); break;
        }
        return new { };
    }
    #endregion

    #region Orders, inventory consumption, payments and pickup

    sealed record Selection(int Item, int Qty, decimal Price);

    int InsertOrder()
    {
        Require(role == "Customer");
        Require(Guid.TryParse(Field("requestId"), out var requestId), "Refresh the app and try again.");
        var previous = db.ExecuteScalar("SELECT id FROM Orders WHERE customer=@p0 AND requestId=@p1", uid, requestId);
        if (previous is int existing) return existing;
        Require(DateTime.TryParseExact(Required("due"), "yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out DateTime due) && due > DateTime.Now && due < DateTime.Now.AddDays(2),
            "Select a future pickup within 48 hours.");

        Selection[] cart;
        try { cart = JsonSerializer.Deserialize<Selection[]>(Field("cart")) ?? []; }
        catch (JsonException) { throw new RuleException("Invalid cart."); }
        Require(cart.Length is > 0 and <= 80 && cart.All(line => line != null && line.Qty is >= 1 and <= 99),
            "Choose between 1 and 80 meals with up to 99 portions each.");

        var lines = new List<Selection>();
        foreach (var group in cart.GroupBy(line => line.Item))
        {
            object? savedPrice = db.ExecuteScalar("SELECT price FROM MenuItem WHERE id=@p0 AND available=1", group.Key);
            Require(savedPrice != null, "A meal is no longer available.");
            decimal price = (decimal)savedPrice!;
            Require(group.All(line => line.Price == price), "A price has changed. Refresh and reselect the meal.");
            int quantity = group.Sum(line => line.Qty);
            Require(quantity <= 99, "Choose at most 99 portions of the same meal.");
            lines.Add(new Selection(group.Key, quantity, price));
        }

        decimal total = lines.Sum(line => line.Price * line.Qty);
        int order = db.InsertAndGetId("""
            INSERT INTO Orders(customer,placed,due,total,status,requestId)
            VALUES(@p0,SYSDATETIME(),@p1,@p2,'New',@p3)
            """, uid, due, total, requestId);
        foreach (var line in lines)
            db.ExecuteNonQuery("INSERT INTO OrderItem(ord,item,qty,price) VALUES(@p0,@p1,@p2,@p3)",
                order, line.Item, line.Qty, line.Price);

        // JOIN relates each order line to its recipe. GROUP BY adds quantities
        // when several ordered meals share one ingredient.
        var requirements = db.ExecuteReader("""
            SELECT r.ingredient, SUM(CAST(r.qty AS BIGINT) * l.qty) AS needed
            FROM OrderItem l
            LEFT JOIN Recipe r ON l.item = r.item
            WHERE l.ord = @p0
            GROUP BY r.ingredient
            ORDER BY r.ingredient
            """, order);
        Require(requirements.All(row => row["ingredient"] != null), "A meal has no recipe. Ask the manager to add one.");
        foreach (var row in requirements)
        {
            long needed = (long)row["needed"]!;
            Require(needed <= int.MaxValue, "The required stock exceeds the allowed quantity.");
            RecordStock((int)row["ingredient"]!, -(int)needed, "Usage", "Order placed", order);
        }
        return order;
    }

    void ReturnStock(int order)
    {
        // Return the quantity actually used at checkout, even if the recipe changed.
        var usage = db.ExecuteReader("""
            SELECT ingredient, delta FROM InventoryTransaction
            WHERE ord = @p0 AND kind = 'Usage'
            ORDER BY ingredient
            """, order);
        foreach (var row in usage)
            RecordStock((int)row["ingredient"]!, -(int)row["delta"]!, "Adjustment", "Order stock returned", order);
    }

    void RecordStock(int ingredient, int change, string kind, string note, int? order = null)
    {
        int updated = db.ExecuteNonQuery("""
            UPDATE Ingredient SET stock = stock + @p0
            WHERE id = @p1 AND stock + @p0 >= 0
            """, change, ingredient);
        Require(updated == 1, "Insufficient stock for " +
            (db.ExecuteScalar("SELECT name FROM Ingredient WHERE id=@p0", ingredient) ?? "the selected ingredient") + ".");
        db.ExecuteNonQuery("""
            INSERT INTO InventoryTransaction(ingredient,staff,kind,delta,created,note,ord)
            VALUES(@p0,@p1,@p2,@p3,SYSDATETIME(),@p4,@p5)
            """, ingredient, uid, kind, change, note, (object?)order ?? DBNull.Value);
    }

    void ChangeOrder(string action)
    {
        var row = db.ExecuteReader("SELECT customer,status,total FROM Orders WITH (UPDLOCK) WHERE id=@p0", Id).SingleOrDefault()
            ?? throw new RuleException("Order not found.");
        string status = (string)row["status"]!;
        var payment = db.ExecuteReader("SELECT id,approver FROM Payment WHERE ord=@p0 AND status='Paid'", Id).SingleOrDefault();
        switch (action)
        {
            case "cancel":
                Require(role == "Customer" && (int)row["customer"]! == uid && status == "New");
                ReturnStock(Id); status = "Cancelled"; break;
            case "reject":
                Require(role == "Kitchen" && status == "New");
                ReturnStock(Id); status = "Unavailable"; break;
            case "prepare":
                Require(role == "Kitchen" && status == "New");
                status = "Preparing"; break;
            case "ready":
                Require(role == "Kitchen" && status == "Preparing");
                status = "Ready"; break;
            case "pay":
                Require(role == "Cashier" && status == "Ready" && payment == null);
                db.ExecuteNonQuery("INSERT INTO Payment(ord,cashier,amount,method,paid,status) VALUES(@p0,@p1,@p2,@p3,SYSDATETIME(),'Paid')",
                    Id, uid, row["total"]!, Required("method"));
                break;
            case "collect":
                Require(role == "Cashier" && status == "Ready" && payment != null && payment["approver"] == null);
                db.ExecuteNonQuery("INSERT INTO Pickup(ord,cashier,confirmed) VALUES(@p0,@p1,SYSDATETIME())", Id, uid);
                status = "Collected"; break;
            case "approve":
                Require(Admin && payment != null && payment["approver"] == null);
                db.ExecuteNonQuery("UPDATE Payment SET approver=@p0 WHERE id=@p1", uid, payment!["id"]!);
                break;
            case "refund":
                Require(role == "Cashier" && payment?["approver"] != null);
                db.ExecuteNonQuery("UPDATE Payment SET status='Refunded',[operator]=@p0,refunded=SYSDATETIME() WHERE id=@p1", uid, payment!["id"]!);
                if (status == "Ready") status = "Cancelled";
                break;
        }
        db.ExecuteNonQuery("UPDATE Orders SET status=@p0 WHERE id=@p1", status, Id);
    }
    #endregion

    #region Menu, supplier, stock and team management

    void Manage(string action)
    {
        Require(Admin);
        bool create = Field("id") == "";
        switch (action)
        {
            case "toggle":
                db.ExecuteNonQuery("UPDATE [User] SET active=1-active WHERE id=@p0 AND id<>@p1 AND role<>'Customer' AND email NOT LIKE '%@example.invalid'", Id, uid);
                break;
            case "category":
                if (create) db.ExecuteNonQuery("INSERT INTO Category(name) VALUES(@p0)", Required("name"));
                else db.ExecuteNonQuery("UPDATE Category SET name=@p0 WHERE id=@p1", Required("name"), Id);
                break;
            case "meal":
                if (create) db.ExecuteNonQuery("INSERT INTO MenuItem(name,category,description,price) VALUES(@p0,@p1,@p2,@p3)",
                    Required("name"), Number("category"), Field("description"), Price("price"));
                else db.ExecuteNonQuery("UPDATE MenuItem SET name=@p0,category=@p1,description=@p2,price=@p3 WHERE id=@p4",
                    Required("name"), Number("category"), Field("description"), Price("price"), Id);
                break;
            case "hide":
                db.ExecuteNonQuery("UPDATE MenuItem SET available=1-available WHERE id=@p0", Id); break;
            case "vendor":
                if (!create)
                {
                    db.ExecuteNonQuery("UPDATE Supplier SET name=@p0,contact=@p1 WHERE id=@p2", Required("name"), Required("contact"), Id);
                    break;
                }
                db.ExecuteNonQuery("INSERT INTO Supplier(name,contact) VALUES(@p0,@p1)", Required("name"), Required("contact"));
                break;
            case "ingredient":
                if (!create)
                {
                    db.ExecuteNonQuery("UPDATE Ingredient SET name=@p0,unit=@p1,minimum=@p2 WHERE id=@p3", Required("name"), Required("unit"), Number("minimum", 0), Id);
                    break;
                }
                db.ExecuteNonQuery("INSERT INTO Ingredient(name,unit,minimum) VALUES(@p0,@p1,@p2)",
                    Required("name"), Required("unit"), Number("minimum", 0));
                break;
            case "recipe":
                int mealId = Number("item");
                int ingredientId = Number("ingredient");
                int units = Number("qty", 0);
                db.ExecuteNonQuery("DELETE FROM Recipe WHERE item=@p0 AND ingredient=@p1", mealId, ingredientId);
                if (units > 0)
                    db.ExecuteNonQuery("INSERT INTO Recipe(item,ingredient,qty) VALUES(@p0,@p1,@p2)", mealId, ingredientId, units);
                break;
            case "receive":
            case "adjust":
                bool receive = action == "receive";
                int n = Number("qty", receive ? 1 : -1000000);
                int ingredient = Number("ingredient");
                string note;
                if (receive)
                {
                    decimal cost = Price("cost");
                    int batch = db.InsertAndGetId("INSERT INTO Purchase(supplier,received,total) VALUES(@p0,SYSDATETIME(),@p1)", Number("supplier"), checked(n * cost));
                    db.ExecuteNonQuery("INSERT INTO PurchaseItem(batch,ingredient,qty,cost) VALUES(@p0,@p1,@p2,@p3)", batch, ingredient, n, cost);
                    note = "Purchase " + batch;
                }
                else note = Required("note");
                RecordStock(ingredient, n, receive ? "Receipt" : "Adjustment", note);
                break;
            default: throw new RuleException("Unknown operation.");
        }
    }
    #endregion

    #region Queries for role dashboards and reports

    object Dashboard(Dictionary<string, object?> user)
    {
        var result = new Dictionary<string, object>
        {
            ["user"] = user,
            ["today"] = DateTime.Today.ToString("yyyy-MM-dd")
        };
        if (Admin || role == "Customer")
        {
            result["categories"] = db.ExecuteReader("SELECT * FROM Category WHERE @p0=1 OR EXISTS(SELECT 1 FROM MenuItem m WHERE m.category=Category.id AND m.available=1) ORDER BY id", Admin);
            result["menu"] = db.ExecuteReader("""
                SELECT m.*,
                       COALESCE((SELECT MIN(i.stock / r.qty) FROM Recipe r
                                 JOIN Ingredient i ON i.id = r.ingredient WHERE r.item = m.id), 0) AS portions,
                       (SELECT ROUND(AVG(CAST(rating AS decimal(4,2))),1) FROM Feedback WHERE item=m.id) AS stars
                FROM MenuItem m WHERE available=1 OR @p0=1 ORDER BY m.name
                """, Admin);
        }
        if(role=="Kitchen")
            result["frequency"]=db.ExecuteReader("""
                SELECT m.name,COUNT(DISTINCT o.id) AS orders,SUM(l.qty) AS units
                FROM Orders o JOIN OrderItem l ON o.id=l.ord JOIN MenuItem m ON l.item=m.id
                WHERE o.status NOT IN ('Cancelled','Unavailable')
                GROUP BY m.name ORDER BY orders DESC,units DESC,m.name
                """);
        if (role != "Customer")
            result["popular"] = db.ExecuteReader("""
                SELECT m.name,SUM(l.qty) AS units,SUM(CAST(l.qty AS bigint)*l.price) AS sales
                FROM OrderItem l JOIN MenuItem m ON m.id=l.item JOIN Payment p ON p.ord=l.ord
                WHERE p.status='Paid' GROUP BY m.name ORDER BY units DESC
                """);
        if (Admin || role == "Kitchen")
        {
            result["stock"] = db.ExecuteReader("SELECT * FROM Ingredient ORDER BY stock-minimum");
            result["log"] = db.ExecuteReader("""
                SELECT TOP 15 t.created,i.name,t.kind,t.delta,t.note,u.name AS staff
                FROM InventoryTransaction t JOIN Ingredient i ON i.id=t.ingredient JOIN [User] u ON u.id=t.staff ORDER BY t.id DESC
                """);
        }
        if (Admin)
        {
            result["staff"] = db.ExecuteReader("SELECT id,name,email,username,role,active FROM [User] WHERE role<>'Customer'");
            result["vendors"] = db.ExecuteReader("SELECT * FROM Supplier");
            result["recipes"] = db.ExecuteReader("SELECT r.*,m.name AS meal,i.name AS material FROM Recipe r JOIN MenuItem m ON m.id=r.item JOIN Ingredient i ON i.id=r.ingredient");
            result["expenses"] = db.ExecuteReader("SELECT p.id,received,total,s.name AS supplier FROM Purchase p JOIN Supplier s ON s.id=p.supplier");
            result["purchaseItems"] = db.ExecuteReader("""
                SELECT l.batch, i.name AS ingredient, l.qty, l.cost, i.unit
                FROM PurchaseItem l JOIN Ingredient i ON i.id=l.ingredient ORDER BY l.batch DESC, i.name
                """);
            result["reviews"] = db.ExecuteReader("SELECT created,m.name,rating,comment FROM Feedback f JOIN MenuItem m ON m.id=f.item ORDER BY created DESC");
        }
        if (Admin || role == "Cashier")
            result["transactions"] = db.ExecuteReader("SELECT paid,refunded,amount,method,status,ord,cashier,[operator] FROM Payment WHERE @p0=1 OR cashier=@p1 OR [operator]=@p1 ORDER BY id DESC", Admin, uid);
        var orders = db.ExecuteReader("""
            SELECT o.*,u.name,p.method,p.paid,p.approver,h.confirmed
            FROM Orders o JOIN [User] u ON u.id=o.customer
            LEFT JOIN Payment p ON p.ord=o.id AND p.status='Paid'
            LEFT JOIN Pickup h ON h.ord=o.id WHERE @p0=1 OR o.customer=@p1 ORDER BY o.id DESC
            """, role != "Customer", uid);
        var lines = db.ExecuteReader("""
            SELECT l.*,m.name FROM OrderItem l JOIN MenuItem m ON m.id=l.item
            JOIN Orders o ON o.id=l.ord WHERE @p0=1 OR o.customer=@p1
            """, role != "Customer", uid).ToLookup(l => (int)l["ord"]!);
        foreach (var order in orders) order["lines"] = lines[(int)order["id"]!].ToArray();
        result["orders"] = orders;
        return result;
    }
    #endregion
}

internal class RuleException(string message) : Exception(message);
