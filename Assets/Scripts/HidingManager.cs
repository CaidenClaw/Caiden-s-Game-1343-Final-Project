using UnityEngine;

public class HidingManager : MonoBehaviour
{
    public static bool isHidden = false;

    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            isHidden = true;
            Debug.Log("Behind Wall");
        }

    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isHidden = false;
            Debug.Log("Exposed");
        }
    }

}
