using UnityEngine;

public class SlotChoiceLink : MonoBehaviour
{
    [SerializeField] private DropSlot       _slot;
    [SerializeField] private ChoiceOption   _option;

    void Start()
    {
        _slot.OnFilled  += HandleFilled;
        _slot.OnCleared += HandleCleared;
    }

    void OnDestroy()
    {
        if (_slot != null)
        {
            _slot.OnFilled  -= HandleFilled;
            _slot.OnCleared -= HandleCleared;
        }
    }

    private void HandleFilled(DropSlot slot)
    {
        _option.Choose();
    }

    private void HandleCleared(DropSlot slot)
    {
        _option.Release();
    }

}