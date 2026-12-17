using System.Collections;
using UnityEngine;

// Câmara para gravar o trailer.
// MODO PLANOS: voa por pontos (filhos de "Pontos Pai"), com curva Catmull-Rom.
// MODO AUTOMÁTICO (se "Pontos Pai" estiver vazio): sobe em espiral à volta
// do nível inteiro, do chão até ao topo, sem configurar nada.
// Coloca-se numa Camera SEPARADA da MainCamera.
[RequireComponent(typeof(Camera))]
public class CameraCinematografica : MonoBehaviour
{
    [Header("Percurso")]
    public Transform pontosPai;            // objeto vazio cujos FILHOS são os pontos (por ordem)
    public float duracaoPorTroco = 4f;     // segundos entre dois pontos (maior = mais lento)
    public float atrasoInicial = 1.5f;     // espera antes de começar (deixa acabar o fade in)

    [Header("Modo automático (sem planos)")]
    public float duracaoAutomatica = 30f;  // duração total da espiral (segundos)
    public float voltas = 1.25f;           // número de voltas à volta do nível
    public float afastamento = 8f;         // distância extra ao nível (metros)

    [Header("Opções")]
    public bool ocultarUI = true;          // esconde o HUD durante o voo
    public bool repetir = false;           // volta ao início quando acaba
    public bool desligarNoFim = true;      // no fim volta à câmara do jogo

    Camera cam;
    Transform[] pontos;
    Canvas[] canvases;

    void Awake()
    {
        cam = GetComponent<Camera>();
        cam.depth = 100;                    // desenha por cima da MainCamera

        // Só pode haver um Audio Listener na cena (o da MainCamera)
        AudioListener ouvinte = GetComponent<AudioListener>();
        if (ouvinte != null) ouvinte.enabled = false;

        if (pontosPai != null)
        {
            pontos = new Transform[pontosPai.childCount];
            for (int i = 0; i < pontosPai.childCount; i++)
                pontos[i] = pontosPai.GetChild(i);
        }
    }

    IEnumerator Start()
    {
        if (ocultarUI)
        {
            canvases = FindObjectsByType<Canvas>();
            foreach (Canvas c in canvases) c.enabled = false;
        }

        // sem planos -> modo automático (espiral)
        if (pontos == null || pontos.Length < 2)
        {
            yield return StartCoroutine(Espiral());
            yield return StartCoroutine(Terminar());
            yield break;
        }

        // começa já no primeiro plano
        transform.SetPositionAndRotation(pontos[0].position, pontos[0].rotation);

        yield return new WaitForSeconds(atrasoInicial);

        do
        {
            for (int i = 0; i < pontos.Length - 1; i++)
            {
                Vector3 p0 = pontos[Mathf.Max(i - 1, 0)].position;
                Vector3 p1 = pontos[i].position;
                Vector3 p2 = pontos[i + 1].position;
                Vector3 p3 = pontos[Mathf.Min(i + 2, pontos.Length - 1)].position;
                Quaternion r1 = pontos[i].rotation;
                Quaternion r2 = pontos[i + 1].rotation;

                float t = 0f;
                while (t < 1f)
                {
                    t += Time.deltaTime / duracaoPorTroco;
                    float tt = Mathf.Clamp01(t);
                    transform.position = CatmullRom(p0, p1, p2, p3, tt);
                    transform.rotation = Quaternion.Slerp(r1, r2, Mathf.SmoothStep(0f, 1f, tt));
                    yield return null; // próximo frame
                }
            }
        }
        while (repetir);

        yield return StartCoroutine(Terminar());
    }

    IEnumerator Terminar()
    {
        // pequena pausa no último plano
        yield return new WaitForSeconds(1.5f);

        if (ocultarUI && canvases != null)
            foreach (Canvas c in canvases) c.enabled = true;

        if (desligarNoFim) cam.enabled = false;
    }

    // Sobe em espiral à volta de todas as peças do nível (ignora o chão)
    IEnumerator Espiral()
    {
        Bounds limites = new Bounds();
        bool primeiro = true;
        foreach (Renderer r in FindObjectsByType<Renderer>())
        {
            if (r.bounds.size.x > 50f || r.bounds.size.z > 50f) continue; // chão e objetos gigantes
            if (primeiro) { limites = r.bounds; primeiro = false; }
            else limites.Encapsulate(r.bounds);
        }

        Vector3 centro = limites.center;
        float raio = Mathf.Max(limites.extents.x, limites.extents.z) + afastamento;
        float yMin = limites.min.y + 2f;
        float yMax = limites.max.y + 4f;

        float t = 0f;
        while (t < 1f)
        {
            float tt = Mathf.Clamp01(t);
            float angulo = tt * voltas * 2f * Mathf.PI;
            float altura = Mathf.Lerp(yMin, yMax, Mathf.SmoothStep(0f, 1f, tt));
            float raioAtual = Mathf.Lerp(raio, raio * 0.6f, tt); // aproxima-se no fim

            Vector3 pos = new Vector3(centro.x + Mathf.Cos(angulo) * raioAtual, altura,
                                      centro.z + Mathf.Sin(angulo) * raioAtual);
            Vector3 alvo = new Vector3(centro.x, altura - 3f, centro.z);
            transform.position = pos;
            transform.rotation = Quaternion.LookRotation(alvo - pos);

            if (t == 0f) yield return new WaitForSeconds(atrasoInicial); // espera no 1.º plano
            t += Time.deltaTime / duracaoAutomatica;
            yield return null;
        }
    }

    // Curva suave que passa por todos os pontos
    Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float t2 = t * t;
        float t3 = t2 * t;
        return 0.5f * ((2f * p1) +
                       (-p0 + p2) * t +
                       (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
                       (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
    }
}
