using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public AudioSource Menu_backgroundSource;
    public AudioSource Game_background;

    public AudioClip menu_musica;
    public AudioClip game_musica;
    public static AudioManager Instance;

    private void Start()
    {
        Scene scene = SceneManager.GetActiveScene();

        if (scene.name == "MENU_IINICIAL" ||
            scene.name == "OPCIONES_IINICIAL" ||
            scene.name == "CREDITOS_IINICIAL")
        {
            //Menu_backgroundSource.Play();
            ////Game_background.Stop();
            AudioSource menu_musica = Menu_backgroundSource;
            menu_musica.loop = true;
            menu_musica.Play();
        }
        else if(scene.name =="MapGeneration")
        {

        }
    }
        public void StartMusicGame()
        {
        //Game_background.Play();
        ////Menu_backgroundSource.Stop();
        AudioSource game_musica = Game_background;
        game_musica.loop = true;
        game_musica.Play();
         }
    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}