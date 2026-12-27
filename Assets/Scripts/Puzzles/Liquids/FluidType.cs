using UnityEngine;

[CreateAssetMenu(fileName = "FluidType", menuName = "Scriptable Objects/FluidType")]
public class FluidType : ScriptableObject
{
    [SerializeField] private Material _material;

    public Material Material => _material;

}