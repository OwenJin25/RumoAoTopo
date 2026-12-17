using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// "Cérebro" do jogo (Ficha 7): pontuação, áudio central (PlayOneShot),
// checkpoints, quedas (Fade - Ficha 5) e eventos temporizados (Coroutines - Ficha 6).
public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UI (TextMesh Pro)")]
    public TextMeshProUGUI textoGemas;      // canto superior esquerdo
    public TextMeshProUGUI textoAltura;     // canto superior direito
    public TextMeshProUGUI textoMensagem;   // centro (mensagens temporárias / a piscar)
    public TextMeshProUGUI textoInteracao;  // centro inferior ("Prima E ...")
    public TextMeshProUGUI textoFinal;      // mensagem final (por cima do fade)
    public TextMeshProUGUI textoTempo;      // topo-centro: cronómetro
    public GameObject botaoPonte;           // botão "Baixar Ponte"
    public GameObject painelFinal;          // botões "Jogar de Novo" / "Sair" (aparece no fim)

    [Header("Áudio")]
    public AudioSource audioSource;         // Play On Awake desligado
    public AudioClip somRecolha;            // Collect001.wav
    public AudioClip somCheckpoint;         // opcional
    public AudioClip somQueda;              // opcional

    [Header("Referências")]
    public FadeController fade;
    public Transform jogador;
    public Transform pontoInicial;

    [Header("Menu")]
    public string cenaMenu = "MenuPrincipal";   // cena do menu principal
    public float esperaAntesDoMenu = 6f;        // só usado se não houver Painel Final

    int gemas = 0;
    int totalGemas = 0;
    Vector3 posicaoCheckpoint;
    bool temCheckpoint = false;
    bool aRespawnar = false;
    bool jogoTerminado = false;
    Coroutine rotinaMensagem;

    // Cronómetro
    float tempoInicio;
    float tempoFinal;
    bool cronometroAtivo = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (jogador == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) jogador = p.transform;
        }

        totalGemas = FindObjectsByType<Colecionavel>().Length;
        posicaoCheckpoint = pontoInicial != null ? pontoInicial.position : jogador.position;

        AtualizarTextoGemas();
        textoInteracao.text = "";
        textoMensagem.text = "";
        textoFinal.gameObject.SetActive(false);
        botaoPonte.SetActive(false);
        if (painelFinal != null) painelFinal.SetActive(false);

        // prende o cursor ao jogo (importante quando se vem do menu ou se recomeça)
        LibertarCursor(false);

        StartCoroutine(AtualizarAltura());

        tempoInicio = Time.time;
        cronometroAtivo = true;
        StartCoroutine(AtualizarTempo());
        MostrarMensagemTemporaria("Chega ao topo!", 3f);
    }

    // ---------- Colecionáveis e áudio ----------
    public void ApanharGema()
    {
        gemas++;
        AtualizarTextoGemas();
        TocarSom(somRecolha);
    }

    void AtualizarTextoGemas()
    {
        textoGemas.text = "Gemas: " + gemas + "/" + totalGemas;
    }

    public void TocarSom(AudioClip clip)
    {
        if (clip != null) audioSource.PlayOneShot(clip);
    }

    // ---------- UI ----------
    public void MostrarInteracao(string texto)
    {
        if (textoInteracao.text != texto) textoInteracao.text = texto;
    }

    public void MostrarMensagemTemporaria(string texto, float duracao)
    {
        if (rotinaMensagem != null) StopCoroutine(rotinaMensagem);
        rotinaMensagem = StartCoroutine(MensagemTemporaria(texto, duracao));
    }

    IEnumerator MensagemTemporaria(string texto, float duracao)
    {
        textoMensagem.enabled = true;
        textoMensagem.text = texto;
        yield return new WaitForSeconds(duracao);
        textoMensagem.text = "";
    }

    // Texto a piscar (Coroutine em vez de timers no Update)
    IEnumerator PiscarMensagem(string texto, int vezes, float intervalo)
    {
        textoMensagem.text = texto;
        for (int i = 0; i < vezes; i++)
        {
            textoMensagem.enabled = true;
            yield return new WaitForSeconds(intervalo);
            textoMensagem.enabled = false;
            yield return new WaitForSeconds(intervalo);
        }
        textoMensagem.enabled = true;
        textoMensagem.text = "";
    }

    // Atualiza a altura 5x por segundo, sem usar o Update()
    IEnumerator AtualizarAltura()
    {
        while (true)
        {
            if (jogador != null)
                textoAltura.text = "Altura: " + Mathf.Max(0f, jogador.position.y).ToString("0") + " m";
            yield return new WaitForSeconds(0.2f);
        }
    }

    // Cronómetro: atualiza o texto 10x por segundo, sem usar o Update()
    IEnumerator AtualizarTempo()
    {
        while (cronometroAtivo)
        {
            if (textoTempo != null)
                textoTempo.text = "Tempo: " + FormatarTempo(Time.time - tempoInicio);
            yield return new WaitForSeconds(0.1f);
        }
    }

    // Converte segundos em "mm:ss.d" (ex.: 125.3 s -> 02:05.3)
    string FormatarTempo(float segundos)
    {
        int minutos = (int)(segundos / 60f);
        float resto = segundos % 60f;
        return minutos.ToString("00") + ":" + resto.ToString("00.0");
    }

    // ---------- Checkpoint e ponte levadiça ----------
    public void DefinirCheckpoint(Vector3 posicao, bool mostrarBotaoPonte)
    {
        if (temCheckpoint && posicaoCheckpoint == posicao) return;

        posicaoCheckpoint = posicao;
        temCheckpoint = true;
        TocarSom(somCheckpoint);

        if (rotinaMensagem != null) StopCoroutine(rotinaMensagem);
        rotinaMensagem = StartCoroutine(PiscarMensagem("CHECKPOINT!", 5, 0.3f));

        if (mostrarBotaoPonte)
        {
            botaoPonte.SetActive(true);
            LibertarCursor(true);
        }
    }

    // Chamado pelo PonteController depois do OnClick() do botão
    public void PonteBaixada()
    {
        botaoPonte.SetActive(false);
        LibertarCursor(false);
        MostrarMensagemTemporaria("A ponte desceu!", 2f);
    }

    void LibertarCursor(bool livre)
    {
        // Procura o StarterAssetsInputs sem depender da versão dos Starter Assets
        Component inputs = jogador != null ? jogador.GetComponent("StarterAssetsInputs") : null;
        if (inputs != null)
        {
            System.Type t = inputs.GetType();
            System.Reflection.FieldInfo f1 = t.GetField("cursorLocked");
            System.Reflection.FieldInfo f2 = t.GetField("cursorInputForLook");
            System.Reflection.FieldInfo f3 = t.GetField("look");
            if (f1 != null) f1.SetValue(inputs, !livre);
            if (f2 != null) f2.SetValue(inputs, !livre);
            if (f3 != null) f3.SetValue(inputs, Vector2.zero);
        }
        Cursor.lockState = livre ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = livre;
    }

    // ---------- Queda e respawn ----------
    public void Queda()
    {
        if (!temCheckpoint || aRespawnar || jogoTerminado) return;
        StartCoroutine(SequenciaRespawn());
    }

    IEnumerator SequenciaRespawn()
    {
        aRespawnar = true;
        TocarSom(somQueda);
        fade.FadeOut();                                   // Trigger "FadeOut"
        yield return new WaitForSeconds(1f);

        CharacterController cc = jogador.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;               // necessário para teletransportar
        jogador.position = posicaoCheckpoint;
        if (cc != null) cc.enabled = true;

        yield return new WaitForSeconds(0.5f);
        fade.FadeIn();                                    // Trigger "FadeIn"
        aRespawnar = false;
    }

    // ---------- Fim de jogo ----------
    public void FimDeJogo()
    {
        if (jogoTerminado) return;
        jogoTerminado = true;

        // pára o cronómetro no momento em que o baú é aberto
        cronometroAtivo = false;
        tempoFinal = Time.time - tempoInicio;
        if (textoTempo != null) textoTempo.text = "Tempo: " + FormatarTempo(tempoFinal);

        StartCoroutine(SequenciaFinal());
    }

    IEnumerator SequenciaFinal()
    {
        MostrarInteracao("");
        MostrarMensagemTemporaria("Encontraste o tesouro!", 2f);
        yield return new WaitForSeconds(1.5f);
        fade.FadeOut();
        yield return new WaitForSeconds(1.2f);
        textoFinal.text = "PARABÉNS!\nChegaste ao topo.\nGemas: " + gemas + "/" + totalGemas +
                          "\nTempo: " + FormatarTempo(tempoFinal);
        textoFinal.gameObject.SetActive(true);

        if (painelFinal != null)
        {
            // mostra os botões finais e liberta o rato para clicar
            yield return new WaitForSeconds(1f);
            painelFinal.SetActive(true);
            LibertarCursor(true);
        }
        else if (cenaMenu != "")
        {
            // sem painel: volta sozinho ao menu passado alguns segundos
            yield return new WaitForSeconds(esperaAntesDoMenu);
            SceneManager.LoadScene(cenaMenu);
        }
    }

    // ---------- Botões do painel final (OnClick) ----------
    public void JogarDeNovo()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // recarrega a cena
    }

    public void VoltarAoMenu()
    {
        SceneManager.LoadScene(cenaMenu);
    }

    public void SairDoJogo()
    {
        Application.Quit();   // fecha o jogo (só funciona no build)
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
