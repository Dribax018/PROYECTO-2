using UnityEngine;
using UnityEngine.UI;

public class AjustesSonido : MonoBehaviour
{
    [SerializeField] private Slider sliderGeneral;
    [SerializeField] private Slider sliderMusica;
    [SerializeField] private Slider sliderEfectos;

    private void Start()
    {
        sliderGeneral.value = PlayerPrefs.GetFloat("VolumenGeneral", 1f);
        sliderMusica.value = PlayerPrefs.GetFloat("VolumenMusica", 1f);
        sliderEfectos.value = PlayerPrefs.GetFloat("VolumenEfectos", 1f);

        CambiarGeneral(sliderGeneral.value);
        CambiarMusica(sliderMusica.value);
        CambiarEfectos(sliderEfectos.value);

        sliderGeneral.onValueChanged.AddListener(CambiarGeneral);
        sliderMusica.onValueChanged.AddListener(CambiarMusica);
        sliderEfectos.onValueChanged.AddListener(CambiarEfectos);
    }

    public void CambiarGeneral(float volumen)
    {
        AudioListener.volume = volumen;
        PlayerPrefs.SetFloat("VolumenGeneral", volumen);
    }

    public void CambiarMusica(float volumen)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Menu_backgroundSource.volume = volumen;
            AudioManager.Instance.Game_background.volume = volumen;
        }

        PlayerPrefs.SetFloat("VolumenMusica", volumen);
    }

    public void CambiarEfectos(float volumen)
    {
        SoundManager.CambiarVolumen(volumen);
        PlayerPrefs.SetFloat("VolumenEfectos", volumen);
    }

    private void OnDisable()
    {
        PlayerPrefs.Save();
    }
}
