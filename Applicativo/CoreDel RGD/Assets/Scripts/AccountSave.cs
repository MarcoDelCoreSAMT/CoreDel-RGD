using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AccountSave : MonoBehaviour
{
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] private TMP_Text messaggio;

    // Presente in C:\Users\ibv606\AppData\LocalLow\DefaultCompany\CoreDel RGD
    private static AccountRepository repo;

    public static string DbFolder()
    {
        string dirDb = Application.isEditor ? Path.Combine(Application.dataPath, "..", "..", "..", "Database") : Path.Combine(Application.dataPath, "..", "Database");
            
        dirDb = Path.GetFullPath(dirDb);
        return dirDb;
    }

    private static AccountRepository Accounts =>
        repo ??= new AccountRepository(Path.Combine(DbFolder(), "accounts.db"));

    private bool CheckField()
    {
        if (usernameInput == null) { Debug.LogError("AccountSave: usernameInput non assegnato", this); return false; }
        if (passwordInput == null) { Debug.LogError("AccountSave: passwordInput non assegnato", this); return false; }
        return true;
    }

    private void Mostra(string testo)
    {
        if (messaggio != null) messaggio.text = testo;
        else Debug.Log(testo);
    }

    public async void SignClick()
    {
        if (!CheckField()) return;
        Mostra(Accounts.Registra(usernameInput.text, passwordInput.text, out string errore)
            ? "Account creato! Riavvio..." : errore);

        if (messaggio.text != errore) 
        {
            await Task.Delay(TimeSpan.FromSeconds(2f));
            SceneManager.LoadScene("Intro");
        }
    }

    public async void LogClick()
    {
        if (!CheckField()) return;
        Mostra(Accounts.Login(usernameInput.text, passwordInput.text)
            ? "Accesso effettuato" : "Credenziali errate o assenti");

        if (messaggio.text == "Accesso effettuato") 
        {
            await Task.Delay(TimeSpan.FromSeconds(2f));
            SceneManager.LoadScene("MainMenu");
        }

        await Task.Delay(TimeSpan.FromSeconds(2f));
        messaggio.text = "";
    }
}
