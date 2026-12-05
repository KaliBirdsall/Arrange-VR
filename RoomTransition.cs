using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class RoomTransition : MonoBehaviour
{
    public Transform room2SpawnPoint;
    public Transform xrOrigin;
    public Image fadeImage;
    public int flowersRequired = 6;
    public float waitTime = 10f;
    public float fadeDuration = 2f;

    private int flowersInZone = 0;
    private bool transitionStarted = false;

    public void FlowerAdded()
    {
        flowersInZone++;
        if (flowersInZone >= flowersRequired && !transitionStarted)
        {
            transitionStarted = true;
            StartCoroutine(TransitionSequence());
        }
    }

    public void FlowerRemoved()
    {
        flowersInZone--;
        if (flowersInZone < flowersRequired)
        {
            transitionStarted = false;
            StopAllCoroutines();
            StartCoroutine(FadeToAlpha(0f, 1f));
        }
    }

    private IEnumerator TransitionSequence()
    {
        yield return new WaitForSeconds(waitTime);
        yield return StartCoroutine(FadeToAlpha(1f, fadeDuration));

        // Stop all audio in the scene
        AudioSource[] allAudio = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        foreach (AudioSource audio in allAudio)
        {
            audio.Stop();
        }

        xrOrigin.position = room2SpawnPoint.position;
        yield return new WaitForSeconds(0.5f);
        yield return StartCoroutine(FadeToAlpha(0f, fadeDuration));
    }

    private IEnumerator FadeToAlpha(float targetAlpha, float duration)
    {
        float startAlpha = fadeImage.color.a;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float newAlpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
            fadeImage.color = new Color(0f, 0f, 0f, newAlpha);
            yield return null;
        }

        fadeImage.color = new Color(0f, 0f, 0f, targetAlpha);
    }
}