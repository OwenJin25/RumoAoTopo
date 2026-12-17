using UnityEngine;

// Roda o colecionável continuamente (Ficha 7 - CoinRotation)
public class Rotacao : MonoBehaviour
{
    public float velocidade = 90f; // graus por segundo

    void Update()
    {
        transform.Rotate(0f, velocidade * Time.deltaTime, 0f);
    }
}
