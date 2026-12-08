using UnityEngine;

public enum SoundType
{
    pisadas,
    avion,
    agua,
    muerte
}

[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioClip[] soundList;

    private static SoundManager instance;
    private AudioSource audioSource;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        audioSource = GetComponent<AudioSource>();

        audioSource.volume = PlayerPrefs.GetFloat("VolumenEfectos", 1f);

        DontDestroyOnLoad(gameObject);
    }

    public static void PlaySound(SoundType sound, float volume = 1)
    {
        if (instance == null) return;
        if (instance.audioSource == null) return;
        if (instance.soundList == null) return;

        int indice = (int)sound;

        if (indice >= instance.soundList.Length) return;
        if (instance.soundList[indice] == null) return;

        instance.audioSource.PlayOneShot(instance.soundList[indice], volume);
    }

    public static void CambiarVolumen(float volumen)
{
    if (instance != null && instance.audioSource != null)
    {
        instance.audioSource.volume = volumen;
    }
}
}