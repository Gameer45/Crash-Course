using System.Collections;
using UnityEngine;

public class RectTransformLerp : MonoBehaviour
{
    [SerializeField] RectTransform RT;
    [SerializeField] float LerpSpeed = 1f;

    WaitForEndOfFrame wait = new();

    public void StartLerpScale(float target)
    {
        StartCoroutine(LerpScale(target));
    }

    public void StartLerpRotation(float target)
    {
        StartCoroutine(LerpRotation(target));
    }
    
    IEnumerator LerpScale(float target)
    {
        for (float i = 0; i < 1f; i += LerpSpeed * Time.deltaTime)
        {
            float newValue = Mathf.Lerp(RT.localScale.x, target, i);
            RT.localScale = new Vector3(newValue, newValue, newValue);
            yield return wait;
        }
    }

    IEnumerator LerpRotation(float target)
    {
        for (float i = 0; i < 1f; i += LerpSpeed * Time.deltaTime)
        {
            float newValue = Mathf.Lerp(RT.rotation.eulerAngles.z, target, i);
            RT.rotation = Quaternion.Euler(new Vector3(0, 0, newValue));
            yield return wait;
        }
        RT.rotation = Quaternion.identity;
    }
}
