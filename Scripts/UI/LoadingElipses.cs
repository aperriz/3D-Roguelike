using System.Collections;
using TMPro;
using UnityEngine;

public class LoadingElipses : MonoBehaviour
{
    int _numDots = 0;
    
    const int MAX_DOTS = 5;

    int numDots
    {
        get => _numDots;
        set
        {
            if (text)
            {
                _numDots = value;
                text.text = new string('.', _numDots);
            }
            else
            {
                text = GetComponent<TMP_Text>();
                _numDots = 1;
                text.text = new string('.', _numDots);
            }
        }
    }

    TMP_Text text;

    void Start()
    {
        
    }

    private void OnEnable()
    {
        numDots = 1;

        StartCoroutine(UpdateDots());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    /// <summary>
    /// Updates the number of dots in the loading text every 0.5 seconds
    /// </summary>
    /// <returns></returns>
    IEnumerator UpdateDots()
    {
        switch (numDots)
        {

            default:
                numDots++;
                break;
            case MAX_DOTS:
                numDots = 1;
                break;
        }

        yield return new WaitForSeconds(0.5f);
        StartCoroutine(UpdateDots());
    }
}
