using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIMamager : MonoBehaviour
{
    public static UIMamager Instance;

    [Header("Default Setting")]
    [SerializeField] private TextMeshProUGUI interactText;
    [SerializeField] private Image flashlightEnegyBar;
    [SerializeField] private FlashlightController flashlightController;

    [Header("Player Dialoge")]
    [SerializeField] private TextMeshProUGUI dialogText;

    [Header("Page Setting")]
    [SerializeField] private GameObject pageUI;
    [SerializeField] private TextMeshProUGUI pageText;

    [Header("other UI Setting")]
    [SerializeField] private GameObject optionPanel;
    [SerializeField] private GameObject gameOverUI;
    [SerializeField] private GameObject winUI;

    [Header("Audio Option")]
    [SerializeField] private Slider bgSlider;
    [SerializeField] private Slider sfxSlider;

    public AudioClip BGAudio;
    public AudioClip HuntingAudio;
    public AudioClip gameOver;
    public void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

        }
        else Destroy(gameObject);
    }
    private void Start()
    {
        if (interactText != null) interactText.enabled = false;
        if (dialogText != null) dialogText.text = string.Empty;

        if (AudioManager .instance != null) SetupAudioSliders();
        if (AudioManager.instance != null && BGAudio != null) AudioManager.instance.PlayBGSound(BGAudio);
    }
    private void Update()
    {
        if(flashlightEnegyBar != null) UpdateFlasglightEnegy();
    }
    public void ShowInteractText(bool show)
    {
        if(interactText == null) return;
        interactText.enabled = show;

    }
    public void ShowPage(bool show, string text)
    {
        if(pageUI == null) return;
        pageUI.SetActive(show);
        if (pageText != null) pageText.text = text;
    }

    public void OpenOption(bool open)
    {
        if(optionPanel != null) optionPanel.SetActive(open);
    }
    public void ShowGameover(bool open)
    {
        if(gameOverUI != null) gameOverUI.SetActive(open);
    }
    public void ShowWinUI(bool open)
    {
        if(winUI != null) winUI.SetActive(open);
    }
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ResetUI();
    }

    private void ResetUI()
    {
        if (interactText != null) interactText.enabled = false;
        if (pageUI != null) pageUI.SetActive(false);
        if (optionPanel != null) optionPanel.SetActive(false);
        if (gameOverUI != null) gameOverUI.SetActive(false);
    }

    public void ShowDialogue(string text, float DelayTime)
    {        
        StartCoroutine(ShowDialogueCoroutine(text, DelayTime));
    }
    public IEnumerator ShowDialogueCoroutine(string text, float DelayTime)
    {
        if (dialogText != null) dialogText.text = text;
        yield return new WaitForSecondsRealtime(DelayTime);
        if (dialogText != null) dialogText.text = string.Empty;
    }    
    private void SetupAudioSliders()
    {
        if (bgSlider != null)
        {
            bgSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("BGVolume", 0.5f));
            bgSlider.onValueChanged.RemoveAllListeners();
            bgSlider.onValueChanged.AddListener(OnBgSliderChanged);
        }

        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("SFXVolume", 0.5f));
            sfxSlider.onValueChanged.RemoveAllListeners();
            sfxSlider.onValueChanged.AddListener(OnSfxSliderChanged);
        }
    }

    private void OnBgSliderChanged(float value)
    {
        if (AudioManager.instance != null)
            AudioManager.instance.SetMasterVolume(value);
    }

    private void OnSfxSliderChanged(float value)
    {
        if (AudioManager.instance != null)
            AudioManager.instance.SetSFXVolume(value);
    }

    public void UpdateFlasglightEnegy()
    {
        flashlightEnegyBar.fillAmount = flashlightController.CurrentEnergy / flashlightController.MaxEnergy;
    }
}
