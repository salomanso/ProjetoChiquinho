
using UnityEngine;

public static class ProgressoJogo2D
{
    public const int TotalFases = 2;

    public const string CenaMenu = "Menu_Principal";
    public const string CenaVitoria = "Vitoria";
    public const string CenaVitoriaFinal = "Vitoria_Final";
    public const string CenaDerrota = "Derrota";

    public static int FaseAtual { get; private set; } = 1;

    public static bool EhUltimaFase
    {
        get { return FaseAtual >= TotalFases; }
    }

    public static string NomeCenaFase(int numero)
    {
        switch (numero)
        {
            case 1:
                return "Fase1_tileMap";

            case 2:
                return "Fase2_tileMap";

            default:
                return "";
        }
    }

    public static void DefinirFaseAtual(int numero)
    {
        FaseAtual = Mathf.Clamp(numero, 1, TotalFases);
    }

    public static bool AtualizarPelaCena(string nomeCena)
    {
        for (int i = 1; i <= TotalFases; i++)
        {
            if (nomeCena == NomeCenaFase(i))
            {
                FaseAtual = i;
                return true;
            }
        }

        return false;
    }
}
