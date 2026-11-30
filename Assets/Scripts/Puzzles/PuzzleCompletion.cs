using UnityEngine;

public class PuzzleCompletion : MonoBehaviour
{
    [SerializeField] private Puzzle         _puzzle;
    [SerializeField] private Interactive[]  _completionFlags;

    private void Start()
    {
        _puzzle.OnSolved += HandleSolved;
    }

    private void OnDestroy()
    {
        if (_puzzle != null)
            _puzzle.OnSolved -= HandleSolved;
    }

    private void HandleSolved()
    {
        foreach (Interactive flag in _completionFlags)
            flag.Interact(true);
    }
}
