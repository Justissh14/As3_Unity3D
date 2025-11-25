using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlaneController : MonoBehaviour
{
    private bool applyThrottle = false;


    [Header("Plane Config")]
    [SerializeField] private PlaneConfig config;

    private Rigidbody rb;

    private float inputX;
    private float inputY;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        

    }

    private void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        inputX = input.x;
        inputY = input.y;

        
    }

    private void FixedUpdate()
    {

        if (applyThrottle =! true)
        {
            Vector3 forwardMovement = transform.forward * config.Speed;
            rb.AddForce(forwardMovement, ForceMode.Force);
        }
    


        if (Keyboard.current.wKey.isPressed)
        {
            Vector3 forwardMovement = -transform.forward * config.Speed;
            rb.AddForce(forwardMovement, ForceMode.Force);
            applyThrottle = true;
        }

        if (Keyboard.current.sKey.isPressed)
        {
            Vector3 backwardMovement = transform.forward * config.Speed;
            rb.AddForce(backwardMovement, ForceMode.Force);
            applyThrottle = false;
        }

        if (Keyboard.current.upArrowKey.isPressed)
        {
            Quaternion pitchUp = Quaternion.Euler(-config.PitchSpeed * Time.fixedDeltaTime, 0f, 0f);
            rb.MoveRotation(rb.rotation * pitchUp);
        }

        if (Keyboard.current.downArrowKey.isPressed)
        {
            Quaternion pitchDown = Quaternion.Euler(config.PitchSpeed * Time.fixedDeltaTime, 0f, 0f);
            rb.MoveRotation(rb.rotation * pitchDown);
        }

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            Quaternion yawLeft = Quaternion.Euler(0f, -config.TurnSpeed * Time.fixedDeltaTime, 0f);
            rb.MoveRotation(rb.rotation * yawLeft);
        }

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            Quaternion yawRight = Quaternion.Euler(0f, config.TurnSpeed * Time.fixedDeltaTime, 0f);
            rb.MoveRotation(rb.rotation * yawRight);
        }

        if (Keyboard.current.aKey.isPressed)
        {
            
            Quaternion rollLeft = Quaternion.Euler(0f, 0f, -config.RollSpeed * Time.fixedDeltaTime);
            rb.MoveRotation(rb.rotation * rollLeft);
        }

        if (Keyboard.current.dKey.isPressed)
        {
            
            Quaternion rollRight = Quaternion.Euler(0f, 0f, config.RollSpeed * Time.fixedDeltaTime);
            rb.MoveRotation(rb.rotation * rollRight);
        }

        



        //if (Keyboard.current.wKey.isPressed) Debug.Log("W pressed - Forward");
        //if (Keyboard.current.sKey.isPressed) Debug.Log("S pressed - Backward");
        //if (Keyboard.current.aKey.isPressed) Debug.Log("A pressed - Left");
        //if (Keyboard.current.dKey.isPressed) Debug.Log("D pressed - Right");
    }
}
