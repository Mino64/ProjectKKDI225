using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class SapButtons : MonoBehaviour
{
    [SerializeField] private Interactive[]  _buttons;
    [SerializeField] private PowerSwap[]    _glows;
    [SerializeField] private UIManager      _uiManager;
    [SerializeField] private string         _completedMessage = "Sap sent to the liquid mixer (no power)";
    [SerializeField] private float          _messageDelay     = 2f;
    [SerializeField] private float          _messageDuration  = 4f;
    [SerializeField] private UnityEvent     _onAllPressed;

    private int _pressedCount;

    private void Start()
    {
        for (int i = 0; i < _buttons.Length; ++i)
        {
            PowerSwap glow = _glows[i];

            _buttons[i].OnReady     += () => glow.SetPowered(true);
            _buttons[i].OnInteract  += HandlePressed;
        }
    }

    private void HandlePressed()
    {
        ++_pressedCount;

        if (_pressedCount == _buttons.Length)
            StartCoroutine(CompleteRoutine());
    }

    private IEnumerator CompleteRoutine()
    {
        yield return new WaitForSeconds(_messageDelay);

        _uiManager.ShowFeedbackPanel(_completedMessage, _messageDuration);
        _onAllPressed.Invoke();
    }

}