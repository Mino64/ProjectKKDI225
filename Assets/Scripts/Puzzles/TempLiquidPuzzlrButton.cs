using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider))]
public class TempLiquidPuzzlrButton : MonoBehaviour
{
    [SerializeField] private PuzzleFocus            _focus;
    [SerializeField] private InputActionReference   _clickAction;
    [SerializeField] private InputActionReference   _pointAction;
    [SerializeField] private LayerMask              _clickMask = ~0;
    [SerializeField] private float                  _maxClickDistance = 10f;
    [SerializeField] private int                    _sceneIndex = 2;
    [SerializeField] private float                  _delay = 1f;

    private Collider    _collider;
    private bool        _isUnlocked;
    private bool        _isLoading;

    private void Awake()
    {
        _collider           = GetComponent<Collider>();
        _collider.enabled   = false;
    }

    private void Update()
    {
        if (_isUnlocked && !_isLoading && _focus.IsFocused && _clickAction.action.WasPressedThisFrame())
            TryClick();
    }

    public void Unlock()
    {
        _isUnlocked         = true;
        _collider.enabled   = true;
    }

    private void TryClick()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        Ray ray = _focus.Cam.ScreenPointToRay(_pointAction.action.ReadValue<Vector2>());

        if (Physics.Raycast(ray, out RaycastHit hit, _maxClickDistance, _clickMask, QueryTriggerInteraction.Ignore) && hit.collider == _collider)
            StartCoroutine(LoadScene());
    }

    private IEnumerator LoadScene()
    {
        _isLoading = true;

        yield return new WaitForSeconds(_delay);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible   = true;

        SceneManager.LoadScene(_sceneIndex);
    }

}
