using UnityEngine;

public class InteractableHintBehaviour : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private UserBehaviour userBehaviour;
    [SerializeField] private CameraBehaviour cameraBehaviour;

    private void FixedUpdate()
    {
        transform.LookAt(cameraBehaviour.transform.position);
    }

    private void OnTriggerEnter(Collider collider)
    {
        if(collider.tag != "player") return;
        transform.GetChild(0).gameObject.SetActive(true);
    }

    private void OnTriggerExit(Collider collider)
    {
        if(collider.tag != "player") return;
        transform.GetChild(0).gameObject.SetActive(false);
    }
}
