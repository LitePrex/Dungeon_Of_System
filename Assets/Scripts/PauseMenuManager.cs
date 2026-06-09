using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuManager : MonoBehaviour
{
    [Header("Arayüz")]
    public GameObject pauseMenuPanel;

    // Oyunun o an durup durmadýðýný takip eden deðiþken
    public static bool isGamePaused = false;

    void Update()
    {
        // Oyuncu ESC tuþuna her bastýðýnda çalýþýr
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isGamePaused)
            {
                ResumeGame(); // Zaten durmuþsa devam ettir
            }
            else
            {
                PauseGame(); // Akýyorsa durdur
            }
        }
    }

    public void PauseGame()
    {
        pauseMenuPanel.SetActive(true); // Menüyü görünür yap
        Time.timeScale = 0f; // ZAMANI DURDUR (Karakter, fizik, animasyonlar donar)
        isGamePaused = true;
    }

    // 1. DEVAM ET BUTONU
    public void ResumeGame()
    {
        pauseMenuPanel.SetActive(false); // Menüyü gizle
        Time.timeScale = 1f; // ZAMANI NORMAL AKIÞINA DÖNDÜR
        isGamePaused = false;
    }

    // 2. ANA MENÜ BUTONU
    public void LoadMainMenu()
    {
        // ÇOK ÖNEMLÝ: Sahne deðiþtirmeden önce zamaný mutlaka 1'e eþitlemeliyiz.
        // Yoksa Ana Menüye döndüðünde oyun donuk kalýr ve butonlara basamazsýn!
        Time.timeScale = 1f;
        isGamePaused = false;

        SceneManager.LoadScene(0); // 0 numaralý MainMenu sahnesini yükle
    }

    // 3. ÇIKIÞ BUTONU
    public void QuitGame()
    {
        Debug.Log("Oyundan masaüstüne çýkýlýyor...");
        Application.Quit();
    }
}