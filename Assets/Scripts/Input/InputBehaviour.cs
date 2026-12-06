using UnityEngine;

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

        DontDestroyOnLoad(gameObject);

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
}
