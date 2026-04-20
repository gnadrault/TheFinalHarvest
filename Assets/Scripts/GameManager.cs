using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using Image = UnityEngine.UI.Image;

public class GameManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI hungerLevelText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private Image hungerFill;
    [SerializeField] private TextMeshProUGUI endGameText;
    
    [Header("Variables")]
    [SerializeField] private float hungerMaxLevel = 300f;
    [SerializeField] private float hungerDecreaseSpeed = 1f;
    [SerializeField] private float timerMax = 120f;
    
    [Header("Input")]
    [SerializeField] private InputActionReference pauseActionRef;
    
    [Header("References")]
    [SerializeField] private GameObject hud;
    [SerializeField] private GameObject endMenu;
    [SerializeField] private GameObject pauseMenu;
    
    [Header("SFX")]
    [SerializeField] private AudioClip gameoverClip;
    [SerializeField] private AudioClip winClip;
    
    private bool _gameDone;
    private float _hungerLevel;
    private float _currentTime;
    private AudioSource _audioSource;
    public static GameManager Instance;
    
    private void Awake()
    {
        // Singleton
        if (Instance == null)
        {
            Instance = this;
            _audioSource = GetComponent<AudioSource>();
            Time.timeScale = 1f; // Fix bug : the game is paused if already back to menu
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        _gameDone = false;
        _hungerLevel = hungerMaxLevel;
        _currentTime = timerMax;
    }
    
    private void OnEnable()
    {
        pauseActionRef.action.performed += OnPause;

    }

    private void OnDisable()
    {
        pauseActionRef.action.performed -= OnPause;
    }
    
    private void Update()
    {
        if (_gameDone) return;
        _currentTime -= Time.deltaTime;
        if (_currentTime <= 0f)
        {
            _currentTime = 0f;
            EndMenu(true);
        }
        
        _hungerLevel -= Time.deltaTime * hungerDecreaseSpeed;
        if (_hungerLevel <= 0f)
        {
            _hungerLevel = 0f;
            EndMenu(false);
        }

        hungerFill.fillAmount = _hungerLevel / hungerMaxLevel;
        hungerLevelText.text = (int)_hungerLevel + " / " +  hungerMaxLevel;
        timerText.text = FormatTime(_currentTime);
    }
    
    public void AddHunger(float amount)
    {
        _hungerLevel = Mathf.Min(_hungerLevel + amount, hungerMaxLevel);
    }

    private string FormatTime(float time)
    {
        int minutes = (int)(time / 60);
        int seconds = (int)(time % 60);
        
        return $"{minutes:D2}:{seconds:D2}"; // Force 2 digits for minutes and seconds
    }
    
    /**
     * Pause/Resume the game, enable/disable HUD & Pause menu
     */
    private void OnPause(InputAction.CallbackContext obj)
    {
        Time.timeScale = Time.timeScale == 0 ? 1 : 0;
        hud.SetActive(Time.timeScale > 0);
        pauseMenu.SetActive(Time.timeScale == 0);
    }
        
    /**
     * End game menu, GameOver or Win
     */
    private void EndMenu(bool win)
    {
        _gameDone = true;
        Time.timeScale = 0f;
        endGameText.text = win ? "You Win!" : "You Lose!";
        _audioSource.clip = win ? winClip : gameoverClip;
        _audioSource.loop = false;
        _audioSource.Play();
        hud.SetActive(false);
        endMenu.SetActive(true);
    }
}
