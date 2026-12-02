using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class CountdownManager : MonoBehaviour
{
    public float countdownDuration = 10f;
    public float delay = 4f;
    public TextMeshProUGUI AsleepTimer;
    public TextMeshProUGUI AwakeTimer;
    public GameObject AsleepUIPanel;
    public GameObject AwakeUIPanel;

    private bool isGameOver = false;
    private float currentCountdown;
    private float delayTime;

    void Start()
    {
        HidingManager.isHidden = false;
        currentCountdown = countdownDuration;
        delayTime = delay;
    }

    void Update()
    {
        UpdateUI();
        
        if (isGameOver)
        {
            return;
        }

        currentCountdown -= Time.deltaTime;

        if(currentCountdown < 0f)
        {
            Debug.Log("Awake");
            
            if (HidingManager.isHidden == true)
            {
                
                delayTime -= Time.deltaTime;
                if(delayTime < 0f)
                {
                    delayTime = delay;
                    Debug.Log("Asleep");
                    currentCountdown = countdownDuration;
                }
            }
            else
            {
                isGameOver = true;
                TriggerGameOver();
            }
        }
    
    }
    
    public void UpdateUI()
    {
        AsleepUIPanel.SetActive(true);
        AwakeUIPanel.SetActive(false);
        AsleepTimer.text = currentCountdown.ToString("F0");
        if (currentCountdown < 0f)
        {
            AsleepUIPanel.SetActive(false);
            AwakeUIPanel.SetActive(true);
            AwakeTimer.text = delayTime.ToString("F0");
            if (HidingManager.isHidden == true)
            {
                if (delayTime < 0f)
                {
                    AsleepUIPanel.SetActive(true);
                    AwakeUIPanel.SetActive(false);
                    AsleepTimer.text = currentCountdown.ToString("F0");
                }
            }
           
        }

    }

    void TriggerGameOver()
    {
        Debug.Log("Game Over");
    }

}
