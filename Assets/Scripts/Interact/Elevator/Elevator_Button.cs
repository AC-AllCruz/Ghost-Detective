using System.Collections;
using UnityEngine;

public class Elevator_Button : Interact_Base
{
    [SerializeField] private Elevator_Door elevatorDoor;
    [SerializeField] private float openDuration = 3f;

    [SerializeField] private bool IsLock = false;

    public override void Interact()
    {
        if (IsLock)
        {
            ElevatorKeypadUI.Instance.OpenKeypad(elevatorDoor);
            UIMamager.Instance.ShowInteractText(false);
            return;
        }

        StartCoroutine(OpenElevator(openDuration));
        UIMamager.Instance.ShowInteractText(false);
    }

    IEnumerator OpenElevator(float delay)
    {
        Debug.Log("Elevator button pressed. Opening doors...");
        UIMamager.Instance.ShowInteractText(false);
        elevatorDoor.OpenDoor();
        yield return new WaitForSeconds(delay);
        elevatorDoor.CloseDoor();
    }
}
