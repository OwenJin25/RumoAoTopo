using UnityEngine;

// Gema colecionável (Prefab). O Collider tem "Is Trigger" ativo.
public class Colecionavel : MonoBehaviour
{
    bool apanhada = false;

    void OnTriggerEnter(Collider other)
    {
        if (apanhada) return;
        if (other.CompareTag("Player"))
        {
            apanhada = true;
            GameManager.instance.ApanharGema(); // pontuação + som (PlayOneShot)
            Destroy(gameObject);
        }
    }
}
