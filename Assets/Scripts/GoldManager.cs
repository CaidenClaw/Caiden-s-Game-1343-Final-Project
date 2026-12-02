using TMPro;
using UnityEngine;

public class GoldManager : MonoBehaviour
{
 
    public int heldGold = 0;
    public int collectedGold = 0;
    public int neededGold = 50;
    public TextMeshProUGUI GoldCollected;
    public TextMeshProUGUI GoldNeeded;
    public TextMeshProUGUI GoldHeld;
    public PlayerMover playerMover;
    
    InputData input;

    
    private bool inDepositVolume = false;
    private GoldPile currentPile;


    void Update()
    {
        UpdateUI();
        
        input = InputPoller.reference.GetInputP2();
        if (currentPile != null && input.buttonEast)
        {
            CollectGold();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out GoldPile pickup))
        {
            currentPile = pickup;
            Debug.Log("Can collect gold");
        }
        else if(other.CompareTag("DepositVolume"))
        {
            inDepositVolume = true;
            DepositGold();
        }
    }
    
    private void OnTriggerExit(Collider other)
    {
        if(other.TryGetComponent(out GoldPile pickup) && pickup == currentPile)
        {
            currentPile = null;
            Debug.Log("Can't collect gold");
        }
        else if (other.CompareTag("DepositVolume"))
        {
            inDepositVolume = false;
         
        }
    }


    void CollectGold()
    {
        if(currentPile.goldPile > 0)
        {
            heldGold += 1;
            currentPile.goldPile -= 1;
            UpdatePlayerSpeed();
            Debug.Log("Picked up 1 gold. Holding: " + heldGold + " Gold left: " + currentPile.goldPile);
        }
        else
        {
            Debug.Log("No gold left");
        }

    }

    void DepositGold()
    {
        if(heldGold > 0 && inDepositVolume)
        {
            collectedGold += heldGold;
            heldGold = 0;

            UpdatePlayerSpeed();

            Debug.Log("Deposited, total collected: " + collectedGold);

            if(collectedGold >= neededGold)
            {
                Victory();
            }
        }
    }

    void UpdatePlayerSpeed()
    {
    
        if(heldGold >= 30)
        {    
            playerMover.moveSpeed = 5f;    
        }    
        else if(heldGold >= 25)
        {    
            playerMover.moveSpeed = 6f;    
        }    
        else if(heldGold >= 15)    
        {
            playerMover.moveSpeed = 7f;
        }
        else if(heldGold >= 10)
        {
            playerMover.moveSpeed = 8f;
        }
        else
        {
            playerMover.moveSpeed = 10f;
        }    
    
    }
    public void UpdateUI()
    {
        GoldCollected.text = collectedGold.ToString() + "/" + neededGold.ToString();  
        GoldHeld.text = heldGold.ToString();
    }

    void Victory()
    {
        Debug.Log("Victory!");
    }

}
