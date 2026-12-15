using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class SudokuPuzzle : MonoBehaviour
{
    [SerializeField] private PuzzleFocus            _focus;
    [SerializeField] private DropSlot[]             _slots;
    [SerializeField] private InputActionReference   _clickAction;
    [SerializeField] private InputActionReference   _pointAction;
    [SerializeField] private LayerMask              _pieceMask = ~0;
    [SerializeField] private float                  _maxClickDistance = 10f;

    private DragPiece   _held;
    private Plane       _dragPlane;
    private Vector3     _grabOffset;

    void Start()
    {
        _focus.OnFocusExited += CancelDrag;
    }

    void OnDestroy()
    {
        if (_focus != null)
            _focus.OnFocusExited -= CancelDrag;
    }

    void Update()
    {
        if (!_focus.IsFocused)
            return;

        if (_held == null)
        {
            if (_clickAction.action.WasPressedThisFrame())
                TryPickUp();
        }
        else if (_clickAction.action.WasReleasedThisFrame())
            Drop();
        else
            UpdateDrag();
    }

    private void TryPickUp()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        Ray ray = GetPointerRay();

        if (Physics.Raycast(ray, out RaycastHit hit, _maxClickDistance, _pieceMask, QueryTriggerInteraction.Ignore))
        {
            DragPiece piece = hit.collider.GetComponent<DragPiece>();

            if (piece != null)
                BeginDrag(piece, ray);
        }
    }

    private void BeginDrag(DragPiece piece, Ray ray)
    {
        _held = piece;
        _held.LeaveSlot();

        _dragPlane = new Plane(-_focus.Cam.transform.forward, _held.transform.position);

        if (_dragPlane.Raycast(ray, out float distance))
            _grabOffset = _held.transform.position - ray.GetPoint(distance);
        else
            _grabOffset = Vector3.zero;
    }

    private void UpdateDrag()
    {
        Ray ray = GetPointerRay();

        if (_dragPlane.Raycast(ray, out float distance))
            _held.MoveTo(ray.GetPoint(distance) + _grabOffset);
    }

    private void Drop()
    {
        DropSlot slot = FindSlot(_held.transform.position);

        if (slot != null)
            _held.PlaceIn(slot);
        else
            _held.ReturnHome();

        _held = null;
    }

    private void CancelDrag()
    {
        if (_held == null)
            return;

        _held.ReturnHome();
        _held = null;
    }

    private DropSlot FindSlot(Vector3 position)
    {
        DropSlot    nearest         = null;
        float       nearestDistance = float.MaxValue;

        foreach (DropSlot slot in _slots)
        {
            float distance = slot.DistanceTo(position);

            if (slot.CanAccept(position) && distance < nearestDistance)
            {
                nearest         = slot;
                nearestDistance = distance;
            }
        }

        return nearest;
    }

    private Ray GetPointerRay()
    {
        return _focus.Cam.ScreenPointToRay(_pointAction.action.ReadValue<Vector2>());
    }

}