using UnityEngine;

public static class Sessione
{
    private const string Key = "currentUser";

    public static string Username => PlayerPrefs.GetString(Key, "");
    public static bool LoggedIn => Username != "";

    public static void Accesso(string username)
    {
        PlayerPrefs.SetString(Key, username);
        PlayerPrefs.Save();
    }

    public static void Logout()
    {
        PlayerPrefs.DeleteKey(Key);
    }
}
