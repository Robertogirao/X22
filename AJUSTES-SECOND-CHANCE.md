# Ajustes do Second Chance

## Pista base pronta — novo ajuste

Extraia **Zappy-Base-Second-Chance.zip** na raiz do projeto que já recebeu a atualização anterior. Mescle a pasta `Assets` e substitua este guia. O novo ZIP contém somente a cena base, seu `.meta` e este guia; não substitui a biblioteca `Second Chance.asset` nem seus cadastros.

Para criar seus quadros:

1. No painel **Project**, abra **Assets > Pistas > Quadros Second Chance**.
2. Selecione **Base Second Chance.unity** e pressione **Ctrl+D**. Renomeie a cópia, por exemplo, para **SC 01**.
3. Dê dois cliques na cópia para abri-la. Se o Unity perguntar sobre salvar a cena anterior, escolha conforme o trabalho que estiver editando.
4. Ative a visualização **2D** na janela Scene. A base já contém câmera, paredes, fundo, largada, chegada e **Teste da pista** configurado. A área **Obstaculos** está vazia para montar seu percurso com as peças de **Assets > Pistas > Prefabs > Obstaculos**.
5. Salve com **Ctrl+S**, teste com **Play** e depois pare o Play.
6. Com a cópia aberta, vá a **Torneio > Second Chance > Biblioteca de quadros** e clique em **Cadastrar cena aberta**.
7. Confira **Incluir no sorteio** e os limites de participantes. No painel do torneio, ative **Second Chance** e use **Gerar prévia**.

Duplique a base novamente para cada quadro novo. A base é um modelo de montagem e não vem cadastrada no sorteio; cadastre suas cópias depois de montar e testar cada percurso.

Este fluxo abre uma cena pronta pelo painel Project. Ele não usa **Pistas > Nova pista vazia** nem a criação de uma cena temporária aditiva indicada no erro de cena Untitled não salva.

As referências e os componentes da nova cena foram conferidos estaticamente. O Editor Unity não está instalado neste ambiente; a importação, o Play e a aparência final precisam ser conferidos no seu Unity.

## O que foi ajustado

- A apresentação **BACK IN THE RACE** mantém sua opacidade até o final. O fade de saída foi retirado; a entrada e a apresentação dos participantes continuam.
- O Second Chance agora sorteia somente cenas de uma biblioteca própria. As cenas cadastradas ficam reservadas à repescagem, inclusive quando o cadastro está desativado.
- Cada quadro tem ativação individual e limites de participantes. A quantidade de quadros cadastrados não tem limite fixo.
- As regras de classificação, corte dobrado dos elementais, quantidade de retornos e final Classic foram preservadas. A opção de repetir quadros também se aplica à biblioteca de Second Chance.

## Instalar o pacote de ajustes em seu projeto atual

1. Faça uma cópia de segurança do projeto e feche o Unity.
2. Extraia **Zappy-Ajustes-Second-Chance.zip** na raiz do projeto: a pasta que contém `Assets`, `Packages` e `ProjectSettings`.
3. Mescle a pasta `Assets` e substitua os arquivos de mesmo nome. Não apague a pasta `Assets` existente. O pacote traz apenas os scripts necessários, seus arquivos `.meta`, a nova biblioteca e este guia.
4. Abra o projeto com Unity **6000.4.11f1** e aguarde a recompilação/importação.

O ZIP contém apenas as atualizações. Ele não altera suas preferências salvas, temas, paletas, músicas ou cenas existentes. A publicação no GitHub contém somente os arquivos dos ajustes e seus pacotes ZIP.

## Cadastrar seus quadros

1. Abra **Torneio > Second Chance > Biblioteca de quadros**.
2. A biblioteca padrão está em `Assets/Pistas/Quadros Second Chance/Second Chance.asset`. Ela começa vazia para você cadastrar suas pistas.
3. Para aproveitar uma pista como ponto de partida, abra sua cena e clique em **Criar cópia exclusiva da cena aberta**. Salve a nova cena, preferencialmente na pasta `Quadros Second Chance`. A cópia é cadastrada automaticamente e tem seu próprio arquivo; a cena original continua aberta. Abra a cópia no painel Project para editá-la.
4. Para usar uma cena própria já existente, clique em **+ Adicionar quadro** e arraste o arquivo `.unity` para **Cena exclusiva**. Também é possível abrir essa cena e clicar em **Cadastrar cena aberta**. Cadastrar a própria cena de um quadro Classic reserva essa cena à repescagem; faça uma cópia quando quiser manter o original no Classic.
5. Ajuste **Incluir no sorteio**, **Mínimo de participantes** e **Máximo de participantes**. Os limites são de 2 a 100 e se referem às bolinhas eliminadas que disputarão a repescagem, não ao elenco inicial.
6. Salve suas cenas. Elas precisam de um único `TesteDaPista` ativo e configurado, uma chegada com gatilho e uma câmera com a tag `MainCamera`. Quadros elementais devem permanecer nas bibliotecas dos elementos.
7. Em **Torneio > Abrir painel**, ative **Second Chance** e use **Gerar prévia** para conferir o planejamento.

O campo **Second Chance (opcional)** vazio usa a biblioteca padrão. Para manter outra biblioteca, crie um asset em **Create > Pistas > Biblioteca de Second Chance** e atribua-o nesse campo do painel do torneio. Trocar a biblioteca na janela de cadastro serve para editá-la; a escolha usada pelo torneio é feita no painel.

Sem uma cena ativa e compatível para a repescagem planejada, o painel informa o impedimento. Não há substituição automática por uma pista normal. **Só o pacote de 20** filtra os quadros Classic; a repescagem continua usando sua própria biblioteca. Se o plano exigir duas repescagens e a repetição estiver desligada, cadastre duas cenas compatíveis.

## Conferência no Unity

- Gere uma prévia com Second Chance e confira que os caminhos das repescagens são exclusivos dessa biblioteca.
- Execute a corrida e observe o final de **BACK IN THE RACE**: os retratos e textos devem permanecer visíveis até o encerramento da apresentação, sem diminuir a opacidade.
- Confira o retorno à próxima pista e uma gravação pelo Recorder, se usado.
- Teste a biblioteca com quadros desativados e com limites incompatíveis: o painel deve explicar a falta de opções.

## Validação realizada neste ambiente

Foram executados testes em C# sobre os arquivos reais do planejador, do sorteio elemental e da validação do plano de execução, com tipos auxiliares mínimos no lugar das dependências de Unity. Passaram **1.204 planos de torneio**, incluindo 46 planos com duas repescagens, e **200 comparações com as sequências originais** de Classic/elementais sem Second Chance. Também foi conferida a sintaxe dos 150 scripts C# e a integridade das referências de assets.

Essas verificações não substituem a importação e execução no Unity. O Editor Unity não está instalado neste ambiente; não foi possível realizar Play, conferir visualmente a transição ou gravar um vídeo aqui.
