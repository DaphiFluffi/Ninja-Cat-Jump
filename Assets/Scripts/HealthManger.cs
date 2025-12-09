using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// https://www.youtube.com/watch?v=h2d9Wc3Hhi0&list=PLiyfvmtjWC_V_H-VMGGAZi7n5E0gyhc37
public class HealthManger : MonoBehaviour
{
    public int currentHealth;
    public int maxHealth = 9;
    public float invincibilityLength = 1f;
    public Renderer playerRenderer;
    public float flashLength = 0.1f;

    private float invincibilityCounter;
    private float flashCounter;
    void Start()
    {
        currentHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        if(invincibilityCounter > 0)
        {
            invincibilityCounter -= Time.deltaTime;
            flashCounter -= Time.deltaTime;
            if (flashCounter <= 0)
            {
                Debug.Log("Flash");
                playerRenderer.enabled = !playerRenderer.enabled;
                flashCounter = flashLength;
            }
            if (invincibilityCounter <= 0)
            {
                playerRenderer.enabled = true;
            }
        }
        
    }

    public void HurtPlayer(int damage)
    {
        if (invincibilityCounter <= 0)
        { 
            currentHealth -= damage;
            
            invincibilityCounter = invincibilityLength;
            playerRenderer.enabled = false;
            flashCounter = flashLength;
        }
        if (currentHealth <= 0)
        {
            Debug.Log("Player is dead");
            currentHealth = 0;
            SceneManager.LoadScene("Lose");
        }
    }

    public void HealPlayer(int heal)
    {
        currentHealth += heal;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }

    public void PlayerWin()
    {
        SceneManager.LoadScene("Win");
    }
}
