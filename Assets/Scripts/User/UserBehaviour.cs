using UnityEngine;

public class UserBehaviour : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField]
    private float speed = 5.0f;

    private void Update()
    {
        Vector2 moveDir = InputBehaviour.Instance.getInputMoveVector2();

        transform.position += new Vector3(moveDir.x, 0f, moveDir.y) * speed * Time.deltaTime;
    }
}
