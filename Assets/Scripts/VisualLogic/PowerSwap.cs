using UnityEngine;

public class PowerSwap : MonoBehaviour
{

    [SerializeField] private Interactive _source;
    [SerializeField] private GameObject _unpowered;
    [SerializeField] private GameObject _powered;

    private void Start()
    {
        SetPowered(false);

        if (_source != null)
            _source.OnInteract += HandleSourceInteract;
    }

    private void OnDestroy()
    {
        if (_source != null)
            _source.OnInteract -= HandleSourceInteract;
    }

    public void SetPowered(bool powered)
    {
        _unpowered.SetActive(!powered);
        _powered.SetActive(powered);
    }

    private void HandleSourceInteract()
    {
        SetPowered(true);
    }

}
