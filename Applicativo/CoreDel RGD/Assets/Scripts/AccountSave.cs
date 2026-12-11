using System.Collections;
using System.IO;
using TMPro;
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

    public static AccountRepository Accounts =>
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

    public void SignClick()
    {
        if (!CheckField()) return;
        bool ok = Accounts.Registra(usernameInput.text, passwordInput.text, out string errore);
        Mostra(ok ? "Account creato! Riavvio..." : errore);
        if (ok) StartCoroutine(CaricaDopo("Intro", 2f));
    }

    public void LogClick()
    {
        if (!CheckField()) return;
        string utente = usernameInput.text.Trim();

        if (Accounts.Login(utente, passwordInput.text))
        {
            // nome come scritto nel database (maiuscole comprese)
            Sessione.Accesso(Accounts.ReadUserDetails(utente).Username);
            Mostra("Accesso effettuato");
            StartCoroutine(CaricaDopo("MainMenu", 2f));
        }
        else
        {
            Mostra("Credenziali errate o assenti");
            StartCoroutine(CancellaMessaggio(2f));
        }
    }

    private IEnumerator CaricaDopo(string scena, float secondi)
    {
        yield return new WaitForSeconds(secondi);
        SceneManager.LoadScene(scena);
    }

    private IEnumerator CancellaMessaggio(float secondi)
    {
        yield return new WaitForSeconds(secondi);
        if (messaggio != null) messaggio.text = "";
    }
}
