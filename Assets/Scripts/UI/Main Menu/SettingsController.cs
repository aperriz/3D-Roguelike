using Steamworks;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SettingsController : MonoBehaviour
{
    public static SettingsController instance;
    public static Action onToggled;

    #region nonstatic fields
    public Button saveButton;
    public Button cancelButton;
    public Button saveAndExitButton;

    public Slider sfxVolumeSlider;
    public Slider musicVolumeSlider;
    public Slider mouseSensitivitySlider;

    [SerializeField] protected InputActionAsset playerControls;
    #endregion

    public static float sfxVolume = 0.5f;
    public static float musicVolume = 0.5f;
    public static float mouseSensitivity = 0.5f;

    static Dictionary<InputAction, string> actions = new();

    private static InputAction pauseAction;

    #region movement
    private static InputAction moveAction;
    private static InputAction jumpAction;
    private static InputAction sprintAction;
    #endregion

    #region interactions
    private static InputAction attackAction;
    private static InputAction interactAction;
    private static InputAction potionAction;
    private static InputAction classAbilityAction;
    private static InputAction weaponAbilityAction;
    #endregion

    #region spectator
    private static InputAction nextCamerAction;
    private static InputAction previousCameraAction;
    #endregion

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    private void Start()
    {
        StartCoroutine(AwaitInputPass());
        DontDestroyOnLoad(gameObject);
        gameObject.SetActive(false);
    }

    public static void OnSFXVolumeChanged()
    {
        AudioManager.SfxVolume = instance.sfxVolumeSlider.value;
        sfxVolume = instance.sfxVolumeSlider.value;
    }

    public static void OnMusicVolumeChanged()
    {
        AudioManager.MusicVolume = instance.musicVolumeSlider.value;
        musicVolume = instance.musicVolumeSlider.value;
    }

    public static void OnMouseSensitivityChanged()
    {
        mouseSensitivity = instance.mouseSensitivitySlider.value;
    }

    public static void SaveSettings()
    {
        Debug.Log("Saving settings...");

        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
        Debug.Log("SFX Volume: " + sfxVolume);

        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        Debug.Log("Music Volume: " + musicVolume);

        PlayerPrefs.SetFloat("MouseSensitivity", mouseSensitivity);
        Debug.Log("Mouse Sensitivity: " + mouseSensitivity);

        SaveAllBindingOverrides(instance.playerControls);
        PlayerPrefs.Save();
    }

    public static void LoadSettings()
    {
        Debug.Log("Loading settings...");

        if (PlayerPrefs.HasKey("SFXVolume"))
        {
            sfxVolume = PlayerPrefs.GetFloat("SFXVolume");
            Debug.Log("SFX Volume: " + sfxVolume);
            instance.sfxVolumeSlider.value = sfxVolume;
        }

        if (PlayerPrefs.HasKey("MusicVolume"))
        {
            musicVolume = PlayerPrefs.GetFloat("MusicVolume");
            Debug.Log("Music Volume: " + musicVolume);
            instance.musicVolumeSlider.value = musicVolume;
        }

        if (PlayerPrefs.HasKey("MouseSensitivity"))
        {
            mouseSensitivity = PlayerPrefs.GetFloat("MouseSensitivity");
            Debug.Log("Mouse Sensitivity: " + mouseSensitivity);
            instance.mouseSensitivitySlider.value = mouseSensitivity;
        }

        if (PlayerPrefs.HasKey("allRebinds"))
        {
            string rebinds = PlayerPrefs.GetString("allRebinds");
            instance.playerControls.LoadBindingOverridesFromJson(rebinds);
        }

    }

    public static void RebindAction(string actionName)
    {
        foreach (var action in actions)
        {
            if (action.Value == actionName)
            {
                action.Key.PerformInteractiveRebinding()
                    .WithControlsExcluding("<Mouse>/")
                    .WithCancelingThrough("<Keyboard>/escape")
                    .Start();
                return;
            }
        }
    }

    private static IEnumerator AwaitInputPass()
    {
        yield return new WaitUntil(() => instance.playerControls != null);

        AddAndEnableAction("Pause", ref pauseAction);
        AddAndEnableAction("Move", ref moveAction);
        AddAndEnableAction("Jump", ref jumpAction);
        AddAndEnableAction("Sprint", ref sprintAction);
        AddAndEnableAction("Attack", ref attackAction);
        AddAndEnableAction("Interact", ref interactAction);
        AddAndEnableAction("Potion", ref potionAction);
        AddAndEnableAction("Class Ability", ref classAbilityAction);
        AddAndEnableAction("Weapon Ability", ref weaponAbilityAction);
        AddAndEnableAction("Next Spectator Camera", ref nextCamerAction);
        AddAndEnableAction("Previous Spectator Camera", ref previousCameraAction);

        LoadSettings();
    }

    private static void AddAndEnableAction(string actionString, ref InputAction action)
    {
        action = instance.playerControls.FindActionMap("Player").FindAction(actionString);
        if (action == null)
        {
            Debug.LogError($"Action {actionString} not found in Player action map.");
            return;
        }
        actions.Add(action, actionString);
    }

    private static void SaveAllBindingOverrides(InputActionAsset asset)
    {
        string rebinds = asset.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString("allRebinds", rebinds);
        PlayerPrefs.Save();
    }

    public static void ToggleSettings()
    {
        instance.gameObject.SetActive(!instance.gameObject.activeSelf);
        onToggled?.Invoke();
    }
}
