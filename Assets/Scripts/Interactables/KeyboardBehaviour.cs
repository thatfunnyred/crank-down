using UnityEngine;

public class KeyboardBehaviour : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CameraBehaviour cameraBehaviour;

    private void FixedUpdate()
    {
        transform.LookAt(cameraBehaviour.transform.position);
    }
}
