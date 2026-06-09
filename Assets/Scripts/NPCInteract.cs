using UnityEngine;

public class NPCInteract : MonoBehaviour
{
    // Oyuncunun NPC'nin yanýna gelip gelmediðini tutan deðiþken
    private bool isPlayerInRange = false;

    void Update()
    {
        // Eðer oyuncu alandaysa VE 'E' tuþuna basýlýrsa
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Konus();
        }
    }

    // E'ye basýldýðýnda çalýþacak olay
    void Konus()
    {
        // Þimdilik sadece konsola yazý yazdýrýyoruz, ileride buraya bir diyalog ekraný açma kodu ekleyebilirsin
        Debug.Log("NPC ile konuþuluyor! Görevler yükleniyor...");
    }

    // Oyuncu Circle Collider (Is Trigger) alanýna GÝRDÝÐÝNDE çalýþýr
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Alana giren objenin etiketi "Player" ise
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = true;
            Debug.Log("Oyuncu yaklaþtý. Konuþmak için E'ye bas.");
        }
    }

    // Oyuncu Circle Collider alanýndan ÇIKTIÐINDA çalýþýr
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = false;
            Debug.Log("Oyuncu uzaklaþtý.");
        }
    }
}