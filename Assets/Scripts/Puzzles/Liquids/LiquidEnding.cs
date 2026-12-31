using System.Collections;
using UnityEngine;

public class LiquidEnding : MonoBehaviour
{
    [SerializeField] private Puzzle         _puzzle;
    [SerializeField] private Interactive    _finalBottle;
    [SerializeField] private float          _startDelay = 1.6f;
    [SerializeField] private Animator       _animator;
    [SerializeField] private string         _animationTrigger = "Solved";
    [SerializeField] private float          _animationDuration = 3f;
    [SerializeField] private SceneLoader    _loader;
    [SerializeField] private int            _sceneIndex = 2;

    private void Start()
    {
        _puzzle.OnSolved            += HandleSolved;
        _finalBottle.OnInteract     += EndGame;
    }

    private void OnDestroy()
    {
        if (_puzzle != null)
            _puzzle.OnSolved -= HandleSolved;

        if (_finalBottle != null)
            _finalBottle.OnInteract -= EndGame;
    }

    private void HandleSolved()
    {
        StartCoroutine(EndingRoutine());
    }

    private IEnumerator EndingRoutine()
    {
        yield return new WaitForSeconds(_startDelay);

        if (_animator != null)
            _animator.SetTrigger(_animationTrigger);

        yield return new WaitForSeconds(_animationDuration);

        _finalBottle.Enable();
    }

    private void EndGame()
    {
        _loader.Load(_sceneIndex);
    }

}