using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(AudioSource))]
public class PlayerFootsteps : MonoBehaviour
{
    [SerializeField] private AudioClip _footstepsLoop;
    [SerializeField, Range(0f, 1f)] private float _volume = 1f;
    [SerializeField] private float _minSpeed = 0.5f;

    private CharacterController _controller;
    private PlayerMovement      _movement;
    private AudioSource         _source;

    void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _movement   = GetComponent<PlayerMovement>();
        _source     = GetComponent<AudioSource>();

        _source.clip         = _footstepsLoop;
        _source.volume       = _volume;
        _source.loop         = true;
        _source.playOnAwake  = false;
        _source.spatialBlend = 0f;
    }

    void Update()
    {
        Vector3 horizontalVelocity = _controller.velocity;
        horizontalVelocity.y = 0f;

        // PlayerMovement gets disabled while a puzzle is focused, so no steps then.
        bool isWalking = _movement.enabled && _controller.isGrounded && horizontalVelocity.magnitude > _minSpeed;

        if (isWalking && !_source.isPlaying)
            _source.Play();
        else if (!isWalking && _source.isPlaying)
            _source.Stop();
    }
}