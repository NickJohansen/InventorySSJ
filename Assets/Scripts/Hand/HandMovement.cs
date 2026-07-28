using System.Collections;
using TMPro;
using UnityEngine;

public class HandMovement : MonoBehaviour
{
    [SerializeField] private Transform armPoint;              
    [SerializeField] private LineRenderer lineRenderer;         
    [SerializeField] private float maxStretchDistance = 3f;     
    [SerializeField] private float followSpeed = 25f;           
    [SerializeField] private string attachTag = "item";         
    [SerializeField] private float attachFollowSpeed = 50f;

    private Camera mainCamera;
    private bool isDragging;
    private Rigidbody2D rb2d;
    private GameManager gameManager;

    // Attaching
    private Transform attachedItem;
    private Rigidbody2D attachedRb;
    private Transform attachedOriginalParent;
    private RigidbodyType2D attachedOriginalBodyType;
    private float attachedOriginalGravity;
    private bool hadAttachedRb;

    [SerializeField] private bool currentlyAttached = false;

    void Start()
    {
        mainCamera = Camera.main;
        if (mainCamera == null)
            Debug.LogWarning($"{name}: No Camera.main found, mouse world conversion may fail.");

        if (armPoint == null)
            armPoint = transform; // default anchor to self if none provided

        rb2d = GetComponent<Rigidbody2D>();

        // Make the body kinematic and disable gravity so it stays put when not dragging
        if (rb2d != null)
        {
            rb2d.bodyType = RigidbodyType2D.Kinematic;
            rb2d.gravityScale = 0f;
            rb2d.linearVelocity = Vector2.zero;
            rb2d.angularVelocity = 0f;
        }

        if (lineRenderer != null)
        {
            lineRenderer.positionCount = 2;
            UpdateLine();
        }

        // Find the active GameManager
        gameManager = FindObjectOfType<GameManager>();
        if (gameManager == null)
            Debug.LogWarning($"{name}: No GameManager found in scene.");

        gameManager.TurnOffButtons();
    }

    void Update()
    {
        HandleInput();
        UpdateLine();
        UpdateAttachedItem();
    }

    private void HandleInput()
    {
        // LEFT CLICK
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 world = GetMouseWorld2D();
            Collider2D hit = Physics2D.OverlapPoint(world);
            if (hit != null && (hit.transform == transform || hit.transform.IsChildOf(transform)))
            {
                isDragging = true;
                ChangeGameState(GameState.Grab);
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;

            if (rb2d != null)
            {
                rb2d.linearVelocity = Vector2.zero;
                rb2d.angularVelocity = 0f;
            }
        }

        if (isDragging)
        {
            Vector2 mousePos = GetMouseWorld2D();
            Vector2 anchorPos = (armPoint != null) ? (Vector2)armPoint.position : Vector2.zero;

            Vector2 dir = mousePos - anchorPos;
            float distance = dir.magnitude;
            Vector2 clamped = (distance > maxStretchDistance) ? anchorPos + dir.normalized * maxStretchDistance : mousePos;

            MoveTowards(clamped);
        }

        // RIGHT CLICK
        if (Input.GetMouseButtonDown(1))
        {
            if (attachedItem == null)
                TryAttachItemUnderMouse();
        }

        if (Input.GetMouseButtonUp(1))
        {
            if (attachedItem != null)
                DetachAttachedItem();
        }
    }

    private void TryAttachItemUnderMouse()
    {
        Vector2 world = GetMouseWorld2D();
        Collider2D hit = Physics2D.OverlapPoint(world);
        if (hit == null) return;

        if (hit.CompareTag(attachTag))
        {
            AttachItem(hit.transform);
            ChangeGameState(GameState.Throw);
            Debug.Log($"{name}: Attached '{hit.name}'");
        }
    }

    private void AttachItem(Transform item)
    {
        if (item == null) return;

        attachedItem = item;
        attachedOriginalParent = item.parent;

        attachedRb = item.GetComponent<Rigidbody2D>();
        hadAttachedRb = attachedRb != null;
        if (attachedRb != null)
        {
            attachedOriginalBodyType = attachedRb.bodyType;
            attachedOriginalGravity = attachedRb.gravityScale;

            attachedRb.bodyType = RigidbodyType2D.Kinematic;
            attachedRb.gravityScale = 0f;
            attachedRb.linearVelocity = Vector2.zero;
            attachedRb.angularVelocity = 0f;
        }

        item.SetParent(null);

        currentlyAttached = true;

        gameManager.itemDescription.text = "Description:\n"+item.GetComponent<Item>().description;
        gameManager.itemName.text = "Name: "+item.GetComponent<Item>().ItemName;
        gameManager.itemNameCost.text = "Value:"+item.GetComponent<Item>().cost.ToString()+" Gold";
        gameManager.ItemCanvas.SetActive(true);

        StartCoroutine(DoneWithGrab());
    }

    private void DetachAttachedItem()
    {
        if (attachedItem == null) return;

        if (hadAttachedRb && attachedRb != null)
        {
            attachedRb.bodyType = attachedOriginalBodyType;
            attachedRb.gravityScale = attachedOriginalGravity;
            attachedRb.linearVelocity = Vector2.zero;
            attachedRb.angularVelocity = 0f;
        }

        // restore parent
        attachedItem.SetParent(attachedOriginalParent);

        Debug.Log($"{name}: Detached '{attachedItem.GetComponent<Item>().ItemName}'");
        attachedItem = null;
        attachedRb = null;
        attachedOriginalParent = null;
        hadAttachedRb = false;

        currentlyAttached = false;
        gameManager.ItemCanvas.SetActive(false);
        StopCoroutine(DoneWithGrab());
    }

    private void UpdateAttachedItem()
    {
        if (attachedItem == null) return;

        Vector2 target = transform.position;
        if (attachedRb != null)
        {
            Vector2 newPos = Vector2.Lerp(attachedRb.position, target, Mathf.Clamp01(Time.deltaTime * attachFollowSpeed));
            attachedRb.MovePosition(newPos);
        }
        else
        {
            attachedItem.position = Vector2.Lerp(attachedItem.position, (Vector3)target, Mathf.Clamp01(Time.deltaTime * attachFollowSpeed));
        }
    }

    private void MoveTowards(Vector2 target)
    {
        if (rb2d != null)
        {
            Vector2 newPos = Vector2.Lerp(rb2d.position, target, Mathf.Clamp01(Time.deltaTime * followSpeed));
            rb2d.MovePosition(newPos);
        }
        else
        {
            transform.position = Vector2.Lerp(transform.position, target, Mathf.Clamp01(Time.deltaTime * followSpeed));
        }
    }

    private Vector2 GetMouseWorld2D()
    {
        if (mainCamera == null)
            return Vector2.zero;

        Vector3 screen = Input.mousePosition;
        screen.z = Mathf.Abs(mainCamera.transform.position.z - transform.position.z);
        Vector3 world = mainCamera.ScreenToWorldPoint(screen);
        return world;
    }

    private void UpdateLine()
    {
        if (lineRenderer == null || armPoint == null)
            return;

        lineRenderer.SetPosition(0, armPoint.position);
        lineRenderer.SetPosition(1, transform.position);
    }

    private void ChangeGameState(GameState newState)
    {
        if (gameManager != null)
        {
            gameManager.SetGameState(newState);
        }
    }

    public bool IsCurrentlyAttached()
    {
        return currentlyAttached;
    }

    void OnDrawGizmosSelected()
    {
        if (armPoint == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(armPoint.position, maxStretchDistance);
    }

    private IEnumerator DoneWithGrab()
    {
        yield return new WaitForSeconds(2f);
        if (currentlyAttached)
        {
            switch (attachedItem.GetComponent<Item>().ItemName)
            {
                case "HealthPotion":
                    gameManager.currentItemUse = ItemUse.HealthPotion;
                    break;
                case "PoisonPotion":
                    gameManager.currentItemUse = ItemUse.PoisonPotion;
                    break;
                case "Rock":
                    gameManager.currentItemUse = ItemUse.Rock;
                    break;
                case "Scroll":
                    gameManager.currentItemUse = ItemUse.Scroll;
                    break;
            }

            if (attachedRb != null)
            {
                attachedRb.bodyType = attachedOriginalBodyType;
                attachedRb.gravityScale = attachedOriginalGravity;
                attachedRb.isKinematic = false;
                attachedRb.linearVelocity = Vector2.zero;
                attachedRb.angularVelocity = 0f;
            }

            // Reset attachment tracking
            attachedItem = null;
            attachedRb = null;
            currentlyAttached = false;

            gameManager.TurnOnButtons();
            gameManager.DestroyBag();
        }
    }
}
