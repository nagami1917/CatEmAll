using UnityEngine;
using UnityEngine.Playables;

public class StoryTimelineController : MonoBehaviour
{
    [Header("References")]
    public PlayableDirector director;       // drag your StoryDirector here
    public GameObject skipButton;           // optional: show skip button during playback

    void Start()
    {
        // Make sure it doesn't auto-play
        director.playOnAwake = false;

        // Listen for when the timeline finishes
        director.stopped += OnTimelineFinished;
    }

    // Call this from your Play Button's OnClick()
    public void PlayStory()
    {
        director.Play();

        if (skipButton != null)
            skipButton.SetActive(true);     // show skip button when story starts
    }

    // Call this from your Skip Button's OnClick()
    public void SkipStory()
    {
        director.time = director.duration;  // jump to the end
        director.Evaluate();                // force evaluate final frame
        director.Stop();                    // trigger the stopped event

        OnTimelineFinished(director);       // manually call cleanup
    }

    void OnTimelineFinished(PlayableDirector pd)
    {
        Debug.Log("Story finished or skipped!");

        if (skipButton != null)
            skipButton.SetActive(false);    // hide skip button

        // Add your post-story logic here:
        // SceneManager.LoadScene("GameScene");
        // gameplayUI.SetActive(true);
    }

    void OnDestroy()
    {
        director.stopped -= OnTimelineFinished;
    }
}