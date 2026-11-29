using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour {
    public static SceneTransition Instance;

    public CanvasGroup fadeCanvasGroup;
    public float fadeDuration = 0.6f;

    private void Awake() {
        if (Instance == null) {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        } else {
            Destroy(gameObject);
        }
    }

    private void Start() {
        fadeCanvasGroup.alpha = 1f;
        StartCoroutine(InitialFadeIn());
    }

    private IEnumerator InitialFadeIn() {
        // Wait 1 frame so Unity finishes Editor/scene startup lag before fading
        yield return null;
        yield return StartCoroutine(Fade(0f));
    }

    public void LoadSceneSmooth(string sceneName) {
        StartCoroutine(TransitionRoutine(sceneName));
    }

    private IEnumerator TransitionRoutine(string sceneName) {
        yield return StartCoroutine(Fade(1f));

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        while (!op.isDone) {
            yield return null;
        }

        Time.timeScale = 1f;
        yield return StartCoroutine(Fade(0f));
    }

    private IEnumerator Fade(float targetAlpha) {
        float startAlpha = fadeCanvasGroup.alpha;
        float timer = 0f;

        while (timer < fadeDuration) {
            timer += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            fadeCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, timer / fadeDuration);
            yield return null;
        }

        fadeCanvasGroup.alpha = targetAlpha;
    }
}