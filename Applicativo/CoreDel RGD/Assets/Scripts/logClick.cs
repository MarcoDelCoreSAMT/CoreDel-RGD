using UnityEngine;

public class logClick : MonoBehaviour
{
    public AccountSave accountSave;

    public void OnMouseDown()
    {
        accountSave.LogClick();
    }
}

