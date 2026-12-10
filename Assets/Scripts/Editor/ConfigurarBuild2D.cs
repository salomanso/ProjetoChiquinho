#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Adiciona ao Build as cenas do jogo na ordem certa.
/// Menu: Ferramentas > Jogo 2D > Adicionar cenas ao Build
/// </summary>
public static class ConfigurarBuild2D
{
    [MenuItem("Ferramentas/Jogo 2D/Adicionar cenas ao Build")]
    public static void AdicionarCenasAoBuild()
    {
        var nomesEsperados = new List<string> { ProgressoJogo2D.CenaMenu };

        for (int i = 1; i <= ProgressoJogo2D.TotalFases; i++)
        {
            nomesEsperados.Add(ProgressoJogo2D.NomeCenaFase(i));
        }

        nomesEsperados.Add(ProgressoJogo2D.CenaVitoria);
        nomesEsperados.Add(ProgressoJogo2D.CenaVitoriaFinal);
        nomesEsperados.Add(ProgressoJogo2D.CenaDerrota);

        // Mapeia nome da cena -> caminho no projeto.
        var caminhos = new Dictionary<string, string>();

        foreach (string guid in AssetDatabase.FindAssets("t:Scene", new[] { "Assets" }))
        {
            string caminho = AssetDatabase.GUIDToAssetPath(guid);
            string nome = Path.GetFileNameWithoutExtension(caminho);

            if (!caminhos.ContainsKey(nome))
            {
                caminhos.Add(nome, caminho);
            }
        }

        var cenas = new List<EditorBuildSettingsScene>();
        var faltando = new List<string>();

        foreach (string nome in nomesEsperados)
        {
            if (caminhos.TryGetValue(nome, out string caminho))
            {
                cenas.Add(new EditorBuildSettingsScene(caminho, true));
            }
            else
            {
                faltando.Add(nome);
            }
        }

        EditorBuildSettings.scenes = cenas.ToArray();

        Debug.Log("Cenas adicionadas ao Build: " + cenas.Count + ".");

        if (faltando.Count > 0)
        {
            Debug.LogWarning(
                "Cenas que ainda não existem no projeto: " + string.Join(", ", faltando)
            );
        }
    }
}
#endif
