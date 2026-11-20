using UnityEngine;

public class introLightMove : MonoBehaviour
{
    public introLogoMove logoMove;
    private float speed = 5.5f;

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.right * (speed * Time.deltaTime);

        if (transform.position.x >= 10f)
        {
            if (logoMove != null)
            {
                logoMove.spostaLogo();
            }
            else
            {
                Debug.LogError("Errore: script non funzionante");
            }
            enabled = false; // Disabilita questo script dopo aver spostato il logo
        }
    }
}
