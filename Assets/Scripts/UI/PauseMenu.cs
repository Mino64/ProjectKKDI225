using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject             _pausePanel;
    [SerializeField] private InputActionReference   _pauseAction;
    [SerializeField] private Behaviour[]            _disabledWhilePaused;
    [SerializeField] private MonoBehaviour[]        _pauseBlockers;

    private IPauseBlocker[] _blockers;

    public bool IsPaused { get; private set; }

    void Start()
    {
        _blockers = new IPauseBlocker[_pauseBlockers.Length];

        for (int i = 0; i < _pauseBlockers.Length; ++i)
        {
            _blockers[i] = _pauseBlockers[i] as IPauseBlocker;

            if (_blockers[i] == null)
                Debug.LogWarning(_pauseBlockers[i].name + " does not implement IPauseBlocker.", this);
        }

        _pausePanel.SetActive(false);
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (!_pauseAction.action.WasPressedThisFrame())
            return;

        if (IsPaused)
            Resume();
        else if (!IsPauseBlocked())
            Pause();
    }

    public void Resume()
    {
        IsPaused = false;

        _pausePanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;

        SetBehavioursEnabled(true);
        Time.timeScale = 1f;
    }

    private void Pause()
    {
        IsPaused = true;

        Time.timeScale = 0f;
        SetBehavioursEnabled(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible   = true;

        _pausePanel.SetActive(true);
    }

    private bool IsPauseBlocked()
    {
        foreach (IPauseBlocker blocker in _blockers)
        {
            if (blocker != null && blocker.BlocksPause)
                return true;
        }

        return false;
    }

    private void SetBehavioursEnabled(bool enabled)
    {
        foreach (Behaviour behaviour in _disabledWhilePaused)
            behaviour.enabled = enabled;
    }

}