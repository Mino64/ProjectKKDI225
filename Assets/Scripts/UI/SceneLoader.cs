using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private GameObject[] _destroyBeforeLoad;

    public void Load(int sceneIndex)
    {
        PrepareForLoad();

        SceneManager.LoadScene(sceneIndex);
    }

    public void ReloadCurrent()
    {
        Load(SceneManager.GetActiveScene().buildIndex);
    }

    private void PrepareForLoad()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible   = true;

        foreach (GameObject target in _destroyBeforeLoad)
        {
            if (target != null)
                Destroy(target);
        }
    }

}