using UnityEngine;

// Trigger junto ao chão: se o jogador cair, volta ao último checkpoint (com fade).
public class ZonaDeQueda : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            GameManager.instance.Queda();
    }
}
