using Microsoft.Data.Sqlite;

using var conn = new SqliteConnection("Data Source=:memory:");
conn.Open();

// Setup: Users table with two users
using (var setup = conn.CreateCommand())
{
    setup.CommandText = @"
        CREATE TABLE Users (Id INTEGER PRIMARY KEY, Username TEXT, Password TEXT);
        INSERT INTO Users (Username, Password) VALUES ('admin', 'admin123');
        INSERT INTO Users (Username, Password) VALUES ('ram',   'ram@456');";
    setup.ExecuteNonQuery();
}

// VULNERABLE: input is concatenated into the SQL text
bool LoginVulnerable(string username, string password)
{
    string sql = "SELECT COUNT(*) FROM Users WHERE Username = '" + username +
                 "' AND Password = '" + password + "'";
    Console.WriteLine("   SQL executed: " + sql);

    using var cmd = conn.CreateCommand();
    cmd.CommandText = sql;
    long count = (long)cmd.ExecuteScalar()!;
    return count > 0;
}

// SAFE: parameterized query
bool LoginSafe(string username, string password)
{
    string sql = "SELECT COUNT(*) FROM Users WHERE Username = @username AND Password = @password";
    Console.WriteLine("   SQL executed: " + sql);

    using var cmd = conn.CreateCommand();
    cmd.CommandText = sql;
    cmd.Parameters.AddWithValue("@username", username);
    cmd.Parameters.AddWithValue("@password", password);
    long count = (long)cmd.ExecuteScalar()!;
    return count > 0;
}

var tests = new (string User, string Pass, string Label)[]
{
    ("admin",       "admin123",    "Normal valid login"),
    ("admin' --",   "wrong",       "Attack 1: comment out the password check"),
    ("' OR '1'='1", "' OR '1'='1", "Attack 2: always-true condition"),
    ("admin",       "wrong",       "Normal invalid login"),
};

foreach (var t in tests)
{
    Console.WriteLine();
    Console.WriteLine($"=== {t.Label} ===");
    Console.WriteLine($"Input -> username: {t.User} | password: {t.Pass}");

    Console.WriteLine(" [Vulnerable - string concatenation]");
    Console.WriteLine("   Result: " + (LoginVulnerable(t.User, t.Pass) ? "LOGIN SUCCESS" : "Login failed"));

    Console.WriteLine(" [Safe - parameterized query]");
    Console.WriteLine("   Result: " + (LoginSafe(t.User, t.Pass) ? "LOGIN SUCCESS" : "Login failed"));
}

Console.WriteLine();
Console.WriteLine("Concatenation: input becomes part of the SQL text, so ' and -- change the query.");
Console.WriteLine("Parameters: SQL and values are sent separately; the value is only ever data.");
Console.ReadKey();