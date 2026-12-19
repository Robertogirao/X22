using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Quadro = PistasModulares.PlanejadorDeEventos.Quadro;

namespace PistasModulares
{
    [CreateAssetMenu(fileName = "Elementos", menuName = "Pistas/Catálogo de elementos")]
    public sealed class CatalogoDeElementos : ScriptableObject
    {
        internal const string GuidPadrao = "02a71e4987dc4f7b85b34263c1b87d6d";
        internal const string PastaReservada = "Assets/Pistas/Quadros Especiais/";
        internal static readonly string[] Elementos = { "FIRE", "WATER", "ICE", "LIGHTNING", "NATURE", "EARTH" };

        [Serializable]
        private sealed class QuadroDoElemento
        {
            public bool disponivel = true;
            public SceneAsset cena;
            public int minimo = 2;
            public int maximo = TesteDaPista.MaximoDeBolinhas;
        }

        [Serializable]
        private sealed class Ficha
        {
            public bool disponivel;
            // Campos legados preservados para carregar catálogos já instalados, sem trocar .asset/GUID.
            [HideInInspector] public SceneAsset cena;
            public int minimo = 2;
            public int maximo = TesteDaPista.MaximoDeBolinhas;
            public ScriptableObject configuracaoDaMecanica;
            public List<QuadroDoElemento> quadros = new List<QuadroDoElemento>();
            [HideInInspector] public bool bibliotecaInicializada;
        }

        [SerializeField] private Ficha FIRE = new Ficha();
        [SerializeField] private Ficha WATER = new Ficha();
        [SerializeField] private Ficha ICE = new Ficha();
        [SerializeField] private Ficha LIGHTNING = new Ficha();
        [SerializeField] private Ficha NATURE = new Ficha();
        [SerializeField] private Ficha EARTH = new Ficha();

        private IEnumerable<(string nome, Ficha dados)> Fichas()
        {
            yield return (nameof(FIRE), FIRE); yield return (nameof(WATER), WATER);
            yield return (nameof(ICE), ICE); yield return (nameof(LIGHTNING), LIGHTNING);
            yield return (nameof(NATURE), NATURE); yield return (nameof(EARTH), EARTH);
        }

        private static IEnumerable<QuadroDoElemento> Quadros(Ficha ficha)
        {
            if (ficha == null) return Enumerable.Empty<QuadroDoElemento>();
            if (ficha.bibliotecaInicializada || (ficha.quadros != null && ficha.quadros.Count > 0))
                return ficha.quadros ?? Enumerable.Empty<QuadroDoElemento>();
            // Fallback em memória: o torneio funciona logo após instalar, sem abrir o Inspector.
            return ficha.cena == null ? Enumerable.Empty<QuadroDoElemento>() : new[] {
                new QuadroDoElemento { cena = ficha.cena, minimo = ficha.minimo, maximo = ficha.maximo }
            };
        }

        internal bool PrecisaPrepararBibliotecas => Fichas().Any(f => f.dados != null && !f.dados.bibliotecaInicializada);

        internal void PrepararBibliotecas()
        {
            foreach (var item in Fichas())
            {
                Ficha f = item.dados;
                if (f == null || f.bibliotecaInicializada) continue;
                var existentes = Quadros(f).ToList();
                f.quadros = existentes;
                f.bibliotecaInicializada = true;
            }
        }

        internal int Quantidade(string elemento) => Fichas().Where(f => f.nome == elemento)
            .SelectMany(f => Quadros(f.dados)).Count(q => q != null && q.cena != null);

        internal void Registrar(string elemento, SceneAsset cena)
        {
            if (cena == null) throw new ArgumentException("Salve a cena antes de cadastrá-la.");
            Ficha ficha = Fichas().FirstOrDefault(f => f.nome == elemento).dados;
            if (ficha == null) throw new ArgumentException("Elemento não cadastrado: " + elemento);
            foreach (var f in Fichas().Where(f => f.nome != elemento))
                if (Quadros(f.dados).Any(q => q != null && q.cena == cena))
                    throw new ArgumentException("Esta cena já pertence à biblioteca " + f.nome + ".");
            PrepararBibliotecas();
            var quadro = ficha.quadros.FirstOrDefault(q => q != null && q.cena == cena);
            if (quadro == null)
            {
                quadro = new QuadroDoElemento { cena = cena };
                ficha.quadros.Add(quadro);
            }
            // Recadastrar a mesma cena nunca duplica o quadro ou redefine seus limites.
            quadro.disponivel = ficha.disponivel = true;
        }

        internal HashSet<string> CenasReservadas() => new HashSet<string>(Fichas()
            .SelectMany(f => Quadros(f.dados)).Where(q => q != null && q.cena != null)
            .Select(q => AssetDatabase.GetAssetPath(q.cena)), StringComparer.OrdinalIgnoreCase);

        private static bool LimitesValidos(int minimo, int maximo) => minimo >= 2 &&
            maximo <= TesteDaPista.MaximoDeBolinhas && minimo <= maximo;

        internal static string Adicionar(CatalogoDeElementos catalogo, List<Quadro> biblioteca, bool simulacao)
        {
            if (catalogo == null)
                return "Catálogo de elementos ausente. Restaure Elementos.asset e seu .meta ou selecione um catálogo.";
            var fichas = catalogo.Fichas().ToArray();
            var todos = fichas.SelectMany(f => Quadros(f.dados).Where(q => q != null && q.cena != null)
                .Select(q => (f.nome, dados: q, caminho: AssetDatabase.GetAssetPath(q.cena)))).ToArray();
            var normais = new HashSet<string>(biblioteca.Where(q => !q.Especial).Select(q => q.Caminho), StringComparer.OrdinalIgnoreCase);
            var repescagens = BibliotecaSecondChance.CenasReservadas();
            var erros = new List<string>();
            var avaliadas = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var item in fichas)
            {
                Ficha ficha = item.dados;
                if (ficha == null || (!ficha.disponivel && !simulacao)) continue;
                if (!ficha.disponivel)
                {
                    if (!LimitesValidos(ficha.minimo, ficha.maximo))
                        erros.Add(item.nome + " (limites de simulação inválidos)");
                    else biblioteca.Add(new Quadro { Elemento = item.nome, Nome = "Somente simulação",
                        Minimo = ficha.minimo, Maximo = ficha.maximo });
                    continue;
                }
                var quadros = Quadros(ficha).ToArray();
                if (quadros.Length == 0) erros.Add(item.nome + " (biblioteca vazia)");
                var vistas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < quadros.Length; i++)
                {
                    var q = quadros[i];
                    if (q == null || !q.disponivel) continue;
                    string caminho = q.cena == null ? null : AssetDatabase.GetAssetPath(q.cena);
                    string erro = null;
                    if (!LimitesValidos(q.minimo, q.maximo)) erro = $"limites inválidos, {q.minimo} a {q.maximo}";
                    else if (string.IsNullOrEmpty(caminho) || AssetDatabase.LoadAssetAtPath<SceneAsset>(caminho) == null) erro = "cena ausente";
                    else if (!vistas.Add(caminho)) erro = "cena duplicada na biblioteca; mantenha um único cadastro";
                    else if (normais.Contains(caminho) || caminho.StartsWith("Assets/Pistas/Quadros PNG/", StringComparison.OrdinalIgnoreCase) ||
                        caminho.StartsWith(BibliotecaSecondChance.PastaReservada, StringComparison.OrdinalIgnoreCase) || repescagens.Contains(caminho) ||
                        todos.Any(t => t.nome != item.nome && string.Equals(t.caminho, caminho, StringComparison.OrdinalIgnoreCase)))
                        erro = "a cena precisa pertencer exclusivamente a este elemento";
                    else
                    {
                        if (!avaliadas.TryGetValue(caminho, out erro))
                        {
                            erro = ValidacaoDeCenaElemental.Conferir(caminho, item.nome);
                            avaliadas[caminho] = erro;
                        }
                    }
                    if (erro != null) erros.Add($"{item.nome} / quadro {i + 1} ({erro})");
                    else biblioteca.Add(new Quadro { Elemento = item.nome, Nome = q.cena.name, Caminho = caminho,
                        Minimo = q.minimo, Maximo = q.maximo });
                }
            }
            if (erros.Count > 0) return "Fora do sorteio de elementos — " + string.Join(", ", erros) + ".";
            return biblioteca.Any(q => q.Especial) ? null : "Nenhum elemento disponível. Ative uma biblioteca com quadro exclusivo.";
        }
    }
}
