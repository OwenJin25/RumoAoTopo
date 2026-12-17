using UnityEngine;

// Ponte levadiça (Ficha 4). Está no "Pivo_Ponte" (objeto vazio na dobradiça).
// O método BaixarPonte() é chamado pelo evento OnClick() do botão de UI.
public class PonteController : MonoBehaviour
{
    public Animator ponteAnimator;
    bool baixada = false;

    public void BaixarPonte()
    {
        if (baixada) return;
        ponteAnimator.Play("BaixarPonte");
        baixada = true;
        GameManager.instance.PonteBaixada();
    }
}
