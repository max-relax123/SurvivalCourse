using UnityEngine;

public class ExitDoor : MonoBehaviour
{
    public GameObject keyInInventory;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (keyInInventory.activeSelf == true)
            {
                Debug.Log("Дверь открыта!");
                gameObject.SetActive(false);
            }
            else
            {
                Debug.Log("Нужен ключ!");
            }
        }
    }
}
