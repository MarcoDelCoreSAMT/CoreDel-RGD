using UnityEngine;

public class signClick : MonoBehaviour
{
    public AccountSave accountSave;

    public void OnMouseDown()
    {
        accountSave.SignClick();
    }
}
