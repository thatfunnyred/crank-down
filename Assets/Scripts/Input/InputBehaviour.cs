using UnityEngine;

[DefaultExecutionOrder(-100)]
public class InputBehaviour : MonoBehaviour
{
    public static InputBehaviour Instance {get; private set;}
    private UserInput userInput;

    private void Awake()
    {
        if(Instance != null && Instance != this) 
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        userInput = new UserInput();
    }

    private void OnEnable()
    {
        userInput.Enable();
    }

    private void OnDisable()
    {
        userInput.Disable();
    }

    public Vector2 getInputMoveVector2()
    {
        Vector2 moveDir = userInput.Player.Move.ReadValue<Vector2>();
        
        return moveDir;
    }

    public Vector2 getInputLookVector2()
    {
        Vector2 lookDir = userInput.Player.Look.ReadValue<Vector2>();
        
        return lookDir;
    }

    public bool getShiftPressed()
    {
        bool shiftPressed = userInput.Player.Sprint.ReadValue<float>() == 1f;

        return shiftPressed;
    }

    public bool getSpacePressed()
    {
        bool spacePressed = userInput.Player.Jump.ReadValue<float>() == 1f;

        return spacePressed;
    }

    public bool getCPressed()
    {
        bool CPressed = userInput.Player.Dash.ReadValue<float>() == 1f;

        return CPressed;
    }

    public bool getEPressed()
    {
        bool EPressed = userInput.Player.Interact.ReadValue<float>() == 1f;

        return EPressed;
    }

    public bool getEnterPressed()
    {
        bool EnterPressed = userInput.Player.Enter.ReadValue<float>() == 1f;

        return EnterPressed;
    }

    public UserInput getUserInput()
    {
        return userInput;
    }
}
