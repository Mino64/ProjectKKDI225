using System;
using UnityEngine;

public class ChoiceOption : MonoBehaviour
{
    [SerializeField] private PowerSwap[] _swaps;
    [SerializeField] private Interactive[] _unlocks;

    private Interactive _interactive;

    public event Action<ChoiceOption> OnChosen;
    public event Action<ChoiceOption> OnReleased;

    void Awake()
    {
        TryGetComponent(out _interactive);
    }

    void Start()
    {
        if (_interactive != null)
            _interactive.OnInteract += Choose;
    }

    void OnDestroy()
    {
        if (_interactive != null)
            _interactive.OnInteract -= Choose;
    }

    public void Choose()
    {
        OnChosen?.Invoke(this);
    }
    public void Release()
    {
        OnReleased?.Invoke(this);
    }

    public void Apply(bool active)
    {
        foreach (PowerSwap swap in _swaps)
            swap.SetPowered(active);

        foreach (Interactive unlock in _unlocks)
        {
            if (active && !unlock.isEnabled)
                unlock.Enable();
            else if (!active && unlock.isEnabled)
                unlock.Disable();
        }
    }

}