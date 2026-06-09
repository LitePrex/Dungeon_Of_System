using UnityEngine;

public class InteractIndicator : MonoBehaviour
{
    [Header("Görsel Ýþaret")]
    public GameObject pressEPrompt; // Ýçinde E yazan Canvas objemiz

    private void Start()
    {
        // Oyun ilk baþladýðýnda yazýyý gizli tut!
        if (pressEPrompt != null)
        {
            pressEPrompt.SetActive(false);
        }
    }

    // Karakter objenin alanýna (Trigger) GÝRDÝÐÝNDE
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (pressEPrompt != null)
            {
                pressEPrompt.SetActive(true); // Yazýyý GÖSTER
            }
        }
    }

    // Karakter objenin alanýndan (Trigger) ÇIKTIÐINDA
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (pressEPrompt != null)
            {
                pressEPrompt.SetActive(false); // Yazýyý GÝZLE
            }
        }
    }
}