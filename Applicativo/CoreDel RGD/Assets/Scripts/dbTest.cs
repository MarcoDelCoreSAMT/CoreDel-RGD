using System.IO;
using UnityEngine;
using SQLitePCL;

public class dbTest : MonoBehaviour
{
    SQLitePCL.Batteries_V2.Init();

    void Start()
    {
        Debug.Log("Script di test funzionante");
        Debug.Log("Programma avviato");
    }
}
