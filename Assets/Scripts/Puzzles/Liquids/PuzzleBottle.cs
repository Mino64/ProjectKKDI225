using System.Collections.Generic;
using UnityEngine;

public class PuzzleBottle : MonoBehaviour
{
    [SerializeField] private Collider _button;
    [SerializeField] private Renderer[] _segments;
    [SerializeField] private FluidType[] _initialFluids;

    public Collider Button => _button;
    public int Capacity => _segments.Length;
    public IEnumerable<FluidType> InitialFluids => _initialFluids;

    public void Show(IReadOnlyList<FluidType> fluids)
    {
        for (int i = 0; i < _segments.Length; ++i)
        {
            bool isFilled = i < fluids.Count;

            _segments[i].enabled = isFilled;

            if (isFilled)
                _segments[i].sharedMaterial = fluids[i].Material;
        }
    }

}