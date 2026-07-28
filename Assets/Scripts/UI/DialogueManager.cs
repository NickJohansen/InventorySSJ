using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Device;
using System.Collections;
using TMPro;
using UnityEngine.InputSystem;
using System;
using DG.Tweening;

public class DialogueManager : MonoBehaviour
{

    [SerializeField] GameObject dialogueCanvas;
    [SerializeField] GameObject battleCanvas;
    [SerializeField] GameObject grayBackground;
    [SerializeField] GameObject playerImg;
    [SerializeField] GameObject playerUI;
    [SerializeField] TextMeshProUGUI playerName;
    [SerializeField] TextMeshProUGUI playerDialogue;
    [SerializeField] GameObject npcImg;
    [SerializeField] GameObject npcUI;
    [SerializeField] TextMeshProUGUI npcName;
    [SerializeField] TextMeshProUGUI npcDialogue;

    [SerializeField] GameObject[] ImagesToTurnOff;

    private GameManager gameManager;

    [SerializeField] string playerDialogueName = "PND";

    [SerializeField] private string[] nameOfTalker;
    [SerializeField] private string[] wordsOfTalker;

    BoxCollider2D boxCollider;

    public string[] NameOfTalker { get => nameOfTalker; set => nameOfTalker = value; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boxCollider= GetComponent<BoxCollider2D>();
        gameManager = FindObjectOfType<GameManager>();
        if (gameManager == null)
            Debug.LogWarning($"{name}: No GameManager found in scene.");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void DialogueStart()
    {
        battleCanvas.SetActive(false);
        StartCoroutine("DialogueCoroutine");
    }

    public void DialogueEnd()
    {
        StopCoroutine("DialogueCoroutine");
        dialogueCanvas.SetActive(false);
        playerImg.SetActive(false);
        npcImg.SetActive(false);
        playerName.text = "";
        npcName.text = "";
        playerDialogue.text = "";
        npcDialogue.text = "";
    }
    private IEnumerator DialogueCoroutine()
    {
        dialogueCanvas.SetActive(true);
        playerImg.SetActive(true);
        npcImg.SetActive(true);
        playerName.text = "";
        npcName.text = "";

        for (int i = 0; i < ImagesToTurnOff.Length; i++)
        {
            ImagesToTurnOff[i].SetActive(false);
        }

        for (int i = 0; i < wordsOfTalker.Length; i++)
        {
            if (nameOfTalker[i] == playerDialogueName)
            {
                npcName.text = "";
                npcDialogue.text = "";
                npcUI.SetActive(false);
                playerImg.SetActive(true);
                playerUI.SetActive(true);
                playerName.text = nameOfTalker[i].ToString();
                playerDialogue.text = wordsOfTalker[i].ToString();
            }
            else
            {
                playerName.text = "";
                playerDialogue.text = "";
                playerUI.SetActive(false);
                npcImg.SetActive(true);
                npcUI.SetActive(true);
                npcName.text = nameOfTalker[i].ToString();
                npcDialogue.text = wordsOfTalker[i].ToString();
            }
            yield return null;
            while (!Input.GetMouseButtonDown(0)) yield return null;
        }
        playerImg.SetActive(false);
        playerUI.SetActive(false);
        npcImg.SetActive(false);
        npcUI.SetActive(false);

        gameManager.currentDialogueIndex++;
        playerName.text = "";
        playerDialogue.text = "";
        npcName.text = "";
        npcDialogue.text = "";

        dialogueCanvas.SetActive(false);
        battleCanvas.SetActive(true);
    }
}
