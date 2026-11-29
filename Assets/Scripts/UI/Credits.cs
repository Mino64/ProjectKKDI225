using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MoveUp : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private float secondsUntilNextScene = 15f;
    [SerializeField] private string nextSceneName;

    private void Start()
    {
        StartCoroutine(ChangeScene());
    }

    void Update()
    {
        transform.position += transform.up * speed * Time.deltaTime;
    }

        private IEnumerator ChangeScene()
    {
        yield return new WaitForSeconds(secondsUntilNextScene);

        SceneManager.LoadScene(nextSceneName);
    }
}