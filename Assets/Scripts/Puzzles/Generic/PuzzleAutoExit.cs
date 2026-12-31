using System.Collections;
using UnityEngine;

public class PuzzleAutoExit : MonoBehaviour
{
    [SerializeField] private Puzzle         _puzzle;
    [SerializeField] private PuzzleFocus    _focus;
    [SerializeField] private float          _delay = 1f;
    [SerializeField] private bool           _lockFocus;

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
        if (_lockFocus)
            _focus.Lock();

        StartCoroutine(ExitRoutine());
    }

    private IEnumerator ExitRoutine()
    {
        yield return new WaitForSeconds(_delay);

        _focus.Exit();
    }

}