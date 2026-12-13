using Microsoft.Data.SqlClient;
using System.Data;
using System.Globalization;

namespace DBapplication;

// One connection and one transaction for each application operation.
internal sealed class DBManager : IDisposable
{
    private readonly SqlConnection connection;
    private readonly SqlTransaction transaction;

    internal static string ConnectionString
    {
        get
        {
            string? value = System.Configuration.ConfigurationManager.ConnectionStrings["GalabDB"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(value)) throw new InvalidOperationException("Missing GalabDB in App.config.");
            var options = new SqlConnectionStringBuilder(value);
            if (options.InitialCatalog != "GalabTeam7Course") throw new InvalidOperationException("GalabDB must target GalabTeam7Course.");
            return options.ConnectionString;
        }
    }

    internal DBManager()
    {
        connection = new SqlConnection(ConnectionString);
        try
        {
            connection.Open();
            transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        }
        catch { connection.Dispose(); throw; }
    }

    internal void Commit() => transaction.Commit();

    public void Dispose()
    {
        // Disposing an uncommitted transaction rolls back all changes.
        transaction.Dispose();
        connection.Dispose();
    }

    internal static bool HasAdministrator()
    {
        using var db = new DBManager();
        return Convert.ToInt32(db.ExecuteScalar("SELECT COUNT(*) FROM [User] WHERE role='Admin'")) > 0;
    }

    internal static string Resource(string name)
    {
        using var stream = typeof(DBManager).Assembly.GetManifestResourceStream("DBapplication." + name)
            ?? throw new FileNotFoundException(name);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    internal static void Initialize()
    {
        var server = new SqlConnectionStringBuilder(ConnectionString) { InitialCatalog = "master" };
        using (var master = new SqlConnection(server.ConnectionString))
        {
            master.Open();
            using var create = new SqlCommand("IF DB_ID(N'GalabTeam7Course') IS NULL EXEC(N'CREATE DATABASE [GalabTeam7Course]');", master);
            create.ExecuteNonQuery();
        }
        using var db = new DBManager();
        if (db.ExecuteScalar("SELECT OBJECT_ID('dbo.Orders', 'U')") is DBNull)
        {
            db.ExecuteNonQuery(Resource("Schema.sql"));
            db.ExecuteNonQuery(Resource("Seed.sql"));
        }
        db.Commit();
    }

    SqlCommand Command(string sql, object[] args)
    {
        var cmd = new SqlCommand(sql, connection, transaction);
        for (int i = 0; i < args.Length; i++)
            cmd.Parameters.AddWithValue("@p" + i, args[i]);
        return cmd;
    }

    internal int ExecuteNonQuery(string sql, params object[] args)
    {
        using var cmd = Command(sql, args);
        return cmd.ExecuteNonQuery();
    }

    internal object? ExecuteScalar(string sql, params object[] args)
    {
        using var cmd = Command(sql, args);
        return cmd.ExecuteScalar();
    }

    internal int InsertAndGetId(string sql, params object[] args)
    {
        using var cmd = Command(sql + "; SELECT CONVERT(int,SCOPE_IDENTITY());", args);
        return (int)cmd.ExecuteScalar()!;
    }

    internal List<Dictionary<string, object?>> ExecuteReader(string sql, params object[] args)
    {
        using var cmd = Command(sql, args);
        using var reader = cmd.ExecuteReader();
        var result = new List<Dictionary<string, object?>>();
        while (reader.Read())
        {
            var row = new Dictionary<string, object?>();
            for (int i = 0; i < reader.FieldCount; i++)
                row[reader.GetName(i)] = reader.GetValue(i) switch
                {
                    DBNull => null,
                    DateTime dt => dt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                    var value => value
                };
            result.Add(row);
        }
        return result;
    }
}
