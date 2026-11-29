using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class Cheats : MonoBehaviour
{
    [SerializeField] private int _sceneIndex = 2;

    void Update()
    {
        if (Keyboard.current.kKey.wasPressedThisFrame)
            SceneManager.LoadScene(_sceneIndex);
    }
}
