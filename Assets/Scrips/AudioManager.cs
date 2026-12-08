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
//            Game_background.Stop();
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
        CambiarMusica();
    }

    private void Awake()
{
    if (Instance != null && Instance != this)
    {
        Destroy(gameObject);
        return;
    }

    Instance = this;

    AudioListener.volume = PlayerPrefs.GetFloat("VolumenGeneral", 1f);

    Menu_backgroundSource.volume = PlayerPrefs.GetFloat("VolumenMusica", 1f);

    Game_background.volume = PlayerPrefs.GetFloat("VolumenMusica", 1f);
    
    DontDestroyOnLoad(gameObject);
    SceneManager.sceneLoaded += OnSceneLoaded;
}

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        CambiarMusica();
    }

    private void CambiarMusica()
{
    Scene scene = SceneManager.GetActiveScene();

    if (scene.name == "MENU_IINICIAL" ||
        scene.name == "OPCIONES_IINICIAL" ||
        scene.name == "CREDITOS_IINICIAL" ||
        scene.name == "SONIDO_IINICIAL 2" ||
        scene.name == "CONTROLES_IINICIAL 1")
    {
        Game_background.Stop();

        Menu_backgroundSource.loop = true;

        if (!Menu_backgroundSource.isPlaying)
            Menu_backgroundSource.Play();
    }
    else
    {
        StartMusicGame();
    }
}

    public void StartMusicGame()
    {
        Menu_backgroundSource.Stop();

        Game_background.loop = true;

        if (!Game_background.isPlaying)
            Game_background.Play();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}

//using UnityEngine;

//public class AudioManager : MonoBehaviour
//{
//    public static AudioManager Instance;

//    [Header("Audio Sources")]
//    public AudioSource Menu_backgroundSource;
//    public AudioSource Game_background;

//    [Header("Audio Clips")]
//    public AudioClip menu_musica;
//    public AudioClip game_musica;

//    private void Awake()
//    {
//        if (Instance != null && Instance != this)
//        {
//            Destroy(gameObject);
//            return;
//        }

//        Instance = this;
//        DontDestroyOnLoad(gameObject);
//    }

//    // Música del menú
//    public void StartMusicMenu()
//    {
//        Game_background.Stop();

//        Menu_backgroundSource.clip = menu_musica;
//        Menu_backgroundSource.loop = true;
//        Menu_backgroundSource.Play();
//    }

//    // Música del juego
//    public void StartMusicGame()
//    {
//        Menu_backgroundSource.Stop();

//        Game_background.clip = game_musica;
//        Game_background.loop = true;
//        Game_background.Play();
//    }

//    // Parar toda la música
//    public void StopMusic()
//    {
//        Menu_backgroundSource.Stop();
//        Game_background.Stop();
//    }
//}
