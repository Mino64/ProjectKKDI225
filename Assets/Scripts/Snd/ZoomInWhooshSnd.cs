using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PuzzleFocusSound : MonoBehaviour
{
    [SerializeField] private PuzzleFocus  _focus;
    [SerializeField] private Interactive  _trigger;
    [SerializeField] private AudioClip    _zoomInClip;
    [SerializeField, Range(0f, 1f)] private float _zoomInVolume = 1f;
    [Space(10)]
    [SerializeField] private AudioClip    _zoomOutClip;   // optional, leave empty for silence
    [SerializeField, Range(0f, 1f)] private float _zoomOutVolume = 1f;

    private AudioSource _source;

    void Awake()
    {
        _source              = GetComponent<AudioSource>();
        _source.playOnAwake  = false;
        _source.spatialBlend = 0f;
    }

    void Start()
    {
        
        _trigger.OnInteract  += HandleZoomIn;
    
        _focus.OnFocusExited += HandleZoomOut;
    }

    void OnDestroy()
    {
        if (_trigger != null) _trigger.OnInteract  -= HandleZoomIn;
        if (_focus   != null) _focus.OnFocusExited -= HandleZoomOut;
    }

    private void HandleZoomIn()  => Play(_zoomInClip, _zoomInVolume);
    private void HandleZoomOut() => Play(_zoomOutClip, _zoomOutVolume);

    private void Play(AudioClip clip, float volume)
    {
        if (clip != null)
            _source.PlayOneShot(clip, volume);
    }
}