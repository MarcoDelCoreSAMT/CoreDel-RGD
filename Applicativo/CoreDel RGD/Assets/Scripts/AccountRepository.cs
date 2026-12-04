using Microsoft.Data.Sqlite;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using UnityEngine.SceneManagement;

public class AccountRepository
{
    private const int Iterazioni = 10000; // Numero di iterazioni per PBKDF2
    private readonly string connectionString;

    public AccountRepository(string dbPath)
    {
        connectionString = $"Data Source={dbPath}";
        using var c = new SqliteConnection(connectionString);
        c.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = @"CREATE TABLE IF NOT EXISTS accountsList (id INTEGER PRIMARY KEY AUTOINCREMENT, username TEXT NOT NULL UNIQUE COLLATE NOCASE, passwordHash BLOB NOT NULL, salt BLOB NOT NULL, crediti INTEGER NOT NULL DEFAULT 1000);";
        cmd.ExecuteNonQuery();
    }

    private static byte[] Hash(string password, byte[] salt)
    {
        using var kdf = new Rfc2898DeriveBytes(password, salt, Iterazioni, HashAlgorithmName.SHA256);
        return kdf.GetBytes(32);
    }

    public bool Registra(string username, string password, out string errore)
    {
        errore = null;
        username = username.Trim();
        if ((username.Length < 3) || (string.IsNullOrEmpty(username)))
        {
            errore = "Username troppo corto (min. 3 caratteri).";
            return false;
        }
        if ((password.Length < 8) || (string.IsNullOrEmpty(password)))
        {
            errore = "Password troppo corta (min. 8 caratteri).";
            return false;
        }

        byte[] salt = new byte[16];
        using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);

        try 
        {
            using var c = new SqliteConnection(connectionString);
            c.Open();
            using var cmd = c.CreateCommand();
            cmd.CommandText = "INSERT INTO accountsList (username, passwordHash, salt) VALUES (@u, @h, @s);";
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@h", Hash(password, salt));
            cmd.Parameters.AddWithValue("@s", salt);
            cmd.ExecuteNonQuery();
            return true;
        } 
        catch 
        {
            errore = "Username già esistente.";
            return false;
        }
    }

    public bool Login(string username, string password) 
    {
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) return false;

        using var c = new SqliteConnection(connectionString);
        c.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT passwordHash, salt FROM accountsList WHERE username = @u;";
        cmd.Parameters.AddWithValue("@u", username.Trim());
        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return false;

        byte[] hashDb = (byte[])reader["passwordHash"];
        byte[] salt = (byte[])reader["salt"];
        return CryptographicOperations.FixedTimeEquals(hashDb, Hash(password, salt));
    }

    public class AccountInfo
    {
        public string Username;
        public int Crediti;
    }

    public AccountInfo ReadUserDetails(string username)
    {
        using var c = new SqliteConnection(connectionString);
        c.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT username, email, crediti FROM accountsList WHERE username = @u;";
        cmd.Parameters.AddWithValue("@u", username);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        return new AccountInfo
        {
            Username = r.GetString(0),
            Crediti = r.GetInt32(2)
        };
    }

    // Check se account esiste già
    public bool UserExist(string username)
    {
        using var c = new SqliteConnection(connectionString);
        c.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT 1 FROM accountsList WHERE username = @u;";
        cmd.Parameters.AddWithValue("@u", username);
        return cmd.ExecuteScalar() != null;
    }
}
