using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoombaStomp : MonoBehaviour
{
    string layerName;

    private void Start()
    {
        // Get the layer number of the GameObject with this script attached
        int objectLayer = gameObject.layer;

        // Get the name of the layer associated with the layer number
        string layerName = LayerMask.LayerToName(objectLayer);

        Debug.Log("The GameObject is on layer: " + layerName);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))    
        {
            {
                SoundEffectManager.instance.PlaySoundEffect(SoundEffectManager.instance.soundEffects[8], transform, 1);
                Debug.Log("Goomba Stomped!");
                // Destroy the whole object also the parent
                Destroy(transform.root.gameObject);
            }
           
        }
    }
}
