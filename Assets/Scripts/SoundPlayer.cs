using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SoundPlayer : MonoBehaviour
{
    public List<AudioClip> soundClips = new List<AudioClip>();
   
    public string targetRoadTag = "SoundRoad";

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(targetRoadTag))
        {
            Debug.Log("Enter:" + other);
            PlayOnce();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(targetRoadTag))
        {
            //Debug.Log(other);
        }
    }

    
    public void PlayOnce()
    {
        int index = UnityEngine.Random.Range(0, soundClips.Count);
        audioSource.PlayOneShot(soundClips[index]);
    }
}
