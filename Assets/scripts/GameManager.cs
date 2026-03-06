using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public interface IInteractable
{
    void Interact(PlayerController player);
    string GetProximityMessage(PlayerController player);
}
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Level Settings")]
    public int currentLevel = 1;
    public int answersNeededPerLevel = 3;
    public int answersCollected = 0;

    [Header("Game State")]
    public bool isGameOver = false;
    public bool isPaused = false;

    [Header("UI References")]
    public TMP_Text levelText;
    public TMP_Text answersText;
    public GameObject gameOverPanel;
    public GameObject levelCompletePanel;
    public GameObject SpeechPanel;
    private TMP_Text Speech;
    private Coroutine speechCoroutine;

    private void Awake()
    {

        if (Instance != null && Instance != this)
        {
            Destroy(Instance.gameObject); 
        }
        Instance = this;
        

        isGameOver = false;
        isPaused = false;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        UpdateUI();
        Speech = SpeechPanel.GetComponentInChildren<TMP_Text>();
    }

    public void SetSpeech(string speech, Color color)
    {
        Speech.text = speech;
        Speech.color = color;
        SpeechPanel.SetActive(true);

        if (speechCoroutine != null) StopCoroutine(speechCoroutine);
        speechCoroutine = StartCoroutine(HideSpeechAfterDelay(3f));
    }
    public void StopSpeech()
    {
        SpeechPanel.SetActive(false);
        Speech.text = null;
    }

    public void CollectAnswer()
    {
        SoundManager.Instance.PlayStudentCopying();
        answersCollected++;
        UpdateUI();

        if (answersCollected >= answersNeededPerLevel)
        {
            LevelComplete();
        }
    }

    private void LevelComplete()
    {
        Instance.SetSpeech("Level Complete!", Color.green);
        SoundManager.Instance.PlayGameWon();
        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(true);

        isPaused = true;
    }

    public void NextLevel()
    {
        currentLevel++;
        answersCollected = 0;
        if (answersNeededPerLevel < 15) answersNeededPerLevel += currentLevel;
        isPaused = false;

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);
        UpdateUI();
        FindFirstObjectByType<StartLevel>().ReinitializeForNextLevel();
    }

    public void GameOver()
    {
        isGameOver = true;
        isPaused = true;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
        SoundManager.Instance.PlayGameLost();
    }

    public void RestartGame()
    {
        isGameOver = false;
        isPaused = false;
        Time.timeScale = 1f;

        FindFirstObjectByType<StartLevel>().ReinitializeForNextLevel();

    }
    public void quitGame()
    {
        Application.Quit();
    }


    private void UpdateUI()
    {
        if (levelText != null)
            levelText.text = "Level: " + currentLevel;

        if (answersText != null)
            answersText.text = "Answers: " + answersCollected + "/" + answersNeededPerLevel;
    }


    private IEnumerator HideSpeechAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SpeechPanel.SetActive(false);
    }
}