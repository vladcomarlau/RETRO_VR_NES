using UnityEngine;
using Oculus.Interaction;
using Aya.UNES;

public class VRJoystick : MonoBehaviour
{
    [Header("References")]
    public UNESBehaviour nesBehaviour;
    public Grabbable grabbable;

    [Header("Joystick Movement")]
    [Tooltip("Maximum tilt angle in degrees from center")]
    public float maxTiltAngle = 25f;
    [Tooltip("Tilt angle required before triggering a D-Pad direction")]
    public float deadzoneAngle = 10f;
    [Tooltip("How fast the stick snaps back to center when released")]
    public float returnSpeed = 15f;

    private Vector3 _restLocalPos;          
    private Quaternion _restLocalRot;
    private Vector3 _grabRestLocalPos;      
    private Quaternion _grabRestLocalRot;  

    private Quaternion _grabStartWorldRot;
    private Quaternion _stickStartWorldRot;
    private bool _wasGrabbed;

    private bool _up, _down, _left, _right;

    void Start()
    {
        _restLocalPos = transform.localPosition; 
        _restLocalRot = transform.localRotation;

        if (grabbable == null) grabbable = GetComponent<Grabbable>();
        if (grabbable != null)                   
        {
            _grabRestLocalPos = grabbable.transform.localPosition;
            _grabRestLocalRot = grabbable.transform.localRotation;
        }
    }

    void LateUpdate()
    {
        bool isGrabbed = grabbable != null && grabbable.GrabPoints.Count > 0;

        if (isGrabbed)
        {
            Pose currentGrab = grabbable.GrabPoints[0];

            if (!_wasGrabbed)
            {
                _grabStartWorldRot = currentGrab.rotation;
                _stickStartWorldRot = transform.rotation;
                _wasGrabbed = true;
            }

            // Apply the VR controller's rotation change to the joystick
            Quaternion grabDelta = currentGrab.rotation * Quaternion.Inverse(_grabStartWorldRot);
            Quaternion targetWorldRot = grabDelta * _stickStartWorldRot;
            Quaternion targetLocalRot = transform.parent != null
                ? Quaternion.Inverse(transform.parent.rotation) * targetWorldRot
                : targetWorldRot;

            // Measure tilt relative to the joystick's resting orientation
            Quaternion localDelta = Quaternion.Inverse(_restLocalRot) * targetLocalRot;
            Vector3 euler = localDelta.eulerAngles;

            float tiltX = Mathf.Clamp(NormalizeAngle(euler.x), -maxTiltAngle, maxTiltAngle);
            float tiltZ = Mathf.Clamp(NormalizeAngle(euler.z), -maxTiltAngle, maxTiltAngle);

            transform.localRotation = _restLocalRot * Quaternion.Euler(tiltX, 0f, tiltZ);
            UpdateDirections(tiltX, tiltZ);
        }
        else
        {
            if (_wasGrabbed)
            {
                _wasGrabbed = false;
                ReleaseAllDirections();
            }

            transform.localRotation = Quaternion.Slerp(
                transform.localRotation,
                _restLocalRot,
                Time.deltaTime * returnSpeed
            );
        }

        // Keep the joystick and grabbable locked to their rest positions
        transform.localPosition = _restLocalPos;
        if (grabbable != null && grabbable.transform != transform)
        {
            grabbable.transform.localPosition = _grabRestLocalPos;
            grabbable.transform.localRotation = _grabRestLocalRot;
        }
    }

    private void UpdateDirections(float tiltX, float tiltZ)
    {
        float vertical = tiltX;
        float horizontal = -tiltZ;

        SetDirection("UP", vertical > deadzoneAngle, ref _up);
        SetDirection("DOWN", vertical < -deadzoneAngle, ref _down);
        SetDirection("RIGHT", horizontal > deadzoneAngle, ref _right);
        SetDirection("LEFT", horizontal < -deadzoneAngle, ref _left);
    }

    private void SetDirection(string dir, bool active, ref bool currentState)
    {
        if (active == currentState) return;
        currentState = active;

        if (nesBehaviour == null) return;
        if (active) nesBehaviour.PressButton(dir);
        else nesBehaviour.ReleaseButton(dir);
    }

    private void ReleaseAllDirections()
    {
        SetDirection("UP", false, ref _up);
        SetDirection("DOWN", false, ref _down);
        SetDirection("LEFT", false, ref _left);
        SetDirection("RIGHT", false, ref _right);
    }

    private float NormalizeAngle(float angle)
    {
        if (angle > 180f) angle -= 360f;
        return angle;
    }
}