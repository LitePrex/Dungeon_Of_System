using UnityEngine;

public class BillboardInteract : MonoBehaviour
{
    [Header("UI Referanslarý")]
    public GameObject pressEText;
    public GameObject taskPanel;

    private bool isPlayerNearby = false;

    void Start()
    {
        // Baþlangýçta ikisi de kapalý olsun
        pressEText.SetActive(false);
        taskPanel.SetActive(false);
    }

    void Update()
    {
        // Oyuncu yakýndaysa ve E tuþuna basarsa
        if (isPlayerNearby && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("Harika! E tuþu algýlandý.");
            // Panelin durumunu tersine çevir (açýksa kapat, kapalýysa aç)
            bool isActive = taskPanel.activeSelf;
            taskPanel.SetActive(!isActive);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Oyuncu collider alanýna girince
        if (collision.CompareTag("Player"))
        {
            isPlayerNearby = true;
            pressEText.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        // Oyuncu uzaklaþýnca
        if (collision.CompareTag("Player"))
        {
            isPlayerNearby = false;
            pressEText.SetActive(false);
            taskPanel.SetActive(false); // Uzaklaþýnca görev sayfasý da kapansýn
        }
    }
}