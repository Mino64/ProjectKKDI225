using System;
using UnityEngine;

public abstract class Puzzle : MonoBehaviour
{
    public bool IsSolved { get; private set; }

    public event Action OnSolved;

    protected void MarkSolved() // set to public when cheats are made
    {
        if (IsSolved)
            return;

        IsSolved = true;

        OnSolved?.Invoke();
    }

}
