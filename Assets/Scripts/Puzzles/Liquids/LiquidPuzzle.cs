using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class LiquidPuzzle : Puzzle
{
    [SerializeField] private PuzzleFocus _focus;
    [SerializeField] private PuzzleBottle[] _puzzleBottles;
    [SerializeField] private Renderer _container;
    [SerializeField] private GameObject _errorLight;
    [SerializeField] private float _errorDuration = 0.6f;
    [Space(15)]
    [SerializeField] private PuzzleBottle _targetBottle;
    [SerializeField] private FluidType[] _recipe;
    [Space(15)]
    [SerializeField] private InputActionReference _clickAction;
    [SerializeField] private InputActionReference _pointAction;
    [SerializeField] private LayerMask _clickMask = ~0;
    [SerializeField] private float _maxClickDistance = 10f;

    private Bottle[] _bottles;
    private FluidType _heldFluid;
    private Coroutine _errorRoutine;

    public IReadOnlyList<FluidType> Recipe => _recipe;

    void Start()
    {
        _bottles = new Bottle[_puzzleBottles.Length];

        for (int i = 0; i < _bottles.Length; ++i)
        {
            _bottles[i] = new Bottle(_puzzleBottles[i].InitialFluids, _puzzleBottles[i].Capacity);
            _puzzleBottles[i].Show(_bottles[i].Fluids);
        }

        _container.enabled = false;
        _errorLight.SetActive(false);
    }

    void Update()
    {
        if (!IsSolved && _focus.IsFocused && _clickAction.action.WasPressedThisFrame())
            TryClick();
    }

    private void TryClick()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        Ray ray = _focus.Cam.ScreenPointToRay(_pointAction.action.ReadValue<Vector2>());

        if (!Physics.Raycast(ray, out RaycastHit hit, _maxClickDistance, _clickMask, QueryTriggerInteraction.Ignore))
            return;

        for (int i = 0; i < _puzzleBottles.Length; ++i)
        {
            if (hit.collider == _puzzleBottles[i].Button)
                UseBottle(i);
        }
    }

    private void UseBottle(int index)
    {
        Bottle bottle = _bottles[index];

        if (_heldFluid == null ? bottle.IsEmpty : bottle.IsFull)
        {
            ShowError();
            return;
        }

        if (_heldFluid == null)
        {
            _heldFluid = bottle.Pop();
            _container.sharedMaterial = _heldFluid.Material;
        }
        else
        {
            bottle.Push(_heldFluid);
            _heldFluid = null;
        }

        _container.enabled = _heldFluid != null;
        _puzzleBottles[index].Show(bottle.Fluids);

        if (IsSolutionReached())
            MarkSolved();
    }

    private bool IsSolutionReached()
    {
        int targetIndex = System.Array.IndexOf(_puzzleBottles, _targetBottle);

        return _bottles[targetIndex].Matches(_recipe);
    }

    private void ShowError()
    {
        if (_errorRoutine != null)
            StopCoroutine(_errorRoutine);

        _errorRoutine = StartCoroutine(ErrorRoutine());
    }

    private IEnumerator ErrorRoutine()
    {
        _errorLight.SetActive(true);

        yield return new WaitForSeconds(_errorDuration);

        _errorLight.SetActive(false);
    }

}
