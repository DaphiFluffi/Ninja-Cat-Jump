using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LetPlayerWin : MonoBehaviour
{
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
        Debug.Log(other.gameObject.tag);
        if (other.gameObject.tag == "Player")
        {
            SoundEffectManager.instance.PlaySoundEffect(SoundEffectManager.instance.soundEffects[6], transform, 1);
            FindObjectOfType<HealthManger>().PlayerWin();
        }
    }
}
