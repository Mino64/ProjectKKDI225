using UnityEngine;

public class SlotChoiceLink : MonoBehaviour
{
    [SerializeField] private DropSlot       _slot;
    [SerializeField] private ChoiceOption   _option;

    void Start()
    {
        _slot.OnFilled += HandleFilled;
    }

    void OnDestroy()
    {
        if (_slot != null)
            _slot.OnFilled -= HandleFilled;
    }

    private void HandleFilled(DropSlot slot)
    {
        _option.Choose();
    }

}