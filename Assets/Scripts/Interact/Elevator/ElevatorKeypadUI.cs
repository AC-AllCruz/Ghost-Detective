using TMPro;
using UnityEngine;

public class ElevatorKeypadUI : MonoBehaviour
{
    public static ElevatorKeypadUI Instance;

    [Header("Keypad UI References")]
    [SerializeField] private GameObject keypadUI; // Reference to the keypad UI GameObject
    [SerializeField] private TextMeshProUGUI inputDisplay; // Reference to the TextMeshProUGUI component for displaying input

    [Header("Keypad Settings")]
    [SerializeField] private string correctCode = "1234"; // The correct code to unlock the elevator
    private string CurrentInput = ""; // The current input entered by the player

    [SerializeField] private Elevator_Door currentDoor; // Reference to the Elevator_Door script

    [SerializeField] private AudioClip buttonClickSFX; // Sound effect for button clicks

    private void Awake()
    {       
        Instance = this;       
    }


    public void OpenKeypad(Elevator_Door elevatorDoor)
    {
        currentDoor = elevatorDoor; // Store the reference to the current elevator door
        keypadUI.SetActive(true); // Show the keypad UI
        CurrentInput = ""; // Reset the current input
        inputDisplay.text = ""; // Clear the input display

        GameManager.instance.ChangeState(GameState.Keypad); // Pause the game when the keypad is open
    }
    public void CloseKeypad()
    {
        Debug.Log("Closing Keypad");
        CurrentInput = "";
        inputDisplay.text = "";

        currentDoor = null;

        keypadUI.SetActive(false); // Hide the keypad UI
        GameManager.instance.ChangeState(GameState.Playing); // Resume the game when the keypad is closed
    }


    // Method to handle number button clicks

    public void OnNumberButtonClick(string number)
    {
        if (CurrentInput.Length < 4) // Limit input to 4 digits
        {
            if(AudioManager.instance != null) AudioManager.instance.PlayPlayerSfxSound(buttonClickSFX); // Play button click sound
            CurrentInput += number; // Append the clicked number to the current input
            inputDisplay.text = CurrentInput; // Update the input display
        }
    }
    public void BackSpace()
    {
        if (CurrentInput.Length > 0) // Check if there is input to delete
        {
            CurrentInput = CurrentInput.Substring(0, CurrentInput.Length - 1); // Remove the last character from the current input
            inputDisplay.text = CurrentInput; // Update the input display
        }   
    }
    public void SubmitCode()
    {
        Debug.Log("Submitting Code: " + CurrentInput);
        if (CurrentInput == correctCode) // Check if the entered code is correct
        {

            currentDoor.OpenDoor(); // Open the elevator door
            CloseKeypad(); // Close the keypad UI
                    
            UIMamager.Instance.ShowDialogue("Code accepted. Elevator unlocked.", 2f); // Show a dialogue message for 2 seconds
            CurrentInput = ""; // Reset the current input
            inputDisplay.text = ""; // Clear the input display
        }
        else
        {

            UIMamager.Instance.ShowDialogue("Incorrect code. hmm, let me think again.",2f); // Show a dialogue message for 2 seconds
            CurrentInput = ""; // Reset the current input
            inputDisplay.text = ""; // Clear the input display
        }
    }
}
