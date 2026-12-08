using UnityEngine;


public enum SoundType //los tipos de sonidos
{
    avion,
    pisadas,
    agua
}
[RequireComponent(typeof(AudioSource))]
public class Sound_man : MonoBehaviour
{
    [SerializeField] private AudioClip[] soundlist;
    private static Sound_man instance;
    private AudioSource audiosource;


    private void Start()
    {
        audiosource = GetComponent<AudioSource>();
    }
    private void Awake()
    {
        instance = this;
    }
    public static void playSound(SoundType sound,float volume = 1)//soundtype, volume
    {
        instance.audiosource.PlayOneShot(instance.soundlist[(int)sound],volume);    
    }
}
