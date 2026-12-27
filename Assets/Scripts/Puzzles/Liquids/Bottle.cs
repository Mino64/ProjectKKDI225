using System.Collections.Generic;
using System.Linq;

public class Bottle
{
    private readonly List<FluidType> _fluids;
    private readonly int _capacity;

    public IReadOnlyList<FluidType> Fluids => _fluids;
    public bool IsEmpty => _fluids.Count == 0;
    public bool IsFull => _fluids.Count >= _capacity;

    public Bottle(IEnumerable<FluidType> fluids, int capacity)
    {
        _fluids = new List<FluidType>(fluids);
        _capacity = capacity;
    }

    public bool Matches(IEnumerable<FluidType> sequence)
    {
        return _fluids.SequenceEqual(sequence);
    }

    public void Push(FluidType fluid)
    {
        _fluids.Add(fluid);
    }

    public FluidType Pop()
    {
        FluidType fluid = _fluids[_fluids.Count - 1];

        _fluids.RemoveAt(_fluids.Count - 1);

        return fluid;
    }

}