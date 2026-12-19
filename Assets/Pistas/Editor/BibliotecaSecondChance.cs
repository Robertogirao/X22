using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace PistasModulares
{
    [CreateAssetMenu(fileName = "Second Chance", menuName = "Pistas/Biblioteca de Second Chance")]
    public sealed class BibliotecaSecondChance : ScriptableObject
    {
        internal const string GuidPadrao = "cb5e480bce9c4e2696ca9525ab4e8717";
        internal const string PastaReservada = "Assets/Pistas/Quadros Second Chance/";

        [Serializable]
        private sealed class QuadroDaRepescagem
        {
            public bool disponivel = true;
            public SceneAsset cena;
            public int minimo = 2;
            public int maximo = TesteDaPista.MaximoDeBolinhas;
        }

        [SerializeField] private bool disponivel = true;
        [SerializeField] private List<QuadroDaRepescagem> quadros = new List<QuadroDaRepescagem>();

        internal static BibliotecaSecondChance Padrao => AssetDatabase.LoadAssetAtPath<BibliotecaSecondChance>(
            AssetDatabase.GUIDToAssetPath(GuidPadrao));

        // Até os cadastros desativados ficam reservados, como nas bibliotecas elementais.
        internal static HashSet<string> CenasReservadas() => new HashSet<string>(
            AssetDatabase.FindAssets("t:BibliotecaSecondChance")
                .Select(g => AssetDatabase.LoadAssetAtPath<BibliotecaSecondChance>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(b => b != null && b.quadros != null)
                .SelectMany(b => b.quadros).Where(q => q != null && q.cena != null)
                .Select(q => AssetDatabase.GetAssetPath(q.cena)), StringComparer.OrdinalIgnoreCase);

        private static HashSet<string> CenasElementais() => new HashSet<string>(
            AssetDatabase.FindAssets("t:CatalogoDeElementos")
                .Select(g => AssetDatabase.LoadAssetAtPath<CatalogoDeElementos>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(c => c != null).SelectMany(c => c.CenasReservadas()), StringComparer.OrdinalIgnoreCase);

        private static bool PastaProibida(string caminho) =>
            caminho.StartsWith(CatalogoDeElementos.PastaReservada, StringComparison.OrdinalIgnoreCase) ||
            caminho.StartsWith("Assets/Pistas/Quadros PNG/", StringComparison.OrdinalIgnoreCase);

        internal void Registrar(SceneAsset cena)
        {
            if (cena == null) throw new ArgumentException("Salve a cena antes de cadastrá-la.");
            string caminho = AssetDatabase.GetAssetPath(cena);
            if (PastaProibida(caminho) || CenasElementais().Contains(caminho))
                throw new ArgumentException("Escolha uma cena exclusiva do Second Chance, fora das bibliotecas elementais e de PNG.");
            quadros ??= new List<QuadroDaRepescagem>();
            var quadro = quadros.FirstOrDefault(q => q != null && q.cena == cena);
            if (quadro == null) quadros.Add(quadro = new QuadroDaRepescagem { cena = cena });
            quadro.disponivel = disponivel = true;
        }

        internal static string Adicionar(BibliotecaSecondChance biblioteca, List<PlanejadorDeEventos.Quadro> destino)
        {
            if (biblioteca == null)
                return "Biblioteca do Second Chance ausente. Selecione uma em Torneio > Second Chance > Biblioteca de quadros.";
            if (!biblioteca.disponivel)
                return "A biblioteca do Second Chance está desativada.";
            var elementais = CenasElementais();
            var vistas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var erros = new List<string>();
            int adicionados = 0;
            foreach (var q in biblioteca.quadros ?? Enumerable.Empty<QuadroDaRepescagem>())
            {
                if (q == null || !q.disponivel) continue;
                string caminho = q.cena == null ? null : AssetDatabase.GetAssetPath(q.cena);
                string erro;
                if (q.minimo < 2 || q.maximo > TesteDaPista.MaximoDeBolinhas || q.minimo > q.maximo)
                    erro = "limites inválidos; use de 2 a 100 participantes";
                else if (string.IsNullOrEmpty(caminho)) erro = "cena ausente";
                else if (!vistas.Add(caminho)) erro = "cena duplicada";
                else if (PastaProibida(caminho) || elementais.Contains(caminho) ||
                    destino.Any(c => string.Equals(c.Caminho, caminho, StringComparison.OrdinalIgnoreCase)))
                    erro = "a cena deve pertencer exclusivamente ao Second Chance";
                else erro = ConferirCena(caminho);
                if (erro != null) erros.Add((q.cena != null ? q.cena.name : "Quadro sem cena") + " (" + erro + ")");
                else
                {
                    destino.Add(new PlanejadorDeEventos.Quadro { Nome = q.cena.name, Caminho = caminho,
                        Minimo = q.minimo, Maximo = q.maximo, SecondChance = true });
                    adicionados++;
                }
            }
            if (erros.Count > 0) return "Fora do sorteio do Second Chance — " + string.Join(", ", erros) + ".";
            return adicionados > 0 ? null : "A biblioteca do Second Chance está vazia ou sem quadros ativos. Cadastre suas cenas antes de iniciar a repescagem.";
        }

        private static string ConferirCena(string caminho)
        {
            UnityEngine.SceneManagement.Scene cena = default;
            try
            {
                cena = EditorSceneManager.OpenPreviewScene(caminho);
                if (!cena.IsValid() || !cena.isLoaded) return "não foi possível abrir a cena";
                GameObject[] raizes = cena.GetRootGameObjects();
                if (raizes.SelectMany(r => r.GetComponentsInChildren<TesteDaPista>()).Count(t => t.Configurada) != 1)
                    return "é necessário um único Teste da pista ativo com modelo e largada";
                if (raizes.SelectMany(r => r.GetComponentsInChildren<MonoBehaviour>(true)).Any(c => c != null &&
                    (CatalogoDeElementos.Elementos.Any(e => c.GetType().Name == "Arena" + e[0] + e.Substring(1).ToLowerInvariant()) ||
                    c is PecaFire || c is PecaWater || c is PecaIce)))
                    return "use uma cena sem ambientes ou peças das etapas elementais";
                if (!raizes.SelectMany(r => r.GetComponentsInChildren<Chegada>()).Any(c => c.isActiveAndEnabled &&
                    c.GetComponents<Collider2D>().Any(col => col.enabled && col.isTrigger)))
                    return "falta uma chegada ativa com gatilho";
                if (!raizes.SelectMany(r => r.GetComponentsInChildren<Camera>()).Any(c => c.isActiveAndEnabled && c.CompareTag("MainCamera")))
                    return "falta uma câmera principal ativa";
                return null;
            }
            catch (Exception erro) { return erro.Message; }
            finally { if (cena.IsValid()) EditorSceneManager.ClosePreviewScene(cena); }
        }
    }
}
