using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine;

public enum GameState
{
    Grab,
    Throw,
    Dialogue
}

public enum ItemUse
{
    None,
    HealthPotion,
    PoisonPotion,
    Rock,
    Scroll
}

public class GameManager : MonoBehaviour
{
    [SerializeField] private List<DialogueManager> dialogueManagers = new List<DialogueManager>();
    [SerializeField] public int currentDialogueIndex = 0;
    [SerializeField] private Coroutine currentDialogueCoroutine;

    public GameState currentGameState = GameState.Grab;
    public ItemUse currentItemUse = ItemUse.None;

    [SerializeField] private GameObject bagPrefab;
    [SerializeField] private GameObject currentBag;
    [SerializeField] Vector2 spawnPosition = new Vector2(0, 0);

    [SerializeField] private GameObject bagButton;

    [SerializeField] HealthManager playerHealthManager;
    [SerializeField] HealthManager enemyHealthManager;

    [SerializeField] public GameObject ItemCanvas;
    [SerializeField] public TextMeshProUGUI itemName;
    [SerializeField] public TextMeshProUGUI itemDescription;
    [SerializeField] public TextMeshProUGUI itemNameCost;

    [SerializeField] private ScrollManager scrollManager;
    [SerializeField] private GameObject gameLog;
    [SerializeField] private TextMeshProUGUI bagLogText;

    [SerializeField] private GameObject battleOverCanvas;
    [SerializeField] private TextMeshProUGUI battleOverText;

    [SerializeField] private int loadLevelID;


    private void Start()
    {
        StartNextDialogue();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.D))
        {
            StartNextDialogue();
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            DestroyBag();
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            CreateBag();
        }

        if(currentItemUse != ItemUse.None)
        {
            bagLogText.text = "Battle Log: \n";
            ItemCanvas.SetActive(false);
            if (currentItemUse == ItemUse.HealthPotion)
            {
                bagLogText.text += "Health Potion(+20 HP)\n";
                playerHealthManager.AddHealth(20);
                Debug.Log("Health Potion Used");
            }
            else if (currentItemUse == ItemUse.PoisonPotion)
            {
                bagLogText.text += "Ivy Attacked Enemy(-20 HP)\n";
                enemyHealthManager.RemoveHealth(20);
                Debug.Log("Poison Potion Used");
            }
            else if (currentItemUse == ItemUse.Rock)
            {
                bagLogText.text += "Ivy Attacked Enemy(-10 HP)\n";
                enemyHealthManager.RemoveHealth(10);
                Debug.Log("Rock Used");
            }
            else if (currentItemUse == ItemUse.Scroll)
            {
                bagLogText.text += "Learned How To Read!\n";
                scrollManager.GenerateText();
                Debug.Log("Scroll Used");
            }

            if(enemyHealthManager.GetCurrentHealth() <= 0)
            {
                Debug.Log("Enemy is dead");
                battleOverText.text = "Battle Results:\nYou Win!\nPress Z to Continue";
                StartNextDialogue();
                battleOverCanvas.SetActive(true);
            }
            else
            {
                Debug.Log("EnemyDoesDamage)");

                bagLogText.text += "Enemy Does Damage(-30 HP)\n";
                playerHealthManager.RemoveHealth(30);
                if (playerHealthManager.GetCurrentHealth() <= 0)
                {
                    battleOverCanvas.SetActive(true);
                    battleOverText.text = "Battle Results:\nIvy has Perished!\n Press Z to Try Again";
                    Debug.Log("Player is dead");
                }
            }
            if(currentItemUse != ItemUse.Scroll)
            {
                gameLog.SetActive(true);
            }
            currentItemUse = ItemUse.None;

        }

        if(enemyHealthManager.GetCurrentHealth() == 0 && Input.GetKeyDown(KeyCode.Z))
        {
            PlayGame();
        }
        else if(playerHealthManager.GetCurrentHealth() == 0 && Input.GetKeyDown(KeyCode.Z))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void CreateBag()
    {
        currentBag = Instantiate(bagPrefab, spawnPosition, Quaternion.identity);
    }

    public void DestroyBag()
    {
        if (currentBag != null)
        {
            Destroy(currentBag);
        }
    }

    public void TurnOffButtons()
    {
        gameLog.SetActive(false);
        bagButton.SetActive(false);
    }

    public void TurnOnButtons()
    {
        bagButton.SetActive(true);
    }
    public void StartNextDialogue()
    {
        if (dialogueManagers.Count == 0)
        {
            return;
        }

        if (currentDialogueCoroutine != null)
        {
            StopCoroutine(currentDialogueCoroutine);
            if (dialogueManagers[currentDialogueIndex] != null)
            {
                dialogueManagers[currentDialogueIndex].DialogueEnd();
            }
        }

        if (currentDialogueIndex >= dialogueManagers.Count)
        {
            currentDialogueIndex = 0;
        }

        if (dialogueManagers[currentDialogueIndex] != null)
        {
            dialogueManagers[currentDialogueIndex].DialogueStart();
            currentDialogueCoroutine = StartCoroutine(WaitForDialogueToComplete());
        }
        else if (currentDialogueCoroutine == null && currentDialogueIndex > 0)
        {
            
            if (currentDialogueIndex >= dialogueManagers.Count)
            {
                currentDialogueIndex = 0;
            }
        }
    }

    private IEnumerator WaitForDialogueToComplete()
    {
        yield return new WaitForSeconds(0.1f);
        currentDialogueCoroutine = null;
    }

    public void AddDialogueManager(DialogueManager manager)
    {
        if (manager != null && !dialogueManagers.Contains(manager))
        {
            dialogueManagers.Add(manager);
        }
    }

    public void ClearDialogueManagers()
    {
        dialogueManagers.Clear();
        currentDialogueIndex = 0;
    }

    public void SetGameState(GameState newState)
    {
        currentGameState = newState;
    }

    public GameState GetGameState()
    {
        return currentGameState;
    }

    public void PlayGame()
    {
        StartCoroutine("LoadSceneAsync");
    }

    IEnumerator LoadSceneAsync()
    {
        yield return new WaitForSeconds(0.5f);

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(loadLevelID);

        // Wait until the asynchronous scene fully loads
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
    }
}
