using System.Collections;
using UnityEngine;

public class GrassSway : MonoBehaviour
{
    [SerializeField] private float swayAngle = 20f;
    [SerializeField] private float swayDuration = 1f;

    private Quaternion originalRotation;

    void Start()
    {
        originalRotation = transform.rotation;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            StopAllCoroutines();
            StartCoroutine(Sway());
        }
    }

    private IEnumerator Sway()
    {
        float elapsed = 0f;
        while(elapsed < swayDuration)
        {
            float angle = Mathf.Sin(elapsed / swayDuration * Mathf.PI * 2) * swayAngle;

            transform.rotation = originalRotation * Quaternion.Euler(0, 0, angle);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.rotation = originalRotation;
    }
}
