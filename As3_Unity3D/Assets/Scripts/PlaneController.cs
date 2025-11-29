using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlaneController : MonoBehaviour
{
    [SerializeField] private Transform controlSurface_ML;
    [SerializeField] private Transform controlSurface_MR;
    [SerializeField] private Transform controlSurface_RL;
    [SerializeField] private Transform controlSurface_RR;
    [SerializeField] private Transform controlSurface_Rutter;

    [SerializeField] private ExplosionVFX explosion;
    [SerializeField] private GameObject visibleParts;
    [SerializeField] private PlayerInput playerController;




    private bool applyThrottle = false;


    [Header("Plane Config")]
    [SerializeField] private PlaneConfig config;

    private Rigidbody rb;

    private float inputX;
    private float inputY;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        AudioManager.Instance.PlayMusic();
        

    }

    private void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        inputX = input.x;
        inputY = input.y;

        
    }

    private void FixedUpdate()
    {
        if (playerController.enabled) 
        {
            transform.position += -transform.forward * 50 * Time.fixedDeltaTime;
        }
        

        if (Keyboard.current.wKey.isPressed)
        {
            transform.position += -transform.forward * config.Speed * Time.fixedDeltaTime;
            applyThrottle = true;
        }

        if (Keyboard.current.sKey.isPressed)
        {
            //transform.position += transform.forward * config.Speed * Time.fixedDeltaTime;
            applyThrottle = false;
        }

        

        if (Keyboard.current.upArrowKey.isPressed)
        {
            transform.Rotate(-config.PitchSpeed * Time.fixedDeltaTime, 0f, 0f, Space.Self);
            controlSurface_ML.localRotation = Quaternion.Euler(0f, 90f, 30f);
            controlSurface_MR.localRotation = Quaternion.Euler(0f, 90f, 30f);
            controlSurface_RL.localRotation = Quaternion.Euler(0f, 90f, 30f);
            controlSurface_RR.localRotation = Quaternion.Euler(0f, 90f, 30f);
        }
        

        if (Keyboard.current.downArrowKey.isPressed)
        {
            transform.Rotate(config.PitchSpeed * Time.fixedDeltaTime, 0f, 0f, Space.Self);
            controlSurface_ML.localRotation = Quaternion.Euler(0f, 90f, -30f);
            controlSurface_MR.localRotation = Quaternion.Euler(0f, 90f, -30f);
            controlSurface_RL.localRotation = Quaternion.Euler(0f, 90f, -30f);
            controlSurface_RR.localRotation = Quaternion.Euler(0f, 90f, -30f);
        }

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            transform.Rotate(0f, -config.TurnSpeed * Time.fixedDeltaTime, 0f, Space.Self);
            controlSurface_Rutter.localRotation = Quaternion.Euler(90f, 90f, -66f);

        }

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            transform.Rotate(0f, config.TurnSpeed * Time.fixedDeltaTime, 0f, Space.Self);
            controlSurface_Rutter.localRotation = Quaternion.Euler(90f, 90f, -120f);
        }

        if (Keyboard.current.aKey.isPressed)
        {
            transform.Rotate(0f, 0f, -config.RollSpeed * Time.fixedDeltaTime, Space.Self);
            controlSurface_ML.localRotation = Quaternion.Euler(0f, 90f, 30f);
            controlSurface_MR.localRotation = Quaternion.Euler(0f, 90f, -30f);
            controlSurface_RL.localRotation = Quaternion.Euler(0f, 90f, 30f);
            controlSurface_RR.localRotation = Quaternion.Euler(0f, 90f, -30f);
        }

        if (Keyboard.current.dKey.isPressed)
        {
            transform.Rotate(0f, 0f, config.RollSpeed * Time.fixedDeltaTime, Space.Self);
            controlSurface_ML.localRotation = Quaternion.Euler(0f, 90f, -30f);
            controlSurface_MR.localRotation = Quaternion.Euler(0f, 90f, 30f);
            controlSurface_RL.localRotation = Quaternion.Euler(0f, 90f, -30f);
            controlSurface_RR.localRotation = Quaternion.Euler(0f, 90f, 30f);
        }
        if (!Keyboard.current.anyKey.isPressed)
        {
            controlSurface_ML.localRotation = Quaternion.Euler(0f, 90f, 0f);
            controlSurface_MR.localRotation = Quaternion.Euler(0f, 90f, 0f);
            controlSurface_RL.localRotation = Quaternion.Euler(0f, 90f, 0f);
            controlSurface_RR.localRotation = Quaternion.Euler(0f, 90f, 0f);
            controlSurface_Rutter.localRotation = Quaternion.Euler(90f, 90f, 0f);
        }
            
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        visibleParts.SetActive(false);
        playerController.enabled = false;
        AudioManager.Instance.StopSound();
        AudioManager.Instance.PlaySound("Explode");
        AudioManager.Instance.StopMusic();
        explosion.TriggerExplosion();
        Debug.Log("Plane Crashed!");
    }








    //if (Keyboard.current.wKey.isPressed) Debug.Log("W pressed - Forward");
    //if (Keyboard.current.sKey.isPressed) Debug.Log("S pressed - Backward");
    //if (Keyboard.current.aKey.isPressed) Debug.Log("A pressed - Left");
    //if (Keyboard.current.dKey.isPressed) Debug.Log("D pressed - Right");

}
