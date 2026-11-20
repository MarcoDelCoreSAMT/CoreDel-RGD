using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.SceneManagement;

public class introLogoMove : MonoBehaviour
{
    private float speed = 1.5f;
    private bool logoMoving = false;

    public void spostaLogo()
    {
        logoMoving = true;
    }

    public void toMainMenu() 
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, 1.5f);
        Debug.Log("Logo fermo, carico la scena MainMenu");
        SceneManager.LoadScene("MainMenu");
    }

    void Update()
    {
        if (logoMoving)
        {
            transform.position += Vector3.forward * (speed * Time.deltaTime);

            if (transform.position.z >= 1.5f)
            {
                logoMoving = false;
                toMainMenu();
            }
        } 
    }

}

