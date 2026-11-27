using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class spawnSelector : MonoBehaviour
{
    // Riferimento al prefab
    public GameObject btnPrefab;
    public GameObject Avatar;
    public GameObject sliderVolume;
    public GameObject txtPfData;

    // static per evitare di sovrascrivere lo stato quando si clicca su un altro oggetto
    private static string tagActive = "";

    private static List<GameObject> createdGameObj = new List<GameObject>();

    private static GameObject spawnedButton = null;
    private static GameObject spawnedAvatar = null;
    private static GameObject spawnedSlider = null;
    private static GameObject spawnedDetData = null;

    private void OnMouseDown()
    {
        Mostra(GetComponent<Collider2D>());
    }

    private void CreaBtn(string testo, string hexColore, Vector3 btnLocated)
    {
        spawnedButton = Instantiate(btnPrefab, btnLocated, Quaternion.identity);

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

    private void txtData(string testo, string hexColore, Vector3 dataLocated)
    {   
        spawnedDetData = Instantiate(txtPfData, dataLocated, Quaternion.identity);

        createdGameObj.Add(spawnedDetData);

        if (spawnedButton != null)
        {
            TMP_Text txtPfData = spawnedButton.GetComponentInChildren<TMP_Text>();
            if (txtPfData != null)
            {
                txtPfData.text = testo;

                Material matTxtData = txtPfData.fontMaterial;
                Color coloreFinale = ColorUtility.TryParseHtmlString(hexColore, out Color parsedColor) ? parsedColor : Color.red;
                matTxtData.SetColor("_FaceColor", coloreFinale);
                matTxtData.SetColor("_OutlineColor", Color.black);
            }
        }
    }

    private void showAvatar()
    {
        if (spawnedAvatar == null)
        {
            spawnedAvatar = Instantiate(Avatar, new Vector3(7.5f, 2.2f, -1), Quaternion.identity);
            createdGameObj.Add(spawnedAvatar);
        }
    }

    private void showSliderVolume(Vector3 sliderLocate)
    {
        if (spawnedSlider == null)
        {
            spawnedSlider = Instantiate(sliderVolume, sliderLocate, Quaternion.identity);
            createdGameObj.Add(spawnedSlider);
        }
    }

    void Mostra(Collider2D collision)
    {
        if (tagActive == collision.tag) return;

        ResetState();
        
        tagActive = collision.tag;

        if (collision.tag == "userDetails")
        {
            CreaBtn("Username:", "#969595", new Vector3(-0.5f, 2.59f, -1));
            CreaBtn("Mail:", "#969595", new Vector3(-0.5f, 1.59f, -1));
            CreaBtn("Change data", "#5C4F4A", new Vector3(6.35f, 0.589f, -1));
            showAvatar();

            txtData($"username.text", "#494848", new Vector3(11.75f, 0.25f, -1));
        }
        else if (collision.tag == "setInterface")
        {
            CreaBtn("Interface scale:", "#969595", new Vector3(-0.5f, 2.59f, -1));
            CreaBtn("Language:", "#969595", new Vector3(-0.5f, 1.59f, -1));
            CreaBtn("Confirm bonus", "#969595", new Vector3(-0.5f, 0.59f, -1));
        }
        else if (collision.tag == "audioSettings")
        {
            CreaBtn("Master Volume:", "#969595", new Vector3(-0.5f, 2.59f, -1));
            showSliderVolume(new Vector3(0f, 0f, -1));

            CreaBtn("Music Volume:", "#969595", new Vector3(-0.5f, 1.59f, -1));


            CreaBtn("SFX Volume:", "#969595", new Vector3(-0.5f, 0.59f, -1));

        }
        else if (collision.tag == "accessibilityBtnId")
        {
            CreaBtn("Text Size:", "#969595", new Vector3(-0.5f, 2.59f, -1));
            CreaBtn("High contrast:", "#969595", new Vector3(-0.5f, 1.59f, -1));
            CreaBtn("Colorblind set:", "#969595", new Vector3(-0.5f, 0.59f, -1));
        }
        else
        {
            tagActive = "";
        }
    }

    private void ResetState()
    {
        tagActive = "";

        // Lista oggetti creati
        foreach (GameObject obj in createdGameObj)
        {
            if (obj != null)
            {
                Destroy(obj);
            }
        }

        // Svuota la lista distruggendo oggetti
        createdGameObj.Clear();
    }

    private void Awake()
    {
        tagActive = "";
        createdGameObj.Clear();
        spawnedButton = spawnedAvatar = spawnedSlider = spawnedDetData = null;
    }
}
