using System.Collections;
using TMPro;
using UnityEngine;

public class LoadingElipses : MonoBehaviour
{
    int _numDots = 0;
    
    const int MAX_DOTS = 3;

    int numDots
    {
        get => _numDots;
        set
        {
            if (text)
            {
                _numDots = value;
                text.text = "Loading" + new string('.', _numDots);
            }
            else
            {
                text = GetComponent<TMP_Text>();
                _numDots = 1;
                text.text = "Loading" + new string('.', _numDots);
            }
        }
    }

    TMP_Text text;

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

        yield return new WaitForSecondsRealtime(0.5f);
        StartCoroutine(UpdateDots());
    }
}
