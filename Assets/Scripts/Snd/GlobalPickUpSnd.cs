using UnityEngine;

// One instance per gameplay scene, on any object (e.g. an empty "Audio" object).
[RequireComponent(typeof(AudioSource))]
public class PickupSound : MonoBehaviour
{
    [SerializeField] private AudioClip _pickupClip;
    [SerializeField, Range(0f, 1f)] private float _volume = 1f;

    private AudioSource     _source;
    private PlayerInventory _inventory;

    void Awake()
    {
        _source              = GetComponent<AudioSource>();
        _source.playOnAwake  = false;
        _source.spatialBlend = 0f;
    }

    void Start()
    {
        _inventory = InteractionManager.instance.inventory;

        if (_inventory == null)
        {
            Debug.LogError("[PickupSound] Inventory is null, cannot subscribe.", this);
            return;
        }

        _inventory.OnAdded += HandleAdded;
        Debug.Log("[PickupSound] Subscribed to inventory.", this);
    }

    void OnDestroy()
    {
        if (_inventory != null)
            _inventory.OnAdded -= HandleAdded;
    }

    private void HandleAdded(int slot, Interactive item)
    {
        if (_pickupClip == null)
        {
            Debug.LogWarning("[PickupSound] Item added but no pickup clip is assigned!", this);
            return;
        }

        Debug.Log($"[PickupSound] Playing pickup (volume {_volume}, source volume {_source.volume}, mute {_source.mute}).", this);
        _source.PlayOneShot(_pickupClip, _volume);
    }
}