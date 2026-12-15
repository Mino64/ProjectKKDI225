using System;
using UnityEngine;

public class DropSlot : MonoBehaviour
{
    [SerializeField] private Transform  _snapPoint;
    [SerializeField] private float      _snapRadius = 0.15f;

    public DragPiece Occupant   { get; private set; }
    public bool IsFilled        => Occupant != null;
    public Vector3 SnapPosition => _snapPoint != null ? _snapPoint.position : transform.position;

    public event Action<DropSlot> OnFilled;
    public event Action<DropSlot> OnCleared;

    public bool CanAccept(Vector3 position)
    {
        return !IsFilled && DistanceTo(position) <= _snapRadius;
    }

    public float DistanceTo(Vector3 position)
    {
        return Vector3.Distance(position, SnapPosition);
    }

    public void Fill(DragPiece piece)
    {
        Occupant = piece;

        OnFilled?.Invoke(this);
    }

    public void Clear()
    {
        Occupant = null;

        OnCleared?.Invoke(this);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(SnapPosition, _snapRadius);
    }

}