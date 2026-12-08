using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Plays a click sound when the player left-clicks THIS 3D object (or any of its children).
/// It does not depend on any other script, so it works for any clickable 3D button.
/// Add it to the object that has the Collider (the red square), assign a clip.
/// </summary>
public class WorldClickSoundTarget : MonoBehaviour
{
    [Header("Sound")]
    [SerializeField] private AudioClip clickClip;
    [Range(0f, 1f)]
    [SerializeField] private float volume = 1f;

    [Header("Detection")]
    [Tooltip("Leave empty to use Camera.main.")]
    [SerializeField] private Camera cam;
    [SerializeField] private float maxDistance = 100f;
    [SerializeField] private LayerMask layerMask = ~0;
    [Tooltip("Ignore clicks while the cursor is locked (normal first-person play).")]
    [SerializeField] private bool ignoreWhileCursorLocked = true;

    [Header("Debug")]
    [SerializeField] private bool debugLog = true;

    private void Start()
    {
        if (debugLog)
            Debug.Log($"[WorldClickSound] Listening on '{name}'. Clip assigned: {clickClip != null}", this);
    }

    private void Update()
    {
        if (!MousePressedThisFrame()) return;
        if (ignoreWhileCursorLocked && Cursor.lockState == CursorLockMode.Locked) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        Camera c = cam != null ? cam : Camera.main;
        if (c == null)
        {
            if (debugLog) Debug.LogWarning("[WorldClickSound] No camera found.", this);
            return;
        }

        Ray ray = c.ScreenPointToRay(GetMousePosition());
        RaycastHit[] hits = Physics.RaycastAll(ray, maxDistance, layerMask, QueryTriggerInteraction.Collide);
        if (hits.Length == 0) return;

        // Only the closest thing under the mouse counts, so objects behind walls stay silent.
        RaycastHit nearest = hits[0];
        for (int i = 1; i < hits.Length; i++)
            if (hits[i].distance < nearest.distance) nearest = hits[i];

        if (!nearest.collider.transform.IsChildOf(transform)) return;

        if (clickClip == null)
        {
            if (debugLog) Debug.LogWarning("[WorldClickSound] No click clip assigned.", this);
            return;
        }

        if (debugLog) Debug.Log($"[WorldClickSound] Playing click for '{name}'.", this);
        AudioSource.PlayClipAtPoint(clickClip, c.transform.position, volume);
    }

    private static bool MousePressedThisFrame()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
        return Input.GetMouseButtonDown(0);
#endif
    }

    private static Vector2 GetMousePosition()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
#else
        return Input.mousePosition;
#endif
    }
}