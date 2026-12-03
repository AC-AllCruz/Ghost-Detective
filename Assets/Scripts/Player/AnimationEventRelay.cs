using UnityEngine;

public class AnimationEventRelay : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioClip[] walkSound;
    private int currentSoundIndex = 0;

    public void PlayFootstepSFX()
    {
        AudioClip soundToPlay = walkSound[currentSoundIndex];
        if (soundToPlay != null && AudioManager.instance != null)
        {
            AudioManager.instance.PlayPlayerSfxSound(soundToPlay);
            
            // Update the index for the next sound
            currentSoundIndex = (currentSoundIndex + 1) % walkSound.Length;
        } 
    }
}
