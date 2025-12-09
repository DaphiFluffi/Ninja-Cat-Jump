using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class GameManager : MonoBehaviour
{
    public int currentAmount;
    public TextMeshProUGUI amountText;
    public TextMeshProUGUI healthText;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        healthText.text = "Lives: " + FindObjectOfType<HealthManger>().currentHealth.ToString();
    }

    public void Collect(int amount)
    {
        currentAmount += amount;

        if (currentAmount < 0)
        {
            currentAmount = 0;
        }

        // 5 yarn collected = 1 life
        if(currentAmount == 5)
        {
            currentAmount = 0;
            FindObjectOfType<HealthManger>().HealPlayer(1);
        }
        amountText.text = "Catnip: " + currentAmount.ToString();
    }
}
