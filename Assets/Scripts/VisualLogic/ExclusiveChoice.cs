using UnityEngine;

public class ExclusiveChoice : MonoBehaviour
{
    [SerializeField] private ChoiceOption[] _options;

    private ChoiceOption _current;

    private void Start()
    {
        foreach (ChoiceOption option in _options)
            option.OnChosen += HandleChosen;
    }

    private void OnDestroy()
    {
        foreach (ChoiceOption option in _options)
        {
            if (option != null)
                option.OnChosen -= HandleChosen;
        }
    }

    private void HandleChosen(ChoiceOption option)
    {
        if (option == _current)
            return;

        if (_current != null)
            _current.Apply(false);

        _current = option;
        _current.Apply(true);
    }

}