using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndCondition : MonoBehaviour
{
    [SerializeField] private Interactive[]  _syringes;
    [SerializeField] private Interactive[]  _targets;
    [SerializeField] private int            _sceneIndex = 2;
    [SerializeField] private float          _delay = 1f;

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
            StartCoroutine(LoadCredits());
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

    private IEnumerator LoadCredits()
    {
        yield return new WaitForSeconds(_delay);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible   = true;

        SceneManager.LoadScene(_sceneIndex);
    }

}