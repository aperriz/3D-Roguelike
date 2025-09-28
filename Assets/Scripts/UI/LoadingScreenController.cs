using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadingScreenController : MonoBehaviour
{
    public List<Sprite> possibleBackgrounds = new();
    public List<string> possibleTooltips = new();

    [SerializeField] private Image image;
    [SerializeField] private TMP_Text tooltipText;

    public static LoadingScreenController Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        if (possibleBackgrounds.Count == 0)
        {
            Debug.LogError("No backgrounds set in LoadingScene");
            return;
        }

        if (possibleTooltips.Count == 0)
        {
            Debug.LogError("No tooltips set in LoadingScene");
            return;
        }

        Debug.Log("Loading scene started, setting random background and tooltip text");

        image.sprite = possibleBackgrounds[Random.Range(0, possibleBackgrounds.Count)];
        tooltipText.text = possibleTooltips[Random.Range(0, possibleTooltips.Count)];

    }

    private void OnDisable()
    {
        image.sprite = null;
        tooltipText.text = "";

        Debug.Log("Loading scene ended, resetting background and tooltip text");
    }
}
