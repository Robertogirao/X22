using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PistasModulares
{
    internal sealed class JanelaBibliotecaSecondChance : EditorWindow
    {
        [SerializeField] private BibliotecaSecondChance biblioteca;
        private Editor editor;

        [MenuItem("Torneio/Second Chance/Biblioteca de quadros", false, 10)]
        private static void Abrir() => Mostrar(null);

        internal static void Mostrar(BibliotecaSecondChance escolhida)
        {
            var janela = GetWindow<JanelaBibliotecaSecondChance>("Quadros Second Chance");
            janela.minSize = new Vector2(400, 430);
            janela.biblioteca = escolhida != null ? escolhida : BibliotecaSecondChance.Padrao;
            janela.DescartarEditor();
            janela.Repaint();
        }

        private void DescartarEditor() { if (editor != null) DestroyImmediate(editor); editor = null; }
        private void OnDisable() => DescartarEditor();

        private void OnGUI()
        {
            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            {
                var nova = (BibliotecaSecondChance)EditorGUILayout.ObjectField("Biblioteca", biblioteca, typeof(BibliotecaSecondChance), false);
                if (nova != biblioteca) { biblioteca = nova; DescartarEditor(); }
                if (biblioteca == null)
                {
                    EditorGUILayout.HelpBox("Selecione uma biblioteca ou crie outra em Create > Pistas > Biblioteca de Second Chance. " +
                        "O painel do torneio usa a biblioteca padrão quando seu campo está vazio.", MessageType.Info);
                    return;
                }
                if (editor == null) editor = Editor.CreateEditor(biblioteca);
                editor.OnInspectorGUI();
            }
        }
    }

    [CustomEditor(typeof(BibliotecaSecondChance))]
    internal sealed class EditorDaBibliotecaSecondChance : Editor
    {
        private Vector2 rolagem;

        public override void OnInspectorGUI()
        {
            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            {
                serializedObject.Update();
                EditorGUILayout.PropertyField(serializedObject.FindProperty("disponivel"), new GUIContent("Disponível para sorteio"));
                EditorGUILayout.HelpBox("Cadastre quantos quadros quiser. Cada cena fica reservada ao Second Chance e não entra no Classic nem nos elementais. " +
                    "Os limites são a quantidade de eliminadas que disputam a repescagem. A opção Só o pacote de 20 filtra apenas o Classic.", MessageType.Info);
                using (var scroll = new EditorGUILayout.ScrollViewScope(rolagem))
                {
                    rolagem = scroll.scrollPosition;
                    var quadros = serializedObject.FindProperty("quadros");
                    for (int i = 0; i < quadros.arraySize; i++)
                    {
                        var q = quadros.GetArrayElementAtIndex(i);
                        using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                        {
                            using (new EditorGUILayout.HorizontalScope())
                            {
                                EditorGUILayout.LabelField("Quadro " + (i + 1), EditorStyles.boldLabel);
                                if (GUILayout.Button("Remover", GUILayout.Width(72)))
                                { quadros.DeleteArrayElementAtIndex(i); break; }
                            }
                            EditorGUILayout.PropertyField(q.FindPropertyRelative("cena"), new GUIContent("Cena exclusiva"));
                            EditorGUILayout.PropertyField(q.FindPropertyRelative("disponivel"), new GUIContent("Incluir no sorteio"));
                            var minimo = q.FindPropertyRelative("minimo");
                            var maximo = q.FindPropertyRelative("maximo");
                            EditorGUILayout.PropertyField(minimo, new GUIContent("Mínimo de participantes"));
                            EditorGUILayout.PropertyField(maximo, new GUIContent("Máximo de participantes"));
                            if (minimo.intValue < 2 || maximo.intValue > TesteDaPista.MaximoDeBolinhas || minimo.intValue > maximo.intValue)
                                EditorGUILayout.HelpBox("Use limites entre 2 e 100, com mínimo menor ou igual ao máximo.", MessageType.Warning);
                        }
                    }
                    if (GUILayout.Button("+ Adicionar quadro"))
                    {
                        int i = quadros.arraySize++;
                        var q = quadros.GetArrayElementAtIndex(i);
                        q.FindPropertyRelative("cena").objectReferenceValue = null;
                        q.FindPropertyRelative("disponivel").boolValue = true;
                        q.FindPropertyRelative("minimo").intValue = 2;
                        q.FindPropertyRelative("maximo").intValue = TesteDaPista.MaximoDeBolinhas;
                    }
                    if (quadros.arraySize == 0)
                        EditorGUILayout.HelpBox("Biblioteca vazia. Adicione uma cena própria ou crie uma cópia exclusiva da cena aberta.", MessageType.Info);
                }
                if (serializedObject.ApplyModifiedProperties()) AssetDatabase.SaveAssetIfDirty(target);
                EditorGUILayout.Space();
                if (GUILayout.Button("Cadastrar cena aberta")) AdicionarCenaAberta(false);
                if (GUILayout.Button("Criar cópia exclusiva da cena aberta")) AdicionarCenaAberta(true);
                EditorGUILayout.HelpBox("Uma cópia tem seu próprio arquivo e pode ser editada sem modificar a pista original. " +
                    "Sem quadros compatíveis, o torneio informa o impedimento e não usa pistas normais como substitutas.", MessageType.None);
            }
        }

        private void AdicionarCenaAberta(bool copiar)
        {
            Scene cena = SceneManager.GetActiveScene();
            if (!cena.IsValid() || !cena.isLoaded || string.IsNullOrEmpty(cena.path))
            {
                EditorUtility.DisplayDialog("Second Chance", "Abra uma pista salva antes de cadastrá-la ou copiá-la.", "OK");
                return;
            }
            string caminho = cena.path;
            if (copiar)
            {
                caminho = EditorUtility.SaveFilePanelInProject("Criar quadro exclusivo do Second Chance",
                    cena.name + " - Second Chance", "unity", "Escolha onde salvar a nova cena.", BibliotecaSecondChance.PastaReservada.TrimEnd('/'));
                if (string.IsNullOrEmpty(caminho)) return;
                if (string.Equals(caminho, cena.path, System.StringComparison.OrdinalIgnoreCase))
                {
                    EditorUtility.DisplayDialog("Second Chance", "Escolha outro nome para preservar a cena original.", "OK");
                    return;
                }
                if (!EditorSceneManager.SaveScene(cena, caminho, true)) return;
                AssetDatabase.ImportAsset(caminho);
            }
            else if (cena.isDirty && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            try
            {
                var biblioteca = (BibliotecaSecondChance)target;
                Undo.RecordObject(biblioteca, "Cadastrar quadro do Second Chance");
                biblioteca.Registrar(AssetDatabase.LoadAssetAtPath<SceneAsset>(caminho));
                EditorUtility.SetDirty(biblioteca);
                AssetDatabase.SaveAssetIfDirty(biblioteca);
                serializedObject.Update();
            }
            catch (System.Exception erro) { EditorUtility.DisplayDialog("Second Chance", erro.Message, "OK"); }
        }
    }
}
