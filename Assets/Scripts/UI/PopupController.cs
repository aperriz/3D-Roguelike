using TMPro;
using UnityEngine;

public class PopupController : MonoBehaviour
{
    [SerializeField] private TMP_Text leadText;
    [SerializeField] private TMP_Text postText;
    [SerializeField] private TMP_Text buttonText;

    public void SetLeadText(string newValue)
    {
        leadText.text = newValue;
    }

    public void SetPostText(string newValue)
    {
        postText.text = newValue;
    }

    public void SetButtonText(string newValue)
    {
        buttonText.text = newValue;
    }

    public string GetLeadText()
    {
        return leadText.text;
    }

    public string GetPostText()
    {
        return postText.text;
    }

    public string GetButtonText()
    {
        return buttonText.text;
    }

}
