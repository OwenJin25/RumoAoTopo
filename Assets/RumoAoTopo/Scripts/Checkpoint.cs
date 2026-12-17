using UnityEngine;

// Zona trigger no checkpoint. Guarda o ponto de respawn e mostra o botão da ponte.
public class Checkpoint : MonoBehaviour
{
    public Transform pontoRespawn;
    public bool mostrarBotaoPonte = true;
    bool usado = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instance.DefinirCheckpoint(pontoRespawn.position, mostrarBotaoPonte && !usado);
            usado = true;
        }
    }
}
