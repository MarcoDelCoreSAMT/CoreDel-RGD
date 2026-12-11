using System.Collections.Generic;
using TMPro;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.UIElements;

public class cornerMenu : MonoBehaviour
{
    public GameObject menuBurger;
    public GameObject menuBurgerIn;
    public GameObject MenuLaterale;
    public GameObject btnBurgerMenuPrefab;

    private static GameObject spawnedButton = null;

    private static List<GameObject> createdGameObj = new List<GameObject>();
    private static bool isMenuOpen = false;

    void OnMouseDown()
    {
        if (isMenuOpen)
        {
            CloseMenu();
        }
        else if (!isMenuOpen)
        {
            ShowMenu(GetComponent<Collider2D>());
        }
    }

    private void CreaBtn(string testo, string hexColore, Vector3 btnLocated)
    {
        spawnedButton = Instantiate(btnBurgerMenuPrefab, btnLocated, Quaternion.identity);

        createdGameObj.Add(spawnedButton);

        TMP_Text txtPrefab = spawnedButton.GetComponentInChildren<TMP_Text>();
        if (txtPrefab != null)
        {
            txtPrefab.text = testo;

            Material matTxt = txtPrefab.fontMaterial;
            Color coloreFinale = ColorUtility.TryParseHtmlString(hexColore, out Color parsedColor) ? parsedColor : Color.red;
            matTxt.SetColor("_FaceColor", coloreFinale);
            matTxt.SetColor("_OutlineColor", Color.black);
        }
    }

    void ShowMenu(Collider2D collision)
    {
        isMenuOpen = true;

        menuBurgerIn.SetActive(true);
        MenuLaterale.SetActive(true);
        CreaBtn("Impostazioni", "#969595", new Vector3(-6f, 7.25f, -5));
        CreaBtn("Negozio", "#969595", new Vector3(-6f, 6f, -5));
        CreaBtn("Inventario", "#969595", new Vector3(-6f, 4.75f, -5));
        CreaBtn("Classifiche", "#969595", new Vector3(-6f, 3.5f, -5));

        CreaBtn("ESCI", "#d10000", new Vector3(-6f, 1.5f, -5));

        menuBurger.SetActive(false);
    }

    void CloseMenu()
    {
        isMenuOpen = false;

        menuBurger.SetActive(true);

        menuBurgerIn.SetActive(false);
        MenuLaterale.SetActive(false);
        

        foreach (GameObject obj in createdGameObj)
        {
            if (obj != null)
            {
                Destroy(obj);
            }
        }
        createdGameObj.Clear();
    }

    private void Awake()
    {
        if (gameObject == menuBurger)
        {
            isMenuOpen = false;
            createdGameObj.Clear();
            spawnedButton = null;
        }
    }
}
