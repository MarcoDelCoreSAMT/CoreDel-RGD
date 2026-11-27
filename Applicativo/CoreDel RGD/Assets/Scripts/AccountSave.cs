using System;
using System.IO;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AccountSave : MonoBehaviour
{
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] private TMP_Text messaggio;

    // Presente in C:\Users\ibv606\AppData\LocalLow\DefaultCompany\CoreDel RGD
    private AccountRepository repo;
    private AccountRepository Repo =>
        repo ??= new AccountRepository(Path.Combine(Application.persistentDataPath, "accounts.db"));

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
        Mostra(Repo.Registra(usernameInput.text, passwordInput.text, out string errore)
            ? "Account creato!" : errore);

        if (messaggio.text != errore) 
        {
            await Task.Delay(TimeSpan.FromSeconds(2f));
            SceneManager.LoadScene("Intro");
        }
    }

    public async void LogClick()
    {
        if (!CheckField()) return;
        Mostra(Repo.Login(usernameInput.text, passwordInput.text)
            ? "Accesso effettuato" : "Credenziali errate");

        await Task.Delay(TimeSpan.FromSeconds(2f));
        messaggio.text = "";
    }
}
