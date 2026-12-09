using UnityEngine;

public class UserBehaviour : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField]
    private float speedIncrement = 2.0f;
    [SerializeField]
    private float minSpeed = 2.0f;
    [SerializeField]
    private float maxSpeed = 15.0f;
    [SerializeField]
    private float shiftSpeedMultiplier = 1.2f;
    [SerializeField]
    private float jumpForce = 15f;
    [SerializeField]
    private float dashCooldown = 2f;
    [SerializeField]
    private float dashForce = 2f;

    [Header("References")]
    [SerializeField]
    private LayerMask whatIsGround;
    [SerializeField]
    private CameraBehaviour cameraBehaviour;
    [SerializeField] 
    private ParticleSystem speedLines;

    private float currentSpeed = 0.0f;
    private float cameraX = 0.0f;
    [SerializeField]
    private bool isGrounded = false;
    private float dashTimeout = 0f;

    private void FixedUpdate()
    {
        updateMovement();
        updateLook();

        handleJump();
        handleDash();
    }

    private void updateMovement() 
    {
        // if(jumpPressed) return;

        if(currentSpeed > maxSpeed) 
        {
            speedLines.Play();
        }else{
            speedLines.Stop();
        }

        float currentMaxSpeed = InputBehaviour.Instance.getShiftPressed() ? maxSpeed * shiftSpeedMultiplier : maxSpeed;

        Vector2 moveDir = InputBehaviour.Instance.getInputMoveVector2();
    
        if(Mathf.Abs(moveDir.magnitude) > 0f)
        {
            currentSpeed = currentSpeed < minSpeed ? minSpeed : currentSpeed + speedIncrement * Time.fixedDeltaTime;
        }else{
            currentSpeed = currentSpeed < 1f ? 0f : Mathf.Lerp(currentSpeed, 0f, speedIncrement * Time.fixedDeltaTime);
        }

        currentSpeed = Mathf.Clamp(currentSpeed, -currentMaxSpeed, currentMaxSpeed);

        transform.position += (transform.forward * moveDir.y + transform.right * moveDir.x) * currentSpeed * Time.fixedDeltaTime;
    }

    private void updateLook()
    {
        Vector2 lookDir = InputBehaviour.Instance.getInputLookVector2();

        cameraX += lookDir.x * GameBehaviour.Instance.getSensitivity() * Time.fixedDeltaTime;

        float lerpedAngle = Mathf.LerpAngle(transform.eulerAngles.y, cameraX, GameBehaviour.Instance.getCameraLerpSmoothness());
        transform.eulerAngles = new Vector3(0f, lerpedAngle, 0f);
    }

    private void handleJump() 
    {
        RaycastHit hit;
        isGrounded = Physics.Raycast(transform.position + (transform.up * 1.5f), -transform.up, out hit, 2f, whatIsGround);

        Vector2 moveDir = InputBehaviour.Instance.getInputMoveVector2();
        if(InputBehaviour.Instance.getSpacePressed() && isGrounded)
        {
            GetComponent<Rigidbody>().AddForce((transform.up) * jumpForce, ForceMode.Impulse);
        }

        // jumpPressed = jumpPressed ? true : InputBehaviour.Instance.getSpacePressed() && isGrounded;

        // if(jumpPressed)
        // {
        //     jumpPressedTime += Time.fixedDeltaTime;
        //     jumpPressedTime = Mathf.Clamp(jumpPressedTime, 1f, 2f);

        //     cameraBehaviour.setCameraShake(jumpPressedTime);

        //     if(!InputBehaviour.Instance.getSpacePressed())
        //     {
        //         GetComponent<Rigidbody>().AddForce((transform.up + transform.forward) * jumpForce * jumpPressedTime, ForceMode.Impulse);
        //         jumpPressed = false;
        //         jumpPressedTime = 0f;
        //         cameraBehaviour.setCameraShake(0f);
        //     }
        // }
    }

    private void handleDash() 
    {
        Vector2 moveDir = InputBehaviour.Instance.getInputMoveVector2();
        if(InputBehaviour.Instance.getCPressed() && dashTimeout <= 0.1f)
        {
            dashTimeout = dashCooldown;
            GetComponent<Rigidbody>().AddForce((transform.forward * moveDir.y + transform.right * moveDir.x) * dashForce, ForceMode.Impulse);
        }

        if(dashTimeout > 0.1f) dashTimeout -= Time.fixedDeltaTime;
    }

    public float getCurrentSpeed() 
    {
        return currentSpeed;
    }

    public float getMaxSpeed() 
    {
        float currentMaxSpeed = InputBehaviour.Instance.getShiftPressed() ? maxSpeed * shiftSpeedMultiplier : maxSpeed;

        return currentMaxSpeed;
    }

    public bool checkGrounded()
    {
        return isGrounded;
    }
}
