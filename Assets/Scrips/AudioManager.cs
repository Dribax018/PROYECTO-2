using Unity.VisualScripting;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource Menu_backgroundSource;
    public AudioSource Game_background;
    private void Start()
    {
        //hay que hacer que
    }
    private void Awake()
    {

        DontDestroyOnLoad(gameObject);


    }
}
