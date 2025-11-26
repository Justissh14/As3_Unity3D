using UnityEngine;

[CreateAssetMenu(fileName = "PlaneConfig", menuName = "Scriptable Objects/PlaneConfig", order = 0)]
public class PlaneConfig : ScriptableObject
{
    [SerializeField] float throttle;
    [SerializeField] float minThrottle;
    [SerializeField] float speed;
    [SerializeField] float turnSpeed;
    [SerializeField] float pitch;
    [SerializeField] float pitchSpeed;
    [SerializeField] float roll;
    [SerializeField] float rollSpeed;
    [SerializeField] float yaw;
    [SerializeField] float x;
    [SerializeField] float y;


    public float Throttle => throttle;
    public float MinThrottle => minThrottle;
    public float Speed => speed;
    public float TurnSpeed => turnSpeed;
    public float Pitch => pitch;
    public float PitchSpeed => pitchSpeed;
    public float Roll => roll;
    public float RollSpeed => rollSpeed;
    public float Yaw => yaw;
    public float X => x;
    public float Y => y;



}
