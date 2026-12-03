
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ChickenAmbientSound : MonoBehaviour
{
    [SerializeField, Min(1f)]
    private float minInterval = 8f;

    [SerializeField, Min(1f)]
    private float maxInterval = 18f;

    private AudioSource audioSource;
    private Coroutine soundCoroutine;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    private void OnEnable()
    {
        soundCoroutine = StartCoroutine(PlayAmbientSounds());
    }

    private IEnumerator PlayAmbientSounds()
    {
        while (true)
        {
            float delay = Random.Range(
                minInterval,
                Mathf.Max(minInterval, maxInterval)
            );

            yield return new WaitForSeconds(delay);

            if (audioSource.clip != null &&
                !audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
    }

    private void OnDisable()
    {
        if (soundCoroutine != null)
        {
            StopCoroutine(soundCoroutine);
            soundCoroutine = null;
        }

        if (audioSource != null)
            audioSource.Stop();
    }
}