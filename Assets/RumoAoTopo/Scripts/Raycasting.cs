using UnityEngine;

// Colocar na MainCamera (Ficha 8) – versão para 3.ª pessoa.
// O raio parte da câmara, pelo centro do ecrã (mira), e ignora o próprio jogador.
// A distância de interação é medida entre o JOGADOR e o objeto atingido,
// porque em 3.ª pessoa a câmara fica alguns metros atrás do boneco.
public class Raycasting : MonoBehaviour
{
    public static float distanceFromTarget;          // distância câmara -> objeto ("global")
    [SerializeField] float toTarget;                 // para ver no Inspector
    [SerializeField] float distanciaJogador;         // distância jogador -> objeto
    [SerializeField] float interactionDistance = 3f; // distância máxima de interação
    [SerializeField] Transform jogador;              // PlayerArmature (se vazio, procura a Tag Player)

    void Start()
    {
        if (jogador == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) jogador = p.transform;
        }
    }

    void Update()
    {
        string mensagem = "";
        Ray raio = new Ray(transform.position, transform.TransformDirection(Vector3.forward));

        // RaycastAll devolve tudo o que o raio atravessa; escolhemos o mais próximo
        // que NÃO seja o jogador (em 3.ª pessoa o boneco está entre a câmara e o mundo)
        RaycastHit[] hits = Physics.RaycastAll(raio, Mathf.Infinity, ~0, QueryTriggerInteraction.Ignore);
        bool encontrou = false;
        RaycastHit hit = new RaycastHit();
        float maisPerto = Mathf.Infinity;

        foreach (RaycastHit h in hits)
        {
            if (jogador != null && h.collider.transform.IsChildOf(jogador)) continue;
            if (h.distance < maisPerto)
            {
                maisPerto = h.distance;
                hit = h;
                encontrou = true;
            }
        }

        if (encontrou)
        {
            toTarget = hit.distance;
            distanceFromTarget = hit.distance;
            distanciaJogador = jogador != null
                ? Vector3.Distance(jogador.position + Vector3.up, hit.point)
                : hit.distance;

            if (hit.collider.CompareTag("Bau") && distanciaJogador <= interactionDistance)
            {
                BauController bau = hit.collider.GetComponentInParent<BauController>();
                if (bau != null && !bau.EstaAberto)
                {
                    mensagem = "Prima [E] para abrir o baú";
                    if (TeclaInteracaoPremida())
                        bau.OpenChest();
                }
            }
        }

        if (GameManager.instance != null)
            GameManager.instance.MostrarInteracao(mensagem);
    }

    // Funciona com o Input System novo (Starter Assets) e com o antigo
    bool TeclaInteracaoPremida()
    {
#if ENABLE_INPUT_SYSTEM
        if (UnityEngine.InputSystem.Keyboard.current != null &&
            UnityEngine.InputSystem.Keyboard.current.eKey.wasPressedThisFrame)
            return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.E))
            return true;
#endif
        return false;
    }
}
