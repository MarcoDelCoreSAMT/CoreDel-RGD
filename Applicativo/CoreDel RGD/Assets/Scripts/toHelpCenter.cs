using UnityEngine;
using UnityEngine.SceneManagement;

public class toHelpCenter : MonoBehaviour
{
    private void OnMouseDown()
    {
        SceneManager.LoadScene("HelpScene");
    }
}
