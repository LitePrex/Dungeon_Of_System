using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement; // Sahne yüklemek için ÞART!
public class GameEndingManager : MonoBehaviour
{
    [Header("Jenerik Ayarlarý")]
    public GameObject creditsPanel;         // Siyah arka planlý panel
    public RectTransform creditsTextRect;   // Kayan yazýnýn RectTransform'u
    public float scrollSpeed = 50f;         // Yazýnýn kayma hýzý
    public GameObject leaderboardPanel; // Skor tablosunun paneli
    public TextMeshProUGUI leaderboardTextObj; // Skorlarýn yazýlacaðý TMP nesnesi
    private bool isScrolling = false;


    // Bu fonksiyonu Boss (Klinik) bulmacasý bittiðinde çaðýracaðýz
    public void StartCreditsSequence()
    {
        // 1. Oyunu bitir ve skoru kaydet
        if (LeaderboardManager.Instance != null)
        {
            LeaderboardManager.Instance.StopAndSaveTimer();
        }

        // 2. Skor Tablosunu doldur ve göster
        if (leaderboardTextObj != null && LeaderboardManager.Instance != null)
        {
            leaderboardTextObj.text = LeaderboardManager.Instance.GetLeaderboardAsText();
        }

        if (leaderboardPanel != null)
        {
            leaderboardPanel.SetActive(true); // Skor tablosunu aç
        }
        StartCoroutine(EndingRoutine());
    }
    //  ANA MENÜYE DÖN
    public void ReturnToMainMenu()
    {
        // Zamaný normale döndür (eðer ESC menüsü vb. yüzünden durmuþsa)
        Time.timeScale = 1f;

        // Mevcut sahneyi baþtan yükleyerek tüm oyunu ve menüyü sýfýrla!
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    IEnumerator EndingRoutine()
    {
        // 1. Ekraný siyaha çeviren paneli aç
        creditsPanel.SetActive(true);

        // Yarým saniye bekle (dramatik etki)
        yield return new WaitForSeconds(0.5f);

        // 2. Yazýlarýn kayma iþlemini baþlat
        isScrolling = true;
    }

    void Update()
    {
        // isScrolling true olduðu sürece yazýyý yukarý doðru (Y ekseninde) hareket ettir
        if (isScrolling && creditsTextRect != null)
        {
            creditsTextRect.anchoredPosition += Vector2.up * scrollSpeed * Time.deltaTime;

            // Yazý çok yukarý çýkarsa (örneðin Y deðeri 2000'i geçerse) oyunu tamamen durdurabilirsin
            if (creditsTextRect.anchoredPosition.y > 2000f)
            {
                isScrolling = false;
                Debug.Log("OYUN TAMAMEN BÝTTÝ!");
                // Ýstersen burada Application.Quit(); ile oyunu kapatabilir 
                // veya ana menüye dönmek için SceneManager.LoadScene(0); kullanabilirsin.
            }
        }
    }
}