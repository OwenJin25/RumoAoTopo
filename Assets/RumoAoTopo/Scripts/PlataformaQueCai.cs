using System.Collections;
using UnityEngine;

// Plataforma com RigidBody: começa Is Kinematic e cai pouco depois de ser pisada.
// Tem dois colliders: um sólido e um trigger por cima (deteta o jogador).
[RequireComponent(typeof(Rigidbody))]
public class PlataformaQueCai : MonoBehaviour
{
    public float atraso = 1.5f;      // segundos até cair
    public float tempoReset = 4f;    // segundos até voltar ao sítio

    Rigidbody rb;
    Renderer rend;
    Vector3 posInicial;
    Quaternion rotInicial;
    Color corInicial;
    bool ativa = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rend = GetComponent<Renderer>();
        rb.isKinematic = true;
        posInicial = transform.position;
        rotInicial = transform.rotation;
        corInicial = rend.material.color;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!ativa && other.CompareTag("Player"))
            StartCoroutine(Cair());
    }

    IEnumerator Cair()
    {
        ativa = true;

        // aviso: a plataforma pisca a vermelho antes de cair
        for (int i = 0; i < 3; i++)
        {
            rend.material.color = Color.red;
            yield return new WaitForSeconds(atraso / 6f);
            rend.material.color = corInicial;
            yield return new WaitForSeconds(atraso / 6f);
        }

        rb.isKinematic = false;                  // a gravidade passa a atuar
        yield return new WaitForSeconds(tempoReset);

        rb.isKinematic = true;                   // repõe a plataforma
        transform.SetPositionAndRotation(posInicial, rotInicial);
        ativa = false;
    }
}
