using UnityEngine;

public class KeyCollect : MonoBehaviour
{
    public GameObject keyInInventory;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            keyInInventory.SetActive(true);
            gameObject.SetActive(false);
        }
    }
}
