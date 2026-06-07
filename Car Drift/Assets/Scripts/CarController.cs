using UnityEngine;

public class CarController : MonoBehaviour
{
    [Header("Wheel Colliders")]
    public WheelCollider frontLeft;
    public WheelCollider frontRight;
    public WheelCollider rearLeft;
    public WheelCollider rearRight;

    [Header("Wheel Meshes")]
    public Transform frontLeftMesh;
    public Transform frontRightMesh;
    public Transform rearLeftMesh;
    public Transform rearRightMesh;

    [Header("Car Settings")]
    public float motorForce = 1500f;
    public float maxSteerAngle = 30f;
    public float brakeForce = 3000f;

    [Header("Drift Settings")]
    public float driftStiffness = 0.5f;
    public float normalStiffness = 1.5f;
    public float driftSpeedThreshold = 20f;

    private Rigidbody rb;
    private float steerInput;
    private float throttleInput;
    private bool isBraking;
    private bool isDrifting;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.centerOfMass = new Vector3(0, -0.5f, 0);
    }

    void Update()
    {
        steerInput = Input.GetAxis("Horizontal");
        throttleInput = Input.GetAxis("Vertical");
        isBraking = Input.GetKey(KeyCode.Space);
    }

    void FixedUpdate()
    {
        HandleMotor();
        HandleSteering();
        HandleBraking();
        HandleDrift();
        UpdateWheels();
    }

    void HandleMotor()
    {
        float force = motorForce * throttleInput;

        rearLeft.motorTorque = force;
        rearRight.motorTorque = force;
    }

    void HandleSteering()
    {
        float steerAngle = maxSteerAngle * steerInput;

        frontLeft.steerAngle = steerAngle;
        frontRight.steerAngle = steerAngle;
    }

    void HandleBraking()
    {
        float brake = isBraking ? brakeForce : 0f;

        frontLeft.brakeTorque = brake;
        frontRight.brakeTorque = brake;
        rearLeft.brakeTorque = brake;
        rearRight.brakeTorque = brake;
    }

    void HandleDrift()
    {
        float speed = rb.linearVelocity.magnitude * 3.6f;

        isDrifting = speed > driftSpeedThreshold && Mathf.Abs(steerInput) > 0.3f;

        WheelFrictionCurve fl = frontLeft.sidewaysFriction;
        WheelFrictionCurve fr = frontRight.sidewaysFriction;
        WheelFrictionCurve rl = rearLeft.sidewaysFriction;
        WheelFrictionCurve rr = rearRight.sidewaysFriction;

        if (isDrifting || isBraking)
        {
            rl.stiffness = driftStiffness;
            rr.stiffness = driftStiffness;
        }
        else
        {
            rl.stiffness = normalStiffness;
            rr.stiffness = normalStiffness;
        }

        rearLeft.sidewaysFriction = rl;
        rearRight.sidewaysFriction = rr;
    }

    void UpdateWheels()
    {
        UpdateWheel(frontLeft, frontLeftMesh);
        UpdateWheel(frontRight, frontRightMesh);
        UpdateWheel(rearLeft, rearLeftMesh);
        UpdateWheel(rearRight, rearRightMesh);
    }

    void UpdateWheel(WheelCollider col, Transform mesh)
    {
        Vector3 pos;
        Quaternion rot;
        col.GetWorldPose(out pos, out rot);

        mesh.position = pos;
        mesh.rotation = rot;
    }
}