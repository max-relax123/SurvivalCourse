using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class BoxCollector : MonoBehaviour
{
    [Header("Настройки сбора")]
    [SerializeField] private string boxTag = "Box";
    [SerializeField] private int maxCapacity = 10;
    [SerializeField] private float pickupRadius = 2f;

    [Header("Управление")]
    [SerializeField] private Key pickupSingleKey = Key.F;
    [SerializeField] private Key pickupAllKey = Key.R;
    [SerializeField] private Key dropKey = Key.E;
    [SerializeField] private Key placeBelowKey = Key.Q;

    [Header("Настройки размещения")]
    [SerializeField] private Vector2 dropOffset = new Vector2(1.5f, 0f);
    [SerializeField] private float placeBelowMargin = 0.05f;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI counterText;

    private Stack<GameObject> inventory = new Stack<GameObject>();
    private SpriteRenderer spriteRenderer;
    private Collider2D playerCollider;

    public int BoxCount => inventory.Count;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        playerCollider = GetComponent<Collider2D>();
    }

    private void Start()
    {
        UpdateUI();
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current[pickupSingleKey].wasPressedThisFrame)
        {
            CollectNearestBox();
        }

        if (Keyboard.current[pickupAllKey].wasPressedThisFrame)
        {
            CollectAllBoxesInRadius();
        }

        if (Keyboard.current[dropKey].wasPressedThisFrame)
        {
            DropLastBox();
        }

        if (Keyboard.current[placeBelowKey].wasPressedThisFrame)
        {
            TryPlaceBoxBelow();
        }
    }

    private void TryPlaceBoxBelow()
    {
        if (inventory.Count == 0 || playerCollider == null)
        {
            return;
        }

        GameObject boxToPlace = inventory.Peek();
        Vector2 boxSize = GetBoxSize(boxToPlace);

        float playerBottomY = playerCollider.bounds.min.y;
        float spawnY = playerBottomY - (boxSize.y / 2f) - placeBelowMargin;
        Vector2 spawnPosition = new Vector2(playerCollider.bounds.center.x, spawnY);

        // Проверяем все коллайдеры в зоне будущего спавна бокса
        Collider2D[] hits = Physics2D.OverlapBoxAll(spawnPosition, boxSize * 0.95f, 0f);

        foreach (Collider2D hit in hits)
        {
            // Игнорируем триггеры и коллайдеры самого игрока
            if (hit.isTrigger || hit.transform.IsChildOf(transform) || hit.gameObject == gameObject)
            {
                continue;
            }

            // Если под ногами есть любой твердый объект (пол, стена, другой бокс), места не хватает
            return;
        }

        inventory.Pop();
        boxToPlace.transform.position = new Vector3(spawnPosition.x, spawnPosition.y, 0f);
        boxToPlace.SetActive(true);
        UpdateUI();
    }

    private Vector2 GetBoxSize(GameObject box)
    {
        Collider2D boxCollider = box.GetComponent<Collider2D>();
        if (boxCollider != null)
        {
            return boxCollider.bounds.size;
        }
        return Vector2.one;
    }

    private void CollectNearestBox()
    {
        if (maxCapacity > 0 && inventory.Count >= maxCapacity)
        {
            return;
        }

        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, pickupRadius);
        GameObject nearestBox = null;
        float minDistance = float.MaxValue;

        foreach (Collider2D col in colliders)
        {
            if (col.CompareTag(boxTag) && col.gameObject.activeInHierarchy)
            {
                float distance = Vector2.Distance(transform.position, col.transform.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearestBox = col.gameObject;
                }
            }
        }

        if (nearestBox != null)
        {
            TryCollectBox(nearestBox);
        }
    }

    private void CollectAllBoxesInRadius()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, pickupRadius);

        foreach (Collider2D col in colliders)
        {
            if (maxCapacity > 0 && inventory.Count >= maxCapacity)
            {
                break;
            }

            if (col.CompareTag(boxTag) && col.gameObject.activeInHierarchy)
            {
                TryCollectBox(col.gameObject);
            }
        }
    }

    private void TryCollectBox(GameObject boxObject)
    {
        if (maxCapacity > 0 && inventory.Count >= maxCapacity)
        {
            return;
        }

        boxObject.SetActive(false);
        inventory.Push(boxObject);
        UpdateUI();
    }

    private void DropLastBox()
    {
        if (inventory.Count == 0)
        {
            return;
        }

        GameObject boxToDrop = inventory.Pop();
        float direction = GetFacingDirection();
        Vector3 spawnPosition = transform.position + new Vector3(dropOffset.x * direction, dropOffset.y, 0f);

        boxToDrop.transform.position = spawnPosition;
        boxToDrop.SetActive(true);
        UpdateUI();
    }

    private float GetFacingDirection()
    {
        if (spriteRenderer != null && spriteRenderer.flipX)
        {
            return -1f;
        }

        if (transform.localScale.x < 0f || transform.right.x < 0f)
        {
            return -1f;
        }

        return 1f;
    }

    private void UpdateUI()
    {
        if (counterText != null)
        {
            counterText.text = $"Собрано: {inventory.Count}";
        }
    }
}
