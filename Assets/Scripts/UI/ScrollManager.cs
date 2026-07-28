using TMPro;
using UnityEngine;

public class ScrollManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scrollText;
    [SerializeField] private string[] scrollMessages;
    [SerializeField] private GameObject scrollCanvas;
    [SerializeField] private GameObject logCanvas;

    void Start()
    {
        if (scrollCanvas != null)
        {
            scrollCanvas.SetActive(false);
        }
    }

    void Update()
    {
        if (scrollCanvas != null && scrollCanvas.activeSelf && Input.GetMouseButtonDown(0))
        {
            scrollCanvas.SetActive(false);
            logCanvas.SetActive(true);
        }
    }

    public void GenerateText()
    {
        string randomMessage = scrollMessages[Random.Range(0, scrollMessages.Length)];

        if (scrollText != null)
        {
            scrollText.text = randomMessage;
        }
        scrollCanvas.SetActive(true);
    }
}
