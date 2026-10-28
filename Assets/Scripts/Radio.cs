using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class DualTrackLooper : MonoBehaviour
{
    [Header("Audio Clips")]
    public AudioClip track1;
    public AudioClip track2;

    private AudioSource audioSource;
    private bool playingFirstTrack = true;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        // Ensure "Loop" is turned off in the Inspector so we can detect when a track ends
        audioSource.loop = false;

        // Assign and play the first track immediately if you want it to start on awake
        if (track1 != null)
        {
            audioSource.clip = track1;
            audioSource.Play();
        }
    }

    void Update()
    {
        // Check if the current track has finished playing
        if (!audioSource.isPlaying)
        {
            SwapAndPlayNext();
        }
    }

    void SwapAndPlayNext()
    {
        // Toggle the tracker boolean
        playingFirstTrack = !playingFirstTrack;

        // Assign the alternate track based on the current state
        if (playingFirstTrack)
        {
            audioSource.clip = track1;
        }
        else
        {
            audioSource.clip = track2;
        }

        // Play the newly assigned track
        if (audioSource.clip != null)
        {
            audioSource.Play();
        }
    }
}