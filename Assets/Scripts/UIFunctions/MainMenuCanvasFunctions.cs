using System.Collections;
using UnityEngine;

public class MainMenuCanvasFunctions : MonoBehaviour {
    [SerializeField] private CanvasGroup tutorialPanel;
    [SerializeField] private CanvasGroup creditsPanel;

    [SerializeField] private string gameSceneName = "AbandonedFactory";
    [SerializeField] private float fadeTime = 0.2f;

    private void Start() {
        SetPanelInstant(tutorialPanel, false);
        SetPanelInstant(creditsPanel, false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void StartGame() {
        if (SceneTransition.Instance != null)
            SceneTransition.Instance.LoadSceneSmooth(gameSceneName);
        else
            UnityEngine.SceneManagement.SceneManager.LoadScene(gameSceneName);
    }

    public void HowToPlay() {
        StartCoroutine(FadePanel(tutorialPanel, true));
    }

    public void OpenCredits() {
        StartCoroutine(FadePanel(creditsPanel, true));
    }

    public void BackButton() {
        if (tutorialPanel.gameObject.activeSelf)
            StartCoroutine(FadePanel(tutorialPanel, false));

        if (creditsPanel.gameObject.activeSelf)
            StartCoroutine(FadePanel(creditsPanel, false));
    }

    public void QuitGame() {
        Application.Quit();
    }

    private void SetPanelInstant(CanvasGroup panel, bool show) {
        panel.alpha = show ? 1f : 0f;
        panel.interactable = show;
        panel.blocksRaycasts = show;
        panel.gameObject.SetActive(show);
    }

    private IEnumerator FadePanel(CanvasGroup panel, bool show) {
        if (show) panel.gameObject.SetActive(true);

        panel.interactable = show;
        panel.blocksRaycasts = show;

        float startAlpha = panel.alpha;
        float targetAlpha = show ? 1f : 0f;
        float timer = 0f;

        while (timer < fadeTime) {
            timer += Time.unscaledDeltaTime;
            panel.alpha = Mathf.Lerp(startAlpha, targetAlpha, timer / fadeTime);
            yield return null;
        }

        panel.alpha = targetAlpha;
        if (!show) panel.gameObject.SetActive(false);
    }
}