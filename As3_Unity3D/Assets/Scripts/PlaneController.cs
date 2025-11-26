using System.Runtime.CompilerServices;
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
        transform.position += -transform.forward * 25 * Time.fixedDeltaTime;

        if (Keyboard.current.wKey.isPressed)
        {
            transform.position += -transform.forward * config.Speed * Time.fixedDeltaTime;
            applyThrottle = true;
        }

        if (Keyboard.current.sKey.isPressed)
        {
            transform.position += transform.forward * config.Speed * Time.fixedDeltaTime;
            applyThrottle = false;
        }

        

        if (Keyboard.current.upArrowKey.isPressed)
        {
            transform.Rotate(-config.PitchSpeed * Time.fixedDeltaTime, 0f, 0f, Space.Self);
        }

        if (Keyboard.current.downArrowKey.isPressed)
        {
            transform.Rotate(config.PitchSpeed * Time.fixedDeltaTime, 0f, 0f, Space.Self);
        }

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            transform.Rotate(0f, -config.TurnSpeed * Time.fixedDeltaTime, 0f, Space.Self);
        }

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            transform.Rotate(0f, config.TurnSpeed * Time.fixedDeltaTime, 0f, Space.Self);
        }

        if (Keyboard.current.aKey.isPressed)
        {
            transform.Rotate(0f, 0f, -config.RollSpeed * Time.fixedDeltaTime, Space.Self);
        }

        if (Keyboard.current.dKey.isPressed)
        {
            transform.Rotate(0f, 0f, config.RollSpeed * Time.fixedDeltaTime, Space.Self);
        }
    }










    //if (Keyboard.current.wKey.isPressed) Debug.Log("W pressed - Forward");
    //if (Keyboard.current.sKey.isPressed) Debug.Log("S pressed - Backward");
    //if (Keyboard.current.aKey.isPressed) Debug.Log("A pressed - Left");
    //if (Keyboard.current.dKey.isPressed) Debug.Log("D pressed - Right");

}
