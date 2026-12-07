//using Unity.VisualScripting;
//using UnityEngine;
//using UnityEngine.SceneManagement;

//public class AudioManager : MonoBehaviour
//{
//    public AudioSource Menu_backgroundSource;
//    public AudioSource Game_background;

//    public AudioClip menu_musica;
//    public AudioClip game_musica;
//    public static AudioManager Instance;

//    private void Start()
//    {
//        Scene scene = SceneManager.GetActiveScene();

//        if (scene.name == "MENU_IINICIAL" ||
//            scene.name == "OPCIONES_IINICIAL" ||
//            scene.name == "CREDITOS_IINICIAL")
//        {
//            //Menu_backgroundSource.Play();
//            ////Game_background.Stop();
//            AudioSource menu_musica = Menu_backgroundSource;
//            menu_musica.loop = true;
//            menu_musica.Play();
//        }
//    }
//        public void StartMusicGame()
//        {
//        Game_background.Play();
//        Menu_backgroundSource.Stop();
//        AudioSource game_musica = Game_background;
//        game_musica.loop = true;
//        game_musica.Play();
//         }
//    private void Awake()
//    {
//        Instance = this;
//        DontDestroyOnLoad(gameObject);
//    }
//}

using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource Menu_backgroundSource;
    public AudioSource Game_background;

    [Header("Audio Clips")]
    public AudioClip menu_musica;
    public AudioClip game_musica;

    private void Awake()
    {
        // Comprobar si ya existe una instancia
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Mantener el AudioManager entre escenas
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;

        ComprobarMusica();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ComprobarMusica();
    }

    private void ComprobarMusica()
    {
        string escena = SceneManager.GetActiveScene().name;

        if (escena == "MENU_IINICIAL" ||
            escena == "OPCIONES_IINICIAL" ||
            escena == "CREDITOS_IINICIAL")
        {
            StartMusicMenu();
        }
    }

    public void StartMusicMenu()
    {
        if (Game_background.isPlaying)
            Game_background.Stop();

        if (!Menu_backgroundSource.isPlaying)
        {
            Menu_backgroundSource.clip = menu_musica;
            Menu_backgroundSource.loop = true;
            Menu_backgroundSource.Play();
        }
    }

    public void StartMusicGame()
    {
        if (Menu_backgroundSource.isPlaying)
            Menu_backgroundSource.Stop();

        if (!Game_background.isPlaying)
        {
            Game_background.clip = game_musica;
            Game_background.loop = true;
            Game_background.Play();
        }
    }

    public void StopMusic()
    {
        Menu_backgroundSource.Stop();
        Game_background.Stop();
    }
}
