using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShowCredits : MonoBehaviour
{
    public RectTransform creditsPanel;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Show()
    {
        // move down credits panel
        creditsPanel.anchoredPosition = new Vector2(0, 0);
    }

    public void Hide()
    {
        creditsPanel.anchoredPosition= new Vector2(0, -573);
    }   
}
