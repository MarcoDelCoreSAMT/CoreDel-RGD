public enum TipoBonus { BloccaRullo, Moltiplicatore, Rimborso }

public static class CatalogoBonus
{
    public static int Costo(TipoBonus b) => b switch
    {
        TipoBonus.BloccaRullo => 150,
        TipoBonus.Moltiplicatore => 100,
        TipoBonus.Rimborso => 60,
        _ => 0
    };

    public static string Nome(TipoBonus b) => b switch
    {
        TipoBonus.BloccaRullo => "Blocca rullo",
        TipoBonus.Moltiplicatore => "Vincita x2",
        TipoBonus.Rimborso => "Rimborso",
        _ => b.ToString()
    };
}

public class Esito
{
    public int[] Rulli;
    public int Puntata;
    public int Vincita;                 // crediti restituiti
    public int Netto => Vincita - Puntata;
}

public class SlotEngine
{
    public const int NRulli = 5;
    static readonly int[] Pesi = { 30, 25, 20, 15, 10 };           // simbolo 0 = comune ... 4 = raro
    static readonly int[][] Tabella =
    {
        new[] {  1,  2,  3,  5,   8 },   // 3 simboli uguali
        new[] {  3,  5,  8, 15,  30 },   // 4 uguali
        new[] { 10, 20, 40, 80, 150 },   // 5 uguali
    };

    readonly System.Random rng = new System.Random();
    public int[] Ultimo { get; private set; }

    public Esito Gira(int puntata, int rulloBloccato = -1, bool x2 = false, bool rimborso = false)
    {
        var r = new int[NRulli];
        for (int i = 0; i < NRulli; i++) r[i] = Estrai();
        if (rulloBloccato >= 0 && Ultimo != null) r[rulloBloccato] = Ultimo[rulloBloccato];
        Ultimo = r;

        int vincita = puntata * Moltiplicatore(r);
        if (x2 && vincita > 0) vincita *= 2;
        if (rimborso && vincita == 0) vincita = puntata / 2;

        return new Esito { Rulli = r, Puntata = puntata, Vincita = vincita };
    }

    int Estrai()
    {
        int tot = 0;
        foreach (int p in Pesi) tot += p;
        int x = rng.Next(tot);
        for (int i = 0; i < Pesi.Length; i++)
        {
            if (x < Pesi[i]) return i;
            x -= Pesi[i];
        }
        return 0;
    }

    static int Moltiplicatore(int[] r)
    {
        var conta = new int[Pesi.Length];
        foreach (int s in r) conta[s]++;
        for (int s = 0; s < conta.Length; s++)
            if (conta[s] >= 3) return Tabella[conta[s] - 3][s];
        return 0;
    }
}