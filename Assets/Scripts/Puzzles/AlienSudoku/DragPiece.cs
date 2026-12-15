using UnityEngine;

[RequireComponent(typeof(Collider))]
public class DragPiece : MonoBehaviour
{
    private Vector3 _homePosition;

    public DropSlot Slot { get; private set; }

    void Awake()
    {
        _homePosition = transform.position;
    }

    public void MoveTo(Vector3 position)
    {
        transform.position = position;
    }

    public void PlaceIn(DropSlot slot)
    {
        Slot                = slot;
        transform.position  = slot.SnapPosition;

        slot.Fill(this);
    }

    public void LeaveSlot()
    {
        if (Slot == null)
            return;

        DropSlot slot = Slot;
        Slot = null;

        slot.Clear();
    }

    public void ReturnHome()
    {
        transform.position = _homePosition;
    }

}