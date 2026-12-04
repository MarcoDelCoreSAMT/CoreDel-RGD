using System;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LogOutClick : MonoBehaviour
{
    [SerializeField] private TMP_Text logout;

    private async void OnMouseDown()
    {
        logout.text = "FATTO.";
        await Task.Delay(TimeSpan.FromSeconds(1f));
        Sessione.Logout();
        SceneManager.LoadScene("MainMenu");
    }
}
