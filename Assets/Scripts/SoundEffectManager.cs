using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// https://youtu.be/DU7cgVsU2rM?si=qWvl1qwvk7myUgr-
public class SoundEffectManager : MonoBehaviour
{
    public static SoundEffectManager instance;

    public AudioSource audioSourceObj;

    public AudioClip[] soundEffects;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public void PlaySoundEffect(AudioClip audioClip, Transform spawnTransform, float volume)
    {
        // get the audio source 
        AudioSource audioSource = Instantiate(audioSourceObj, spawnTransform.position, Quaternion.identity);
        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.Play();

        float clipLength = audioClip.length;    
        Destroy(audioSource.gameObject, clipLength);
    }
}
