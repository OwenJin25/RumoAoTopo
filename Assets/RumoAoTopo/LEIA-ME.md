# Rumo ao Topo – Guia de instalação (Unity 6)

Jogo de plataformas vertical em 1.ª pessoa ("Only Up" simples). O jogador sobe cerca de 40 m de plataformas até ao topo, apanha 8 gemas e abre o baú do tesouro.

O pacote tem:
- `Scripts/`: os 11 scripts do jogo, escritos no estilo das fichas.
- `Editor/ConstruirNivel.cs`: acrescenta o menu **Rumo ao Topo → Construir Nível**, que monta a cena toda automaticamente.
- `RecursosFichas/`: as texturas (Brick, Ground, Stone) e o som Collect001.wav das fichas.

---

## 1. Preparar o projeto

1. Cria um projeto **3D (URP)** ou **3D (Core)** no Unity 6.
2. **Starter Assets:** importa o *Starter Assets – FirstPerson* (Asset Store → Package Manager → My Assets → Import). Quando o Unity pedir para ativar o novo Input System e reiniciar, aceita.
3. **Input:** vai a *Edit → Project Settings → Player → Other Settings → Active Input Handling* e escolhe **Both**. É o mesmo que nas fichas que usam `Input.GetKeyDown`.
4. **TextMesh Pro:** vai a *Window → TextMeshPro → Import TMP Essential Resources*.
5. **Copiar o pacote:** arrasta a pasta **RumoAoTopo** inteira (com `Scripts`, `Editor` e `RecursosFichas`) para dentro da pasta `Assets` do projeto e espera que o Unity compile.

## 2. Fonte personalizada (Font Asset SDF)

1. Descarrega uma fonte .ttf, por exemplo **Bungee** ou **Fredoka** do Google Fonts. Escolhe uma que tenha acentos portugueses.
2. Arrasta o .ttf para `Assets/Fonts`.
3. Abre *Window → TextMeshPro → Font Asset Creator* e configura:
   - **Source Font File:** a tua fonte
   - **Atlas Resolution:** 1024 × 1024
   - **Character Set:** *Extended ASCII* (inclui ç, ã, é, …)
   - **Render Mode:** SDFAA
4. Carrega em **Generate Font Atlas** e depois em **Save** (por exemplo, `Assets/Fonts/MinhaFonte SDF`).

> Se fizeres isto **antes** do passo 3, o construtor aplica a fonte a todos os textos automaticamente. Se a criares depois, seleciona os textos do Canvas e arrasta o Font Asset para o campo *Font Asset*.

## 3. Montar a cena

1. Cria uma cena nova (*File → New Scene → Basic*) e guarda-a como `RumoAoTopo`.
2. **Apaga a "Main Camera"** que vem por defeito.
3. Arrasta para a Hierarchy, a partir de `StarterAssets/FirstPersonController/Prefabs`, os prefabs **PlayerCapsule**, **MainCamera** e **PlayerFollowCamera**, como fizeste nas fichas.
   - Na **PlayerFollowCamera**, confirma que o *Tracking Target* / *Follow* aponta para o **PlayerCameraRoot**, que é filho do PlayerCapsule.
4. No menu superior, escolhe **Rumo ao Topo → Construir Nível**.
5. Guarda a cena com **Ctrl+S** e carrega em **Play ▷**.

O construtor cria:
- o objeto **NIVEL**, com o chão, a zona de queda, as plataformas, as caixas com RigidBody, a ponte de pedra, o checkpoint, a ponte levadiça, as gemas e o baú;
- o **Canvas_Jogo**, com o HUD em TextMesh Pro, a mira, o botão "Baixar Ponte", a imagem de Fade e o texto final;
- o **GameManager**, com o Audio Source e o som Collect001 já atribuído;
- o script **Raycasting** na MainCamera;
- as pastas `Materials`, `Animations` (com os clips de keyframes e os Animator Controllers) e `Prefabs` (com o prefab `Gema`).

> Podes voltar a correr o menu sempre que quiseres. Substitui o nível anterior.

## 4. Controlos

| Tecla | Ação |
|---|---|
| W A S D | andar |
| Shift | correr |
| Espaço | saltar |
| Rato | olhar |
| **E** | abrir o baú (a menos de 3 m, a olhar para ele) |
| Clique | botão "Baixar Ponte" (o cursor é libertado no checkpoint) |

Se os saltos estiverem difíceis, seleciona o **PlayerCapsule** e, no *First Person Controller*, sobe o **Jump Height** para 1.4–1.5.

## 5. Onde está cada requisito (útil para a defesa)

| Requisito | Onde está no projeto |
|---|---|
| **FPS, Collider e RigidBody** | PlayerCapsule (Starter Assets). Todas as plataformas têm Box ou Mesh Collider. As `Caixa_RigidBody` caem e podem ser empurradas. A `N2_PlataformaQueCai` tem um RigidBody que começa *Is Kinematic* e passa a ter gravidade (`PlataformaQueCai.cs`). |
| **UI e Fontes** | `Canvas_Jogo`: Canvas Scaler em *Scale With Screen Size* (1920×1080). Gemas ancoradas ao canto superior esquerdo, altura ao canto superior direito, mensagem ao topo-centro e interação ao fundo-centro. Os textos TMP são atualizados em `GameManager.cs`. A fonte personalizada é um Font Asset SDF. |
| **Animação 3D + Botão UI** | `Ponte_Levadica/Pivo_Ponte`: pivô na dobradiça e clip `BaixarPonte` com keyframes de rotação. O `Botao_BaixarPonte` tem no **OnClick()** a chamada `PonteController.BaixarPonte()`. O baú usa o mesmo método: `Pivo_Tampa` com o clip `AbrirBau`. |
| **Fade de Ecrã** | `Fade_Image` (Image preta em stretch) com o `Fade.controller`, que tem os Triggers **FadeOut** e **FadeIn**. O `FadeController.cs` faz `SetTrigger(...)`, chamado pelo GameManager quando o jogador cai e no final. |
| **Coroutines** | `GameManager`: mensagem "CHECKPOINT!" a piscar, altura atualizada a cada 0,2 s, sequência de respawn (fade → espera → teletransporte → fade) e sequência final. `PlataformaQueCai`: pisca e cai após 1,5 s, depois repõe-se. `PlataformaPeriodica`: aparece e desaparece em ciclo. |
| **Colecionáveis, Áudio e Prefabs** | Prefab `Gema`: BoxCollider *Is Trigger*, `Rotacao.cs` e `Colecionavel.cs`. São 8 instâncias no percurso. O `GameManager.ApanharGema()` atualiza a pontuação e faz `audioSource.PlayOneShot(somRecolha)`. |
| **Raycasting** | `Raycasting.cs` na MainCamera: `Physics.Raycast()` a partir da câmara, `hit.distance` guardado numa variável `static`, Tag **"Bau"** e tecla **E** a menos de 3 m. |

## 6. Personalizar com os assets das fichas (opcional)

- **Gemas da Ficha 7:** abre `Prefabs/Gema`, apaga o filho `Gema_Visual` e arrasta para lá um dos prefabs `Gem/Prefabs/RoundCut` (ajusta a escala).
- **Baú da Ficha 8:** substitui os cubos `Bau_Base` e `Tampa` pelo modelo `chest.obj`, mantendo o `Pivo_Tampa` como pai da tampa.
- **Ponte da Ficha 1:** coloca o `bridge.obj` por cima da `N2_PontePedra`. Podes desativar o *Mesh Renderer* do cubo, mas mantém o collider.
- **Mais sons:** arrasta sons para *Som Checkpoint* e *Som Queda* no GameManager.

## 7. Problemas comuns

- **Erro `StarterAssets` não encontrado:** os Starter Assets não estão importados.
- **Erro sobre Input (InvalidOperationException):** põe o *Active Input Handling* em **Both**.
- **O baú não abre:** confirma que a MainCamera tem o script **Raycasting** e que a "Main Camera" antiga foi apagada.
- **Não consigo clicar no botão:** confirma que existe um **EventSystem** na cena. O construtor cria um se não existir.
- **Ecrã preto o tempo todo:** a `Fade_Image` tem de ter o Animator com o `Fade.controller`. O estado inicial é *FadeIn*.
