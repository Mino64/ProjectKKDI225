using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ButtonBeforeLiquids : Puzzle
{
    [SerializeField] private PuzzleFocus _focus;
    [SerializeField] private Collider _button;
    [SerializeField] private InputActionReference _clickAction;
    [SerializeField] private InputActionReference _pointAction;
    [SerializeField] private LayerMask _clickMask = ~0;
    [SerializeField] private float _maxClickDistance = 10f;

    void Update()
    {
        if (!IsSolved && _focus.IsFocused && _clickAction.action.WasPressedThisFrame())
            TryPress();
    }

    private void TryPress()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        Ray ray = _focus.Cam.ScreenPointToRay(_pointAction.action.ReadValue<Vector2>());

        if (Physics.Raycast(ray, out RaycastHit hit, _maxClickDistance, _clickMask, QueryTriggerInteraction.Ignore) && hit.collider == _button)
            MarkSolved();
    }

}