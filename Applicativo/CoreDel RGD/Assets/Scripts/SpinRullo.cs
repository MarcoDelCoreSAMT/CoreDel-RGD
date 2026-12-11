using System.Collections;
using UnityEngine;

public class SpinRullo : MonoBehaviour
{
    [SerializeField] int nSimboli = 5;
    [SerializeField] float offsetGradi = 0f;     // angolo (Y) in cui il simbolo 0 guarda la camera
    [SerializeField] float velocita = 500f;      // gradi/secondo
    [SerializeField] float durata = 2f;
    [SerializeField] float frenata = 1.2f;

    public bool IsSpinning { get; private set; }

    public IEnumerator GiraVerso(int indice, float extra = 0f)
    {
        IsSpinning = true;
        for (float t = 0; t < durata; t += Time.deltaTime)
        {
            transform.Rotate(0, velocita * Time.deltaTime, 0, Space.Self);
            yield return null;
        }

        float partenza = transform.localEulerAngles.y;
        float target = offsetGradi + indice * (360f / nSimboli);
        float fine = partenza + 360f + Mathf.Repeat(target - partenza, 360f);

        for (float t = 0; t < 1f; t += Time.deltaTime / frenata)
        {
            float k = 1f - Mathf.Pow(1f - t, 3f);
            
            yield return null;
        }
        
        IsSpinning = false;
    }
}