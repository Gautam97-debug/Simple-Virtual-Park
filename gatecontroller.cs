using UnityEngine;

public class GateController : MonoBehaviour
{
    public Animator leftGateAnimator;  // Drag first gate here
    public Animator rightGateAnimator; // Drag second gate here
    private bool isOpen = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) // Space toggles both gates
        {
            if (!isOpen)
            {
                leftGateAnimator.Play("GateOpen");
                rightGateAnimator.Play("GateOpen");
                isOpen = true;
            }
            else
            {
                leftGateAnimator.Play("GateClose");
                rightGateAnimator.Play("GateClose");
                isOpen = false;
            }
        }
    }
}

