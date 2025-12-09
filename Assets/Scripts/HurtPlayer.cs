using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// https://www.youtube.com/watch?v=h2d9Wc3Hhi0&list=PLiyfvmtjWC_V_H-VMGGAZi7n5E0gyhc37
public class HurtPlayer : MonoBehaviour
{
    public int damageApplied = 1;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter(Collider other)
    {
        Debug.Log(other);
        Debug.Log(other.gameObject.tag);
        if (other.gameObject.tag == "Player")
        {
            Debug.Log("Player has been hurt");
            SoundEffectManager.instance.PlaySoundEffect(SoundEffectManager.instance.soundEffects[3], transform, 1);
            FindObjectOfType<HealthManger>().HurtPlayer(damageApplied);
        }
    }
}
