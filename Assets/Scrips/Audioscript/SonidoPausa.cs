using UnityEngine;

public class SonidoPausa : MonoBehaviour
{
    [SerializeField] private GameObject panelSonido;

    public void AbrirSonido()
    {
        panelSonido.SetActive(true);
    }

    public void CerrarSonido()
    {
        panelSonido.SetActive(false);
    }

    private void OnDisable()
    {
        panelSonido.SetActive(false);
    }
}