using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;


[RequireComponent(typeof(Collider))]
public class WorldButtonClickSound : MonoBehaviour
{
    [SerializeField] private PuzzleFocus            _focus;
    [SerializeField] private InputActionReference   _clickAction;
    [SerializeField] private InputActionReference   _pointAction;
    [SerializeField] private LayerMask              _clickMask = ~0;
    [SerializeField] private float                  _maxClickDistance = 10f;

    private Collider    _collider;
    private bool        _hasPlayed;

    void Awake()
    {
        _collider = GetComponent<Collider>();
    }

    void Update()
    {
        if (_hasPlayed || !_focus.IsFocused || !_clickAction.action.WasPressedThisFrame())
            return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        Ray ray = _focus.Cam.ScreenPointToRay(_pointAction.action.ReadValue<Vector2>());

        if (Physics.Raycast(ray, out RaycastHit hit, _maxClickDistance, _clickMask, QueryTriggerInteraction.Ignore) && hit.collider == _collider)
        {
            _hasPlayed = true;   // the original script ignores further clicks once loading starts
            GlobalButtonClickSound.Play();
        }
    }
}