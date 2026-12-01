using System.Collections.Generic;
using UnityEngine;

public class EndCondition : MonoBehaviour
{
    [SerializeField] private Interactive[]          _syringes;
    [SerializeField] private Interactive[]          _targets;
    [SerializeField] private TempLiquidPuzzlrButton      _button;

    private HashSet<Interactive> _placed = new HashSet<Interactive>();

    void Start()
    {
        foreach (Interactive syringe in _syringes)
            syringe.OnInteract += () => HandleInteract(syringe);
    }

    private void HandleInteract(Interactive syringe)
    {
        if (!IsOnTarget(syringe))
            return;

        _placed.Add(syringe);

        if (_placed.Count == _syringes.Length)
            _button.Unlock();
    }

    private bool IsOnTarget(Interactive syringe)
    {
        foreach (Interactive target in _targets)
        {
            if (syringe.transform.parent == target.transform)
                return true;
        }

        return false;
    }

}