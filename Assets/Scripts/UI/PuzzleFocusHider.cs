using UnityEngine;

public class PuzzleFocusHider : MonoBehaviour
{
    [SerializeField] private PuzzleFocus[]  _focuses;
    [SerializeField] private GameObject[]   _hiddenWhileFocused;

    void Start()
    {
        foreach (PuzzleFocus focus in _focuses)
        {
            focus.OnFocusEntered += Hide;
            focus.OnFocusExited  += Show;
        }
    }

    void OnDestroy()
    {
        foreach (PuzzleFocus focus in _focuses)
        {
            if (focus != null)
            {
                focus.OnFocusEntered -= Hide;
                focus.OnFocusExited  -= Show;
            }
        }
    }

    private void Hide()
    {
        SetTargetsActive(false);
    }

    private void Show()
    {
        SetTargetsActive(true);
    }

    private void SetTargetsActive(bool active)
    {
        foreach (GameObject target in _hiddenWhileFocused)
            target.SetActive(active);
    }

}
