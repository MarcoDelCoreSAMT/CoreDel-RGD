using UnityEngine;
using UnityEngine.SceneManagement;

public class btnDemo : MonoBehaviour
{
    private void OnMouseDown()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
