using UnityEditor.Search;
using UnityEngine;
using UnityEngine.UIElements;

public class cornerMenu : MonoBehaviour
{

    void OnMouseDown()
    {
        ShowMenu(GameObject.Find("Canvas").GetComponent<Collider2D>());
    }

    void ShowMenu(Collider2D collision)
    {
        GameObject menu = GameObject.Find("Canvas");
        if (menu != null)
        {
            menu.SetActive(!menu.activeSelf);
            menu.transform.parent = collision.transform;
        }
        else
        {
            Debug.LogWarning("Canvas not found in the scene.");
        }
    }
}
