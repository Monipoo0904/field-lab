using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

// Field Lab: Species Scanner
// Runs the game: start screen -> find every species -> end screen.
// Put this on an empty GameObject called "GameManager".
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Screens")]
    public GameObject startPanel;
    public GameObject gamePanel;
    public GameObject endPanel;
    public FactCard factCard;

    [Header("Buttons")]
    public Button playButton;
    public Button hintButton;      // optional
    public Button playAgainButton;

    [Header("Text")]
    public TMP_Text counterText;
    public TMP_Text timerText;     // optional
    public TMP_Text endText;

    [Header("Settings")]
    [Tooltip("Seconds the player must wait between hints.")]
    public float hintCooldown = 10f;

    readonly List<Species> species = new List<Species>();
    int foundCount;
    float elapsed;
    bool playing;
    float nextHintTime;

    // Species check this before letting the player tap them.
    public bool CanTap => playing && !factCard.IsOpen;

    void Awake()
    {
        Instance = this;
        Application.targetFrameRate = 60;              // smooth on phones
        Screen.sleepTimeout = SleepTimeout.NeverSleep; // screen stays on while playing
    }

    void Start()
    {
        // Finds every Species in the scene automatically, even inside hidden panels.
        species.AddRange(FindObjectsOfType<Species>(true));

        playButton.onClick.AddListener(StartGame);
        playAgainButton.onClick.AddListener(PlayAgain);
        if (hintButton) hintButton.onClick.AddListener(ShowHint);

        startPanel.SetActive(true);
        gamePanel.SetActive(false);
        endPanel.SetActive(false);
        factCard.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!playing) return;

        if (hintButton) hintButton.interactable = Time.time >= nextHintTime;

        if (factCard.IsOpen) return; // timer pauses while reading a fact
        elapsed += Time.deltaTime;
        if (timerText) timerText.text = FormatTime(elapsed);
    }

    void StartGame()
    {
        foundCount = 0;
        elapsed = 0f;
        nextHintTime = Time.time + hintCooldown;

        startPanel.SetActive(false);
        gamePanel.SetActive(true);
        UpdateCounter();
        if (timerText) timerText.text = FormatTime(0f);
        playing = true;
    }

    // Called by a Species when the player taps it.
    public void OnSpeciesFound(Species s)
    {
        foundCount++;
        UpdateCounter();

        factCard.Show(s, () =>
        {
            if (foundCount >= species.Count) EndGame();
        });
    }

    void ShowHint()
    {
        List<Species> hidden = species.FindAll(x => !x.Found);
        if (hidden.Count == 0) return;

        hidden[Random.Range(0, hidden.Count)].PlayHint();
        nextHintTime = Time.time + hintCooldown;
    }

    void EndGame()
    {
        playing = false;
        gamePanel.SetActive(false);
        endPanel.SetActive(true);
        endText.text = $"Field guide complete!\nYou found all {species.Count} species in {FormatTime(elapsed)}.";
    }

    void PlayAgain()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void UpdateCounter()
    {
        counterText.text = $"Found: {foundCount} / {species.Count}";
    }

    static string FormatTime(float seconds)
    {
        int m = Mathf.FloorToInt(seconds / 60f);
        int s = Mathf.FloorToInt(seconds % 60f);
        return $"{m}:{s:00}";
    }
}
