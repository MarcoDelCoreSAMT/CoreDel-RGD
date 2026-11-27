using System.IO;
using UnityEngine;

public class dbTest : MonoBehaviour
{

    void Start()
    {
        Debug.Log("Script di test funzionante");
        string saveFile = Path.Combine(Application.persistentDataPath, "save.json");
        Debug.Log("Programma avviato");
        File.WriteAllText(saveFile, "{\"level\":1}");
    }
}
