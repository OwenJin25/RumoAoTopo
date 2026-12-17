using System.Collections;
using UnityEngine;

// Plataforma que aparece e desaparece periodicamente (evento periódico com Coroutine).
public class PlataformaPeriodica : MonoBehaviour
{
    public float tempoVisivel = 2.5f;
    public float tempoInvisivel = 1.5f;

    Renderer rend;
    Collider[] colliders;

    void Start()
    {
        rend = GetComponent<Renderer>();
        colliders = GetComponents<Collider>();
        StartCoroutine(Ciclo());
    }

    IEnumerator Ciclo()
    {
        while (true)
        {
            Mostrar(true);
            yield return new WaitForSeconds(tempoVisivel);

            // aviso: pisca 3 vezes antes de desaparecer
            for (int i = 0; i < 3; i++)
            {
                rend.enabled = false;
                yield return new WaitForSeconds(0.15f);
                rend.enabled = true;
                yield return new WaitForSeconds(0.15f);
            }

            Mostrar(false);
            yield return new WaitForSeconds(tempoInvisivel);
        }
    }

    void Mostrar(bool visivel)
    {
        rend.enabled = visivel;
        foreach (Collider c in colliders) c.enabled = visivel;
    }
}
