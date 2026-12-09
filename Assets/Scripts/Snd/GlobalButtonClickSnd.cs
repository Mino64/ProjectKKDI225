using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class GlobalButtonClickSound : MonoBehaviour
{
    private static GlobalButtonClickSound _instance;

    [SerializeField] private AudioClip _clickClip;
    [SerializeField, Range(0f, 1f)] private float _volume = 1f;

    private AudioSource _source;

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        _source              = GetComponent<AudioSource>();
        _source.playOnAwake  = false;
        _source.spatialBlend = 0f;

        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    void Start()
    {
        if (_instance == this)
            RegisterAllButtons();   // covers the scene this object was placed in
    }

    void OnDestroy()
    {
        if (_instance != this)
            return;

        SceneManager.sceneLoaded -= HandleSceneLoaded;
        _instance = null;
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RegisterAllButtons();
    }

    private void RegisterAllButtons()
    {
        int count = 0;

        foreach (Button button in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            button.onClick.RemoveListener(PlayClick);   // avoids double registration
            button.onClick.AddListener(PlayClick);
            ++count;
        }

        Debug.Log($"[ClickSound] Registered {count} button(s) in scene '{SceneManager.GetActiveScene().name}'.");
    }

    
    public static void Play()
    {
        if (_instance != null)
            _instance.PlayClick();
    }

    private void PlayClick()
    {
        if (_clickClip == null)
        {
            Debug.LogWarning("[ClickSound] Button clicked but no click clip is assigned!", this);
            return;
        }

        Debug.Log($"[ClickSound] Playing click (volume {_volume}, source volume {_source.volume}, mute {_source.mute}).");
        _source.PlayOneShot(_clickClip, _volume);
    }
}