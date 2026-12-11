using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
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
        cmd.CommandText = @"CREATE TABLE IF NOT EXISTS accountsList (id INTEGER PRIMARY KEY AUTOINCREMENT, username TEXT NOT NULL UNIQUE COLLATE NOCASE, passwordHash BLOB NOT NULL, salt BLOB NOT NULL, crediti INTEGER NOT NULL DEFAULT 1000); CREATE TABLE IF NOT EXISTS bonusPosseduti (username TEXT NOT NULL, bonus TEXT NOT NULL, quantita INTEGER NOT NULL DEFAULT 0, PRIMARY KEY (username, bonus)); CREATE TABLE IF NOT EXISTS statoGioco (username TEXT PRIMARY KEY, giriOggi INTEGER NOT NULL DEFAULT 0, dataGiri TEXT NOT NULL);";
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
        username = (username ?? "").Trim();
        if (username.Length < 3) 
        {
            errore = "Username troppo corto (min. 3 caratteri).";
            return false; 
        }
        if (string.IsNullOrEmpty(password) || password.Length < 8) 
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
        catch (SqliteException e) when (e.SqliteErrorCode == 19)   // UNIQUE violata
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
        cmd.CommandText = "SELECT username, crediti FROM accountsList WHERE username = @u;";
        cmd.Parameters.AddWithValue("@u", username);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        return new AccountInfo
        {
            Username = r.GetString(0),
            Crediti = r.GetInt32(1)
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

    public int GetCrediti(string username)
    {
        using var c = new SqliteConnection(connectionString);
        c.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT crediti FROM accountsList WHERE username = @u;";
        cmd.Parameters.AddWithValue("@u", username);
        object r = cmd.ExecuteScalar();
        return r == null ? 0 : System.Convert.ToInt32(r);
    }

    public void SetCrediti(string username, int crediti)
    {
        using var c = new SqliteConnection(connectionString);
        c.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "UPDATE accountsList SET crediti = @n WHERE username = @u;";
        cmd.Parameters.AddWithValue("@n", crediti);
        cmd.Parameters.AddWithValue("@u", username);
        cmd.ExecuteNonQuery();
    }

    public Dictionary<TipoBonus, int> GetBonus(string username)
    {
        var d = new Dictionary<TipoBonus, int>();
        using var c = new SqliteConnection(connectionString);
        c.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT bonus, quantita FROM bonusPosseduti WHERE username = @u;";
        cmd.Parameters.AddWithValue("@u", username);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            if (System.Enum.TryParse(r.GetString(0), out TipoBonus b)) d[b] = r.GetInt32(1);
        return d;
    }

    public void CambiaBonus(string username, TipoBonus bonus, int delta)
    {
        using var c = new SqliteConnection(connectionString);
        c.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = @"INSERT INTO bonusPosseduti (username, bonus, quantita) VALUES (@u, @b, @d)
                        ON CONFLICT(username, bonus) DO UPDATE SET quantita = quantita + @d;";
        cmd.Parameters.AddWithValue("@u", username);
        cmd.Parameters.AddWithValue("@b", bonus.ToString());
        cmd.Parameters.AddWithValue("@d", delta);
        cmd.ExecuteNonQuery();
    }

    // Acquisto atomico: o scala i crediti && aggiunge il bonus, oppure non fa nulla
    public bool AcquistaBonus(string username, TipoBonus bonus, int costo)
    {
        using var c = new SqliteConnection(connectionString);
        c.Open();
        using var tx = c.BeginTransaction();

        using (var cmd = c.CreateCommand())
        {
            cmd.Transaction = tx;
            cmd.CommandText = "UPDATE accountsList SET crediti = crediti - @c WHERE username = @u AND crediti >= @c;";
            cmd.Parameters.AddWithValue("@c", costo);
            cmd.Parameters.AddWithValue("@u", username);
            if (cmd.ExecuteNonQuery() == 0) return false;   // crediti insufficienti: rollback automatico
        }
        using (var cmd = c.CreateCommand())
        {
            cmd.Transaction = tx;
            cmd.CommandText = @"INSERT INTO bonusPosseduti (username, bonus, quantita) VALUES (@u, @b, 1)
                            ON CONFLICT(username, bonus) DO UPDATE SET quantita = quantita + 1;";
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@b", bonus.ToString());
            cmd.ExecuteNonQuery();
        }
        tx.Commit();
        return true;
    }

    public int GiriOggi(string username)
    {
        using var c = new SqliteConnection(connectionString);
        c.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT giriOggi FROM statoGioco WHERE username = @u AND dataGiri = @d;";
        cmd.Parameters.AddWithValue("@u", username);
        cmd.Parameters.AddWithValue("@d", System.DateTime.Now.ToString("yyyy-MM-dd"));
        object r = cmd.ExecuteScalar();
        return r == null ? 0 : System.Convert.ToInt32(r);
    }

    public void RegistraGiro(string username)
    {
        using var c = new SqliteConnection(connectionString);
        c.Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = @"INSERT INTO statoGioco (username, giriOggi, dataGiri) VALUES (@u, 1, @d)
                        ON CONFLICT(username) DO UPDATE SET
                            giriOggi = CASE WHEN dataGiri = @d THEN giriOggi + 1 ELSE 1 END,
                            dataGiri = @d;";
        cmd.Parameters.AddWithValue("@u", username);
        cmd.Parameters.AddWithValue("@d", System.DateTime.Now.ToString("yyyy-MM-dd"));
        cmd.ExecuteNonQuery();
    }
}
