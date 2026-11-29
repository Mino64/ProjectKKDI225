using System;
using UnityEngine;

[RequireComponent(typeof(Interactive))]
public class ChoiceOption : MonoBehaviour
{
    [SerializeField] private PowerSwap[]    _swaps;
    [SerializeField] private Interactive[]  _unlocks;

    private Interactive _interactive;

    public event Action<ChoiceOption> OnChosen;

    private void Awake()
    {
        _interactive = GetComponent<Interactive>();
    }

    private void Start()
    {
        _interactive.OnInteract += HandleInteract;
    }

    private void OnDestroy()
    {
        _interactive.OnInteract -= HandleInteract;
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

    private void HandleInteract()
    {
        OnChosen?.Invoke(this);
    }

}