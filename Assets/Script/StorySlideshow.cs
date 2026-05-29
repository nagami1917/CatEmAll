using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class StorySlideshow : MonoBehaviour
{
    [Header("UI References")]
    public GameObject storyPanel;        // the black panel
    public Image storyImage;             // the picture
    public TextMeshProUGUI storyText;    // the sentence below
    public GameObject skipButton;        // skip button

    [Header("Slides — add your images + sentences here")]
    public SlideData[] slides;

    [Header("Settings")]
    public float fadeDuration = 0.5f;
    public float holdDuration = 3.5f;   // how long each slide stays before auto-advancing

    private int currentIndex = 0;
    private bool isSkipping = false;

    // ── Called by your Play Button ──────────────────────────
    public void PlayStory()
    {
        if (slides.Length == 0) return;

        currentIndex = 0;
        isSkipping = false;

        storyPanel.SetActive(true);
        skipButton.SetActive(true);

        // start fully invisible
        SetAlpha(0f);
        storyText.alpha = 0f;

        StartCoroutine(RunSlideshow());
    }

    // ── Called by your Skip Button ──────────────────────────
    public void SkipStory()
    {
        isSkipping = true;
        StopAllCoroutines();
        StartCoroutine(EndStory());
    }

    // ── Main slideshow loop ─────────────────────────────────
    IEnumerator RunSlideshow()
    {
        for (int i = 0; i < slides.Length; i++)
        {
            if (isSkipping) yield break;

            currentIndex = i;

            // Set content
            storyImage.sprite = slides[i].image;
            storyText.text = slides[i].sentence;

            // Fade in image + text together
            yield return StartCoroutine(FadeAll(0f, 1f));

            // Hold
            yield return new WaitForSeconds(holdDuration);

            if (isSkipping) yield break;

            // Fade out before next slide
            if (i < slides.Length - 1)
                yield return StartCoroutine(FadeAll(1f, 0f));
        }

        // Story finished naturally
        yield return StartCoroutine(EndStory());
    }

    IEnumerator EndStory()
    {
        yield return StartCoroutine(FadeAll(1f, 0f));

        storyPanel.SetActive(false);
        skipButton.SetActive(false);

        OnStoryFinished();
    }
    void OnStoryFinished()
    {
        Debug.Log("Story done!");
        // 👇 Replace "GameScene" with your actual scene name
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
    }

    // ── Helpers ─────────────────────────────────────────────
    IEnumerator FadeAll(float from, float to)
    {
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(from, to, t / fadeDuration);
            SetAlpha(alpha);
            storyText.alpha = alpha;
            yield return null;
        }
        SetAlpha(to);
        storyText.alpha = to;
    }

    void SetAlpha(float a)
    {
        Color c = storyImage.color;
        c.a = a;
        storyImage.color = c;
    }
}