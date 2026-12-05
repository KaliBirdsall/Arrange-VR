using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrangementZone : MonoBehaviour
{
    public int maxFlowers = 6;
    public float fadeOutTime = 1.5f;
    public RoomTransition roomTransition;

    private List<AudioSource> flowersInZone = new List<AudioSource>();

    private void OnTriggerEnter(Collider other)
    {
        AudioSource audio = other.GetComponent<AudioSource>();
        if (audio != null)
        {
            audio.Play();
            flowersInZone.Add(audio);

            if (flowersInZone.Count > maxFlowers)
            {
                AudioSource oldest = flowersInZone[0];
                flowersInZone.RemoveAt(0);
                StartCoroutine(FadeOut(oldest));
            }
        }

        FlowerBloom bloom = other.GetComponent<FlowerBloom>();
        if (bloom != null) bloom.TriggerBloom();

        FloatHover hover = other.GetComponent<FloatHover>();
        if (hover != null) hover.EnteredZone();

        ParticleSystem particles = other.GetComponentInChildren<ParticleSystem>();
        if (particles != null) particles.Play();

        if (roomTransition != null) roomTransition.FlowerAdded();
    }

    private void OnTriggerExit(Collider other)
    {
        AudioSource audio = other.GetComponent<AudioSource>();
        if (audio != null)
        {
            audio.Stop();
            flowersInZone.Remove(audio);
        }

        FlowerBloom bloom = other.GetComponent<FlowerBloom>();
        if (bloom != null) bloom.TriggerClose();

        FloatHover hover = other.GetComponent<FloatHover>();
        if (hover != null) hover.ExitedZone();

        ParticleSystem particles = other.GetComponentInChildren<ParticleSystem>();
        if (particles != null) particles.Stop();

        if (roomTransition != null) roomTransition.FlowerRemoved();
    }

    private IEnumerator FadeOut(AudioSource audio)
    {
        float startVolume = audio.volume;
        float elapsed = 0f;

        while (elapsed < fadeOutTime)
        {
            elapsed += Time.deltaTime;
            audio.volume = Mathf.Lerp(startVolume, 0f, elapsed / fadeOutTime);
            yield return null;
        }

        audio.Stop();
        audio.volume = startVolume;
    }
}
