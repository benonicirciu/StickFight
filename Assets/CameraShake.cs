using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    // How long the shake lasts
    public float duration = 0.15f;
    // How violent the shake is
    public float magnitude = 0.4f;

    public void TriggerShake()
    {
        StartCoroutine(Shake());
    }

    IEnumerator Shake()
    {
        Vector3 originalPos = transform.localPosition;
        float elapsed = 0.0f;

        while (elapsed < duration)
        {
            // Pick a random spot nearby
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            // Move the camera there
            transform.localPosition = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);

            elapsed += Time.deltaTime;

            // Wait for next frame
            yield return null;
        }

        // Reset to original position
        transform.localPosition = originalPos;
    }
}