using UnityEngine;

// Fade de ecrã (Ficha 5). Está na "Fade_Image" com um Animator Controller
// que tem dois parâmetros Trigger: "FadeOut" e "FadeIn".
public class FadeController : MonoBehaviour
{
    Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void FadeOut()
    {
        animator.ResetTrigger("FadeIn");
        animator.SetTrigger("FadeOut");
    }

    public void FadeIn()
    {
        animator.ResetTrigger("FadeOut");
        animator.SetTrigger("FadeIn");
    }
}
