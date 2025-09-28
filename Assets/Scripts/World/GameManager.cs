using Mirror;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int level = 1;
    public ObservableValue<int> playersWhoHaveCharacter = 0;
    public LevelManager levelManager;
    public InputActionAsset inputActions;
    public GameObject levelManagerPrefab;

    public void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        playersWhoHaveCharacter.OnValueChanged += CheckPlayersReady;
        
    }

    public GameObject GetLevelManager()
    {
        var lm = Instantiate(levelManagerPrefab, Vector3.zero, Quaternion.identity);
        levelManager = lm.GetComponent<LevelManager>();
        if (levelManager == null)
        {
            Debug.LogError("LevelManager component not found on the prefab.");
            return null;
        }
        return lm;
    }

    private void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (level > 1)
        {
            GameObject spawnRoom = GameObject.FindGameObjectWithTag("SpawnRoom");
            if (spawnRoom != null)
            {
                RoomBehaviour roomBehaviour = spawnRoom.GetComponent<RoomBehaviour>();
                if (roomBehaviour != null)
                {
                    roomBehaviour.OpenDoors();
                }
                else
                {
                    Debug.LogError("RoomBehaviour component not found on SpawnRoom.");
                }
            }
        }
    }

    private void CheckPlayersReady(int oldValue, int newValue)
    {
        Debug.Log($"Checking players ready: {newValue} / {NetworkServer.connections.Count}");
        if (newValue == NetworkServer.connections.Count)
        {
            GameObject spawnRoom = GameObject.FindGameObjectWithTag("SpawnRoom");
            if (spawnRoom != null)
            {
                RoomBehaviour roomBehaviour = spawnRoom.GetComponent<RoomBehaviour>();
                if (roomBehaviour != null)
                {
                    roomBehaviour.OpenDoors();
                }
                else
                {
                    Debug.LogError("RoomBehaviour component not found on SpawnRoom.");
                }
            }
            else
            {
                Debug.LogError("SpawnRoom not found in the scene.");
            }
        }
    }

    public string GetBinding(string actionName)
    {
        if (inputActions == null)
        {
            Debug.LogError("InputActions is not assigned.");
            return string.Empty;
        }

        if (string.IsNullOrEmpty(actionName))
        {
            Debug.LogError("Action name is null or empty.");
            return string.Empty;
        }

        if (inputActions.FindAction(actionName) == null)
        {
            Debug.LogError($"Action '{actionName}' not found in InputActions.");
            return string.Empty;
        }

        var action = inputActions.FindAction(actionName);
        if(action == null)
        {
            Debug.LogError($"Action '{actionName}' not found.");
            return string.Empty;
        }

        if(action.bindings.Count == 0)
        {
            Debug.LogError($"Action '{actionName}' has no bindings.");
            return string.Empty;
        }

        if (action.bindings[0].isComposite)
        {
            Debug.LogError($"Action '{actionName}' is a composite action.");
            return string.Empty;
        }

        if (action.bindings[0].isPartOfComposite)
        {
            Debug.LogError($"Action '{actionName}' is part of a composite action.");
            return string.Empty;
        }

        var binding = action.bindings[0];
        return InputControlPath.ToHumanReadableString(binding.path, InputControlPath.HumanReadableStringOptions.OmitDevice);
    }
}

public struct ObservableValue<T> : IEquatable<T>
{
    public Action<T, T> OnValueChanged;
    private T value;
    public T Value
    {
        get => value;
        set
        {
            OnValueChanged?.Invoke(this.value, value);
            this.value = value;
        }
    }

    public ObservableValue(T value)
    {
        this.value = value;
        OnValueChanged = null;
    }

    public void SetValue(T newValue)
    {
        Value = newValue;
    }

    public bool Equals(T other)
    {
        return value.Equals(other);
    }

    public static implicit operator T(ObservableValue<T> observableValue)
    {
        return observableValue.value;
    }

    public static implicit operator ObservableValue<T>(T value)
    {
        ObservableValue<T> observableValue = new ObservableValue<T>(value);
        observableValue.SetValue(value);
        return observableValue;
    }


    public static bool operator ==(ObservableValue<T> left, ObservableValue<T> right)
    {
        return left.Value.Equals(right.value);
    }

    public static bool operator !=(ObservableValue<T> left, ObservableValue<T> right)
    {
        return !left.Value.Equals(right.value);
    }

    public static bool operator ==(ObservableValue<T> left, T right)
    {
        return left.Value.Equals(right);
    }
    public static bool operator !=(ObservableValue<T> left, T right)
    {
        return !left.Value.Equals(right);
    }

    public static bool operator ==(T left, ObservableValue<T> right)
    {
        return right.Value.Equals(left);
    }
    public static bool operator !=(T left, ObservableValue<T> right)
    {
        return !right.Value.Equals(left);
    }

    public static bool operator ==(ObservableValue<T> left, object right)
    {
        if (right is ObservableValue<T> observableValue)
        {
            return left.Value.Equals(observableValue.value);
        }
        return false;
    }

    public static bool operator !=(ObservableValue<T> left, object right)
    {
        if (right is ObservableValue<T> observableValue)
        {
            return !left.Value.Equals(observableValue.value);
        }
        return true;
    }
}
