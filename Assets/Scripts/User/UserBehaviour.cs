using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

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
    [SerializeField]
    private float interactReach = 2f;

    [Header("References")]
    [SerializeField]
    private LayerMask whatIsGround;
    [SerializeField]
    private CameraBehaviour cameraBehaviour;
    [SerializeField] 
    private ParticleSystem speedLines;
    [SerializeField] Image dashBar;

    private float currentSpeed = 0.0f;
    private float cameraX = 0.0f;
    public bool isGrounded = false;
    private float dashTimeout = 0f;
    private Rigidbody rb;
    private Vector3 dashVelocity;

    private UserInput userInput;

    private void Start() 
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable() 
    {
        userInput = InputBehaviour.Instance.getUserInput();
        userInput.Player.Interact.performed += handleInteract;
    }

    private void OnDisable() 
    {
        userInput.Player.Interact.performed -= handleInteract;
    }

    private void FixedUpdate()
    {
        if(!GameBehaviour.Instance.isRunning()) return;
        
        updateMovement();
        updateLook();

        handleJump();
        handleDash();

        handleFall();
    }

    private void updateMovement() 
    {
        // if(jumpPressed) return;

        if(rb.linearVelocity.magnitude > maxSpeed) 
        {
            speedLines.Play();
            speedLines.startSpeed = Mathf.Max(getLinearVelocityMagnitude(), 5f);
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

        Vector3 moveVelocity = (transform.forward * moveDir.y + transform.right * moveDir.x) * currentSpeed;

        Vector3 planarVelocity = new Vector3(
            moveVelocity.x + dashVelocity.x,
            0f,
            moveVelocity.z + dashVelocity.z
        );

        if (planarVelocity.sqrMagnitude > 0.0001f)
        {
            float radius = 0.5f;
            float extra = 0.1f;
            float checkDist = planarVelocity.magnitude * Time.fixedDeltaTime + extra;

            Vector3 origin = transform.position;

            if (Physics.SphereCast(origin, radius * 0.95f, planarVelocity.normalized, out RaycastHit hit, checkDist))
            {

                if(hit.collider.tag != "finish" && hit.collider.tag != "start") 
                {
                    Vector3 wallNormal = new Vector3(hit.normal.x, 0f, hit.normal.z).normalized;

                    float into = Vector3.Dot(planarVelocity, wallNormal);
                    if (into < 0f)
                    {
                        planarVelocity -= wallNormal * into;
                    }
                }
            }
        }

        rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f) + planarVelocity;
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
        isGrounded = Physics.Raycast(transform.position + (transform.up * 0.5f), -transform.up, out hit, 0.6f, whatIsGround);

        Vector2 moveDir = InputBehaviour.Instance.getInputMoveVector2();
        if(InputBehaviour.Instance.getSpacePressed() && isGrounded)
        {
            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x,
                rb.linearVelocity.y + jumpForce,
                rb.linearVelocity.z
            );
        }
    }

    private void handleDash() 
    {
        dashBar.fillAmount = dashBar.fillAmount > 0.99f ? 1f : Mathf.Lerp(dashBar.fillAmount, (dashCooldown - dashTimeout)/dashCooldown, Time.fixedDeltaTime * 5f);

        Vector2 moveDir = InputBehaviour.Instance.getInputMoveVector2();
        if(InputBehaviour.Instance.getCPressed() && dashTimeout <= 0.1f)
        {
            GetComponent<AudioSource>().Play();

            dashTimeout = dashCooldown;
            dashBar.fillAmount = 0f;

            Vector3 dashDirection = cameraBehaviour.transform.forward;

            dashVelocity = dashDirection * dashForce;

            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x,
                rb.linearVelocity.y + dashDirection.y * dashForce,
                rb.linearVelocity.z
            );
        }

        dashTimeout = dashTimeout > 0.1f ? dashTimeout - Time.fixedDeltaTime : 0f;

        dashVelocity = Vector3.Lerp(dashVelocity, Vector3.zero, Time.fixedDeltaTime * 5f);
    }

    private void handleInteract(InputAction.CallbackContext context) 
    {
        RaycastHit hit;
        Camera cam = cameraBehaviour.GetComponent<Camera>();
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        if (Physics.Raycast(ray, out hit, interactReach))
        {
            switch(hit.collider.tag)
            {
                case "main-door":
                    GameBehaviour.Instance.loadLevel();
                    break;
                case "start":
                    GameBehaviour.Instance.loadRoom();
                    break;
                case "finish":
                    LevelData levelData = hit.collider.GetComponent<LevelData>();
                    GameBehaviour.Instance.completeLevel(levelData.level);
                    break;
                case "left-keyboard":
                    hit.collider.GetComponent<KeyboardBehaviour>().Interact();

                    int previousLevel = GameBehaviour.Instance.getCurrentLevel() - 1;
                    GameBehaviour.Instance.setCurrentLevel(previousLevel);
                    break;
                case "right-keyboard":
                    hit.collider.GetComponent<KeyboardBehaviour>().Interact();

                    int nextLevel = GameBehaviour.Instance.getCurrentLevel() + 1;
                    GameBehaviour.Instance.setCurrentLevel(nextLevel);
                    break;
                case "knob":
                    hit.collider.GetComponent<KnobBehaviour>().Interact();
                    break;
            }
        }
    }

    private void handleFall()
    {
        if(transform.position.y > -20f) return;

        GameBehaviour.Instance.loadRoom();
    }

    public void setCameraX(float value)
    {
        cameraX = value;
    }

    public void resetMomentum()
    {
        currentSpeed = 0f;
        dashVelocity = Vector3.zero;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    public float getLinearVelocityMagnitude()
    {
        return rb.linearVelocity.magnitude;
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
