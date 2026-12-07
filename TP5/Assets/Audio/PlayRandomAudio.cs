using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayRandomAudio : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] clips_m;
    [SerializeField] private AudioClip[] clips_h;
    [SerializeField] private float max_time;
    [SerializeField] bool is_m;
    private void Start()
    {
        StartCoroutine(play());
    }



    IEnumerator play()
    {
        // Las voces originales eran audio de YouTube y se sacaron del repositorio, así que las listas de los
        // prefabs están vacías: sin clips no suena nada
        AudioClip[] clips = is_m ? clips_m : clips_h;
        if (clips.Length == 0)
        {
            yield break;
        }
        float randomTime = Random.Range(0.5f, max_time);
        audioSource.PlayOneShot(clips[Random.Range(0, clips.Length)]);
        yield return new WaitWhile(() => audioSource.isPlaying);
        yield return new WaitForSeconds(randomTime);
        StartCoroutine(play());
    }

}
