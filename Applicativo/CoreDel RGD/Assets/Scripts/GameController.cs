using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] SpinRullo[] rulli;                         // 5 rulli, da sinistra a destra
    [SerializeField] TMP_Text txtCrediti, txtPuntata, txtEsito, txtCooldown, txtBonus, txtGiri;
    [SerializeField] AudioSource jingleVittoria;
    [SerializeField] int[] puntate = { 10, 20, 50, 100 };
    [SerializeField] float cooldown = 3f;
    [SerializeField] int giriMaxGiornalieri = 100;

    readonly SlotEngine engine = new SlotEngine();
    readonly Dictionary<TipoBonus, int> inventario = new Dictionary<TipoBonus, int>();
    readonly HashSet<TipoBonus> armati = new HashSet<TipoBonus>();

    int crediti = 1000, giriOggi, indicePuntata, rulloDaBloccare = -1;
    bool inCorso;
    float fineCooldown;

    string Utente => Sessione.LoggedIn ? Sessione.Username : null;   // null = ospite, non salva

    void Start()
    {
        foreach (TipoBonus b in System.Enum.GetValues(typeof(TipoBonus))) inventario[b] = 0;

        if (Utente != null)
        {
            var repo = AccountSave.Accounts;
            crediti = repo.GetCrediti(Utente);
            giriOggi = repo.GiriOggi(Utente);
            foreach (var kv in repo.GetBonus(Utente)) inventario[kv.Key] = kv.Value;
        }
        txtEsito.text = "";
        Aggiorna();
    }

    void Update()
    {
        float resto = fineCooldown - Time.time;
        txtCooldown.text = (!inCorso && resto > 0f) ? $"Pausa: {resto:0.0}s" : "";
    }

    // ---------- chiamati dai bottoni ----------
    public void CambiaPuntata(int delta)
    {
        if (inCorso) return;
        indicePuntata = Mathf.Clamp(indicePuntata + delta, 0, puntate.Length - 1);
        Aggiorna();
    }

    public void Arma(TipoBonus b)
    {
        if (inCorso) return;
        if (armati.Remove(b))                                   // secondo click = disarma
        {
            if (b == TipoBonus.BloccaRullo) rulloDaBloccare = -1;
        }
        else if (inventario[b] <= 0) { txtEsito.text = "Non possiedi questo bonus"; return; }
        else if (b == TipoBonus.BloccaRullo && engine.Ultimo == null)
        { txtEsito.text = "Fai prima un giro"; return; }
        else
        {
            armati.Add(b);
            if (b == TipoBonus.BloccaRullo) txtEsito.text = "Clicca il rullo da bloccare";
        }
        Aggiorna();
    }

    public void ScegliRullo(int indice)                         // chiamato da RulloClick
    {
        if (inCorso || !armati.Contains(TipoBonus.BloccaRullo)) return;
        rulloDaBloccare = indice;
        txtEsito.text = $"Rullo {indice + 1} bloccato";
    }

    public void Compra(TipoBonus b)
    {
        if (inCorso) return;
        int costo = CatalogoBonus.Costo(b);
        if (crediti < costo) { txtEsito.text = "Crediti insufficienti"; return; }
        if (Utente != null && !AccountSave.Accounts.AcquistaBonus(Utente, b, costo))
        { txtEsito.text = "Acquisto non riuscito"; return; }

        crediti -= costo;
        inventario[b]++;
        txtEsito.text = "Acquistato: " + CatalogoBonus.Nome(b);
        Aggiorna();
    }

    public void Gira()
    {
        int puntata = puntate[indicePuntata];
        if (inCorso || Time.time < fineCooldown) return;
        if (crediti < puntata) { txtEsito.text = "Crediti insufficienti"; return; }
        if (giriOggi >= giriMaxGiornalieri) { txtEsito.text = "Limite giornaliero raggiunto, torna domani"; return; }
        if (armati.Contains(TipoBonus.BloccaRullo) && rulloDaBloccare < 0)
        { txtEsito.text = "Scegli il rullo da bloccare"; return; }

        StartCoroutine(Giro(puntata));
    }

    IEnumerator Giro(int puntata)
    {
        inCorso = true;
        txtEsito.text = "";

        Esito e = engine.Gira(puntata,
            armati.Contains(TipoBonus.BloccaRullo) ? rulloDaBloccare : -1,
            armati.Contains(TipoBonus.Moltiplicatore),
            armati.Contains(TipoBonus.Rimborso));

        // salvataggio PRIMA dell'animazione: chiudere il gioco a metà giro non annulla la perdita
        crediti += e.Netto;
        giriOggi++;
        foreach (var b in armati) inventario[b]--;
        if (Utente != null)
        {
            var repo = AccountSave.Accounts;
            repo.SetCrediti(Utente, crediti);
            repo.RegistraGiro(Utente);
            foreach (var b in armati) repo.CambiaBonus(Utente, b, -1);
        }
        armati.Clear();
        rulloDaBloccare = -1;

        for (int i = 0; i < rulli.Length; i++)
            StartCoroutine(rulli[i].GiraVerso(e.Rulli[i], i * 0.35f));   // stop sfalsato, uguale per ogni esito

        bool fermi = false;
        while (!fermi)
        {
            fermi = true;
            foreach (var r in rulli) if (r.IsSpinning) fermi = false;
            yield return null;
        }

        if (e.Netto > 0)
        {
            txtEsito.text = $"Hai guadagnato {e.Netto} crediti!";
            if (jingleVittoria != null) jingleVittoria.Play();           // solo con guadagno netto reale
        }
        else if (e.Vincita > 0) txtEsito.text = "Puntata recuperata, nessun guadagno";
        else txtEsito.text = "Nessuna vincita";

        Aggiorna();
        fineCooldown = Time.time + cooldown;
        inCorso = false;
    }

    void Aggiorna()
    {
        txtCrediti.text = "Crediti: " + crediti;
        txtPuntata.text = "Puntata (bet): " + puntate[indicePuntata];
        txtGiri.text = $"Spin effettuati: {giriOggi}/{giriMaxGiornalieri}";

        var s = new System.Text.StringBuilder();
        foreach (TipoBonus b in System.Enum.GetValues(typeof(TipoBonus)))
            s.Append($"{CatalogoBonus.Nome(b)} x{inventario[b]}{(armati.Contains(b) ? " [ATTIVO]" : "")}\n");
        txtBonus.text = s.ToString();
    }
}