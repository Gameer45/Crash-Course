using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class PlayButton : MonoBehaviour
{
    [SerializeField] UnityEvent<float> OnProgressUpdate;

    WaitForEndOfFrame wait = new();
    
    public void Play(int buildIndex)
    {
        SceneManager.LoadScene(buildIndex);
    }

    public void PlayAsync(int buildIndex)
    {
        AsyncOperation asyncOp = SceneManager.LoadSceneAsync(buildIndex);
        StartCoroutine(UpdateProgress(asyncOp));
    }

    IEnumerator UpdateProgress(AsyncOperation ao)
    {
        while (!ao.isDone)
        {
            OnProgressUpdate?.Invoke(ao.progress);
            yield return wait;
        }
    }
}
