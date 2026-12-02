using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public AudioSource Menu_backgroundSource;
    public AudioSource Game_background;

    private void Start()
    {
        Scene scene = SceneManager.GetActiveScene();

        if (scene.name == "MENU_IINICIAL" ||
            scene.name == "OPCIONES_IINICIAL" ||
            scene.name == "CREDITOS_IINICIAL")
        {
            Menu_backgroundSource.Play();
            //Game_background.Stop();
        }
        else if(scene.name =="MapGeneration")
        {
            Game_background.Play();
            //Menu_backgroundSource.Stop();
        }
    }

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
}