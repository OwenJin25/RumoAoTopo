using UnityEngine;

// Baú do topo (Ficha 8 - desafio). A tampa roda num pivô animado ("AbrirBau").
public class BauController : MonoBehaviour
{
    public Animator bauAnimator; // Animator no "Pivo_Tampa"
    private bool isOpen = false;

    public bool EstaAberto { get { return isOpen; } }

    // Método público chamado pelo Raycasting
    public void OpenChest()
    {
        if (isOpen == false)
        {
            bauAnimator.Play("AbrirBau");
            isOpen = true;
            GameManager.instance.FimDeJogo();
        }
    }
}
