# DesenvolvimentoGamer2D

Jogo de plataforma 2D feito em Unity (C#) para a disciplina de Game Development.
Sao 3 fases com dificuldade crescente, personagem animado, moedas, inimigos,
espinhos, escadas, HUD e audio completo.

> Todo o visual e todo o audio sao gerados por codigo em tempo de execucao
> (pixel art e sintese sonora). O projeto nao depende de nenhum asset externo,
> entao abre e roda em qualquer instalacao da Unity.

## Historia

Nino precisa atravessar tres regioes do rio para acender o farol da vila e
encontrar o caminho de volta para casa. Pelo caminho ele junta moedas de ouro,
desvia de criaturas e sobe por escadas de madeira. Cada bandeira vermelha
marca o fim de uma etapa.

## Como abrir o projeto

1. Abra o **Unity Hub** > **Add** (ou *Add project from disk*) e escolha a pasta
   `Plataforma2D`.
2. Abra com **Unity 2022.3 LTS** ou mais nova (2021.3 tambem funciona).
   Se o Hub pedir para atualizar/converter o projeto, aceite.
3. Na primeira abertura o projeto cria sozinho a cena `Assets/Scenes/Game.unity`
   e ja coloca ela em **Build Settings**. Se por algum motivo a cena nao abrir,
   use o menu **Jogo > Abrir cena do jogo**.
4. Aperte **Play**. O jogo monta a fase 1 automaticamente.

A cena fica vazia no editor de proposito: o jogo e construido por codigo no
`Bootstrap` (metodo `RuntimeInitializeOnLoadMethod`). Isso evita prefabs
quebrados e facilita rodar em qualquer maquina.

## Controles

| Acao | Tecla |
| --- | --- |
| Andar | `A` / `D` ou setas esquerda/direita |
| Correr | `Shift` (esquerdo ou direito) |
| Pular | `Espaco` |
| Escalar | `W` / `S` ou setas cima/baixo em cima da escada |
| Reiniciar | `R` |
| Sair | `Esc` |

Dicas: segure `Shift` para pegar impulso antes dos buracos; solte o `Espaco`
mais cedo para dar um pulo curto; pule em cima dos inimigos para derrota-los.

## Mecanicas

- **Movimento com aceleracao** e atrito zero nas paredes (nao gruda).
- **Pulo com coyote time** (0,12 s de tolerancia) e **buffer** de comando,
  para o controle ficar responsivo.
- **Pulo variavel**: soltar o botao no meio do salto reduz a altura.
- **Escalada**: dentro da escada a gravidade e desligada e `W`/`S` sobem e descem.
  Pular cancela a escalada.
- **Dano e vidas**: espinhos e inimigos tiram 1 vida, com 1,6 s de invencibilidade
  piscando. Sem vidas, o jogo reinicia.
- **Inimigos**: patrulham a plataforma, viram na parede ou na beirada e podem ser
  derrotados com um pulo na cabeca (+50 pontos).
- **Coletaveis**: cada moeda vale 10 pontos e atualiza o HUD na hora.
- **Chegada**: a bandeira conclui a fase (+100 pontos) e avanca para a proxima.

## Fases

| Fase | Tema | O que cobra do jogador |
| --- | --- | --- |
| 1 | Vila (dia) | andar, correr, primeiro buraco, primeira plataforma e primeiros inimigos |
| 2 | Ponte (por do sol) | escadas para o andar de cima, espinhos e mais inimigos |
| 3 | Torre (noite) | sequencia de saltos curtos, plataformas altas, escadas e muitos perigos |

As fases ficam em `Assets/Scripts/MapData.cs`, desenhadas em texto:
`#` chao, `B` plataforma, `H` escada, `o` moeda, `E` inimigo, `^` espinho,
`P` inicio e `F` chegada. Para criar uma fase nova, basta desenhar outra linha
com a mesma largura e adicionar no array `Maps`.

## HUD e feedback

- Barra superior com **PONTOS**, **MOEDAS (coletadas/total)**, **VIDAS** e **FASE**.
- Mensagens centrais de inicio de fase, fase concluida, fim de jogo e vitoria.
- Feedback visual: moeda gira e flutua, particulas ao coletar e ao derrotar inimigo,
  personagem pisca quando toma dano, camera segue com suavizacao.
- Feedback sonoro: pulo, moeda, dano, pisao no inimigo, vitoria, derrota e uma
  trilha em loop.

## Animacoes

O personagem tem quadros proprios para **parado** (2), **correndo** (4),
**pulando** (1), **caindo** (1) e **escalando** (2), trocados por tempo no
`PlayerController`. O inimigo tem 2 quadros de animacao. As moedas tem 8 quadros
de giro. Todos os quadros sao desenhados em `Art.cs` (pixel art procedural).

## Audio

`Sfx.cs` sintetiza todos os sons na inicializacao: ondas senoidais com envelope
de decaimento para os efeitos e uma trilha de 32 tempos com melodia e baixo.
Nao ha arquivos `.wav`/`.mp3` no projeto, o que elimina problemas de licenca
e de importacao.

## Estrutura

```
Plataforma2D/
  Assets/
    Editor/ProjectSetup.cs     cria a cena e configura o build na primeira abertura
    Scenes/Game.unity          cena vazia (o jogo se monta em runtime)
    Scripts/
      Art.cs                   sprites procedurais (personagem, tiles, moeda, bandeira, ceu)
      Sfx.cs                   efeitos e trilha sintetizados
      Bootstrap.cs             ponto de entrada do jogo
      GameManager.cs           vidas, pontos, troca de fase, vitoria/derrota
      MapData.cs               mapas das 3 fases em texto
      LevelBuilder.cs          transforma o mapa em objetos do jogo
      PlayerController.cs      andar, correr, pular, escalar, dano e animacao
      Enemy.cs / Coin.cs / Hazard.cs / Goal.cs / Ladder.cs
      Hud.cs                   interface (pontos, moedas, vidas, fase, mensagens)
      CameraFollow.cs / BackgroundFitter.cs / Pop.cs
  Packages/manifest.json
  ProjectSettings/ProjectVersion.txt
```

## Gerar o executavel (para entregar)

1. Menu **File > Build Settings**.
2. Confirme que `Assets/Scenes/Game.unity` esta na lista **Scenes In Build**
   (o projeto ja adiciona sozinho).
3. Escolha **Windows** (ou outra plataforma) e clique em **Build**.
4. Compacte a pasta gerada em `.zip` e envie junto com este README.

Para o GitHub, suba esta pasta inteira. O `.gitignore` ja ignora `Library/`,
`Temp/`, `Logs/`, `Builds/` e arquivos de IDE. Os scripts e a cena ficam
versionados normalmente.

## Checklist do enunciado

- [x] Mecanicas de movimento: andar, correr, pular e escalar
- [x] Animacoes para cada acao do personagem
- [x] 3 fases com dificuldade crescente
- [x] Obstaculos, coletaveis e desafios que exigem as habilidades
- [x] HUD com pontuacao, vidas e itens
- [x] Feedback visual e sonoro nas acoes
- [x] Sprites originais gerados por codigo (sem assets de terceiros)
- [x] Animacoes de personagem e inimigo
- [x] Trilha sonora e efeitos sonoros
- [x] Codigo-fonte organizado em C#

## Creditos

Projeto, arte procedural e audio sintetizado: autor do trabalho.
Engine: Unity. Nenhum asset de terceiros foi utilizado.
