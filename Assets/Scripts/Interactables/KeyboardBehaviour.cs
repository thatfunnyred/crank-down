using UnityEngine;
using System.Collections;

public class KeyboardBehaviour : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CameraBehaviour cameraBehaviour;

    private Vector3 startScale;

    private void Start()
    {
        startScale = transform.localScale;
    }

    private void FixedUpdate()
    {
        transform.LookAt(cameraBehaviour.transform.position);
    }

    private IEnumerator InteractEffect()
    {
        transform.localScale = startScale * 0.9f;

        yield return new WaitForSeconds(0.1f);

        transform.localScale = startScale;
    }

    public void Interact()
    {
        StartCoroutine(InteractEffect());
    }
}
