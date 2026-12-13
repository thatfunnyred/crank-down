using UnityEngine;
using TMPro;

public class KnobBehaviour : MonoBehaviour
{
    [SerializeField] float[] states;
    [SerializeField] private float rotationSpeed;
    [SerializeField] private TMP_Text knobDisplay;

    private int[] values = {11, 16, 21, 26};
    private int currentRotation = 0;
    private float currentY;

    private void Start()
    {
        GameBehaviour.Instance.setCurrentTimeSet(values[currentRotation]);
    }

    private void FixedUpdate()
    {
        currentY = Mathf.LerpAngle(currentY, states[currentRotation], Time.fixedDeltaTime * rotationSpeed);

        Vector3 rotationAngles = new Vector3(transform.localEulerAngles.x, currentY, transform.localEulerAngles.z);
        transform.localEulerAngles = rotationAngles;
    }

    public void Interact()
    {
        int totalTimeLeft = GameBehaviour.Instance.getTotalTimeLeft();
        currentRotation = currentRotation >= 3 ? 0 : currentRotation + 1;

        if(totalTimeLeft < values[currentRotation])
        {
            if(currentRotation == 1)
            {
                //TELL THE PLAYER THAT HE/SHE DOESNT HAVE ENOUGH TIME;
                GameBehaviour.Instance.addToolTip("You don't have enough balance to set more time for this level.");
                currentRotation = 0;
                return;
            }

            currentRotation = 0;
        }

        knobDisplay.text = values[currentRotation].ToString();
        GameBehaviour.Instance.setCurrentTimeSet(values[currentRotation]);
        GameBehaviour.Instance.updateDisplay();
    }
}
