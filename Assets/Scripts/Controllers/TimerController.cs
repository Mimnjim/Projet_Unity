using TMPro;
using UnityEngine;

public class TimerController : MonoBehaviour
{
    public TMP_Dropdown timeDropdown;

    public TextMeshProUGUI timerText;

    private float timeRemaining = 0f; // the "f" stands for "float", showing we manipulate with float values 
    private bool isTimerActive = false;
    private bool isPaused = false;

    void Start()
    {
        if (timerText != null)
        {
            // Default text display 
            timerText.text = "00:00";
        }
    }

    void Update()
    {
        if (isTimerActive && !isPaused)
        {
            if (timeRemaining > 0f)
            {
                timeRemaining -= Time.deltaTime;
                UpdateTimerDisplay();

            }
            else
            {
                timeRemaining = 0f;
                isTimerActive = false;
                isPaused = false;
                UpdateTimerDisplay();

                Debug.Log("Temps écoulé !");
                timerText.text = "Temps écoulé !";

            }
        }
    }

    public void LaunchTime()
    {
        // Get the index selectionned in the dropdown 
        // 0 = 30sec, 1 = 1min, 2 = 2min
        int selectedIndex = timeDropdown.value;

        switch (selectedIndex)
        {
            case 0:
                timeRemaining = 30f;
                break;
            case 1:
                timeRemaining = 60f;
                break;
            case 2:
                timeRemaining = 120f;
                break;
            default:
                timeRemaining = 60f;
                break;
        }
        
        isTimerActive = true;
        isPaused = false;
        UpdateTimerDisplay();
        Debug.Log("Timer lancé pour : " + timeRemaining + " secondes.");
    }

    public void TogglePause()
    {
        if (!isTimerActive)
        {
            return;
        }

        isPaused = !isPaused;
        Debug.Log(isPaused ? "Timer en pause." : "Timer repris.");
    }

    private void UpdateTimerDisplay()
    {
        if (timerText == null)
        {
            return;
        }

        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }
}