using UnityEngine;

// Forces unity to add an audio source when creating this component
[RequireComponent(typeof(AudioSource))]
public class PlaySound : MonoBehaviour
{
  public AudioSource source;
  private float defaultSourcePitch;

  // [OPTIONAL] Create a list of audio clips to replace source.clip

  // Start is called once before the first execution of Update after the MonoBehaviour is created
  void Start()
  {
    // try to get the component on this object if source does not exist 
    // Destroy this component if you cannot get a source

    // Otherwise: disable play on awake (or do that in the inspector)
    // Set the default source ptich to the pitch on the component
  }

  // Play is called via Unity (events)
  void Play()
  {
    // [OPTIONAL] Select a random audio clip from your list
    // [OPTIONAL] Set the clip on the source

    // Set the source pitch to a random number (percentage based from default pitch)

    // Play the clip
  }
}
