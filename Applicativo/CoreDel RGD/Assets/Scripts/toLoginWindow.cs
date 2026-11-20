using UnityEngine;
using UnityEngine.SceneManagement;

public class userProfile : MonoBehaviour
{
    private void OnMouseDown()
    {
        SceneManager.LoadScene("loginWindow");
    }
}