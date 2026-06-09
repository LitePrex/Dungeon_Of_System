using UnityEngine;

public class DoorTeleport : MonoBehaviour
{
    [Header("Gidilecek Yer ve Görev Yöneticisi")]
    public Transform destinationPoint; // Karakterin ýþýnlanacaðý hedef nokta
    public TaskManager taskManager; // Bütün görevler bitti mi diye soracaðýmýz yönetici

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Eðer kapýya çarpan þey oyuncuysa
        if (collision.CompareTag("Player"))
        {
            // Görevler bitti mi diye kontrol et
            if (taskManager.AreAllTasksCompleted())
            {
                // Bitiyse: Oyuncunun pozisyonunu hedef noktanýn pozisyonuna eþitle! (Iþýnlanma aný)
                collision.transform.position = destinationPoint.position;
            }
            else
            {
                // Bitmediyse: Konsola veya ekrana uyarý ver
                Debug.Log("Sistemi tamamen onarmadan bu odadan ayrýlamazsýn!");
                // (Ýleride buraya ekranda çýkacak bir UI uyarýsý da baðlayabilirsin)
            }
        }
    }
}