using System.Collections;
using System.Collections.Generic;
using System.Media;
using UnityEngine;

//https://www.youtube.com/watch?v=h2d9Wc3Hhi0&list=PLiyfvmtjWC_V_H-VMGGAZi7n5E0gyhc37
public class Collectable : MonoBehaviour
{
    // Start is called before the first frame update
    public int amount = 1;
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            if (gameObject.tag == "PowerUp")
            {
                SoundEffectManager.instance.PlaySoundEffect(SoundEffectManager.instance.soundEffects[7], transform, 1);
                FindObjectOfType<HealthManger>().HealPlayer(amount);
            }
            else
            {
                SoundEffectManager.instance.PlaySoundEffect(SoundEffectManager.instance.soundEffects[1], transform, 1);
                FindObjectOfType<GameManager>().Collect(amount);
            }
            Destroy(gameObject);
        }
    }
}

