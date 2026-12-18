# Rumo ao Topo

Jogo de plataformas 3D em terceira pessoa, desenvolvido em **Unity 6** para a unidade curricular de **Multimédia e Computação Gráfica**.

Sobe 40 metros de plataformas suspensas, apanha as 8 gemas e encontra o tesouro escondido no topo, no menor tempo possível.

- **Jogar:** [owenjin25.itch.io/rumoaotopo](https://owenjin25.itch.io/rumoaotopo)
- **Trailer:** [YouTube]([(https://youtu.be/kznUiIypePw)])

---

## Objetivo
- Chegar ao topo do percurso (cerca de 40 m de altura).
- Apanhar as 8 gemas espalhadas pelo caminho.
- Abrir o baú do tesouro e ver o tempo final.

## Controlos
| Tecla | Ação |
|---|---|
| W A S D | Mover |
| Shift | Correr |
| Espaço | Saltar |
| Rato | Câmara |
| E | Abrir o baú |
| Clique | Botões do menu e da ponte |

## Funcionalidades
- Menu principal com instruções
- 3 níveis de dificuldade ao longo da subida
- Plataformas que caem e plataformas que aparecem e desaparecem
- Checkpoint com ponte levadiça ativada por botão
- Respawn com efeito de fade ao cair
- Cronómetro, contador de gemas e altura em tempo real
- Ecrã final com opções de jogar de novo ou sair

## Requisitos técnicos implementados
| Requisito | Implementação |
|---|---|
| Física e controlo do jogador | Third Person Controller (Starter Assets), Colliders e RigidBody (caixas e plataforma que cai) |
| UI e fontes | Canvas com Scale With Screen Size, âncoras, TextMesh Pro e fonte personalizada (SDF) |
| Animações 3D e botões | Ponte levadiça e baú com pivô e keyframes; botão de UI com OnClick() |
| Fade de ecrã | Imagem de UI com Animator Controller e Triggers (FadeIn/FadeOut) |
| Coroutines | Mensagens a piscar, respawn, cronómetro, plataformas temporizadas |
| Colecionáveis, áudio e Prefabs | Prefab da gema (rotação e Is Trigger), GameManager com PlayOneShot |
| Raycasting | Physics.Raycast a partir da câmara, Tag "Bau" e tecla E |

## Estrutura do projeto
- `Assets/Scenes` – cenas MenuPrincipal e RumoAoTopo
- `Assets/RumoAoTopo/Scripts` – GameManager, Raycasting, BauController, etc.
- `Assets/RumoAoTopo/Prefabs` – prefab da gema
- `Assets/RumoAoTopo/Animations` – BaixarPonte, AbrirBau, FadeIn, FadeOut
- `Assets/RumoAoTopo/Materials` – materiais do nível
- `Assets/Audio` – sons de recolha, checkpoint e queda
- `Assets/Fonts` – fonte personalizada (SDF)
- `Assets/Starter Assets` – Third Person Controller

## Como abrir o projeto
1. Instalar o **Unity 6000.6.10f1** através do Unity Hub.
2. Clonar este repositório: `git clone https://github.com/OwenJin25/RumoAoTopo.git`
3. No Unity Hub: **Add > Add project from disk** e escolher a pasta clonada.
4. Abrir a cena `Assets/Scenes/MenuPrincipal` e carregar em **Play**.

## Créditos
- **Starter Assets - Third Person Controller** (Unity Technologies)
- Modelos das gemas, do baú, texturas e som de recolha: materiais das fichas laboratoriais da UC
- Fonte: [nome da fonte] (Google Fonts)
- Sons de checkpoint e queda e música do trailer: originais

---
Projeto académico - Multimédia e Computação Gráfica, 2026.
