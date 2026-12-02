using UnityEngine;

public class PlayerMover : MonoBehaviour
{

    public int inputNumber = 0;
    public float moveSpeed = 10f;


    InputData input;
    Rigidbody rb;

    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();
    }

    void Update()
    {
        input = InputPoller.reference.GetInput(inputNumber);

        MovePlayer(input.leftStick);
       
    }

    void MovePlayer(Vector2 value)
    {

        rb.linearVelocity = ConvertInput(value) * moveSpeed;
        if(value.magnitude > 0)
        {
            gameObject.transform.forward = ConvertInput(value);
        }
    }

    public Vector3 ConvertInput(Vector2 value)
    {
        Vector3 result = Vector3.zero;
        result.x = value.x;
        result.z = value.y;
        return result;
    }
    
}
