using UnityEngine;
using UnityEngine.Events;

public enum TipoBottone { Evento, Bonus, Rullo }

public class ButtonAction : MonoBehaviour
{
    [SerializeField] TipoBottone tipo;

    [Header("Tipo = Evento")]
    [SerializeField] UnityEvent azione;

    [Header("Tipo = Bonus o Rullo")]
    [SerializeField] GameController controller;
    [SerializeField] TipoBonus bonus;
    [SerializeField] bool compra;
    [SerializeField] int indice;

    void OnMouseDown()
    {
        switch (tipo)
        {
            case TipoBottone.Evento:
                azione.Invoke();
                break;
            case TipoBottone.Bonus:
                if (compra) controller.Compra(bonus); else controller.Arma(bonus);
                break;
            case TipoBottone.Rullo:
                controller.ScegliRullo(indice);
                break;
        }
    }
}
