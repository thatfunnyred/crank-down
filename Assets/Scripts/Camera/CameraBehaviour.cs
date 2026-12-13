using UnityEngine;

public class CameraBehaviour : MonoBehaviour
{

    [Header("Stats")]
    [SerializeField]
    private float wobbleSpread= 0.08f;
    [SerializeField]
    private float wobbleIncrement = 1f;
    [SerializeField]
    private float minWobbleSpeed = 0f;
    [SerializeField]
    private float cameraShakeSpread= 0.08f;

    [Header("References")]
    [SerializeField]
    private UserBehaviour userBehaviour;
    [SerializeField]
    private Transform camHolder;

    private float cameraY = 0f;
    private float wobbleAngle = 0f;
    private float cameraShakeIncrement = 0f;

    private void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        cameraY = transform.localEulerAngles.x;
    }

    private void FixedUpdate() 
    {
        if(!GameBehaviour.Instance.isRunning()) return;

        updateLook();
        handleWobble();

        handleCameraShake();
        handleFOV();
    }

    private void updateLook()
    {
        Vector2 lookDir = InputBehaviour.Instance.getInputLookVector2();
        cameraY += -lookDir.y * GameBehaviour.Instance.getSensitivity() * Time.fixedDeltaTime;
        cameraY = Mathf.Clamp(cameraY, -90f, 90f);

        float lerpedAngle = Mathf.LerpAngle(transform.localEulerAngles.x, cameraY, GameBehaviour.Instance.getCameraLerpSmoothness());
        transform.localEulerAngles = new Vector3(lerpedAngle, transform.localEulerAngles.y, transform.localEulerAngles.z);
    }

    private void handleWobble()
    {
        if(!userBehaviour.checkGrounded()) return;

        float userCurrentSpeed = userBehaviour.getCurrentSpeed();
        wobbleAngle += userCurrentSpeed > minWobbleSpeed ? Mathf.Clamp(userBehaviour.getCurrentSpeed()/userBehaviour.getMaxSpeed(), 0.2f, 0.3f) * wobbleIncrement : 0f;
        transform.localPosition = new Vector3(0f, Mathf.Cos(wobbleAngle + Mathf.PI/2f) * wobbleSpread, 0f);
    }

    private void handleCameraShake()
    {
        if(cameraShakeIncrement <= 0f)
        {
            camHolder.localPosition = new Vector3(0f, 1.6f, 0f);
            return;
        }

        camHolder.localPosition = new Vector3(Random.Range(0f, 1f) * cameraShakeIncrement * cameraShakeSpread, 1.6f + Random.Range(0f, 1f) * cameraShakeIncrement * cameraShakeSpread, 0f);
    }

    private void handleFOV()
    {
        Camera cam = GetComponent<Camera>();
        float magnitude = userBehaviour.getLinearVelocityMagnitude();
        cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, Mathf.Max(magnitude * 7f, 70f), 5f * Time.fixedDeltaTime);
    }

    public void setCameraShake(float shakeValue)
    {
        cameraShakeIncrement = shakeValue;
    }

}
