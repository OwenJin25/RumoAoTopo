using UnityEngine;

// Colocar numa zona trigger à volta do baú.
public class BauInteracao : MonoBehaviour
{
    [SerializeField] BauController bau;
    bool jogadorPerto = false;

    void Update()
    {
        if (!jogadorPerto || bau == null || bau.EstaAberto) return;

        if (TeclaInteracaoPremida())
        {
            jogadorPerto = false;
            bau.OpenChest();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && bau != null && !bau.EstaAberto)
        {
            jogadorPerto = true;
            GameManager.instance.MostrarInteracao("Prima [E] para abrir o baú");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            jogadorPerto = false;
            GameManager.instance.MostrarInteracao("");
        }
    }

    bool TeclaInteracaoPremida()
    {
#if ENABLE_INPUT_SYSTEM
        if (UnityEngine.InputSystem.Keyboard.current != null &&
            UnityEngine.InputSystem.Keyboard.current.eKey.wasPressedThisFrame)
            return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.E))
            return true;
#endif
        return false;
    }
}