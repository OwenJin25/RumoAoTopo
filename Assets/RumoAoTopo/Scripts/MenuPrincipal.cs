using UnityEngine;
using UnityEngine.SceneManagement;

// Menu principal: botões Jogar, Instruções e Sair (ligados por OnClick()).
public class MenuPrincipal : MonoBehaviour
{
    public string cenaJogo = "RumoAoTopo";   // nome exato da cena do jogo
    public GameObject painelInstrucoes;       // painel com os controlos (começa escondido)

    void Start()
    {
        // No menu o cursor tem de estar livre para clicar nos botões
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (painelInstrucoes != null)
            painelInstrucoes.SetActive(false);
    }

    public void Jogar()
    {
        SceneManager.LoadScene(cenaJogo);
    }

    public void AbrirInstrucoes()
    {
        painelInstrucoes.SetActive(true);
    }

    public void FecharInstrucoes()
    {
        painelInstrucoes.SetActive(false);
    }

    public void Sair()
    {
        Application.Quit();   // fecha o jogo (só funciona no build)
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // no editor, pára o Play
#endif
    }
}
