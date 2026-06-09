using UnityEngine;
using UnityEngine.SceneManagement; // Sahneler arasý geçiþ için þart
using UnityEngine.UI; // Slider ve Button kullanmak için þart
using TMPro;
public class MainMenuManager : MonoBehaviour
{
    [Header("Paneller")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public TMP_InputField studentNumberInput; // Inspector'dan yerleþtireceðiz
    public GameObject warningText;            // Numara girilmediyse çýkacak uyarý metni

    [Header("Ses Ayarý")]
    public Slider volumeSlider;

    private void Start()
    {
        // Oyun açýldýðýnda Slider'ýn baþlangýç deðerini sistem sesine eþitle
        if (volumeSlider != null)
        {
            volumeSlider.value = AudioListener.volume;
            // Slider her deðiþtiðinde sesi güncelle
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }
    }

    // 1. OYUNA BAÞLA BUTONU
    public void PlayGame()
    {
        // Güvenlik Kontrolü: Giriþ alaný boþ mu veya çok mu kýsa?
        if (studentNumberInput != null && string.IsNullOrEmpty(studentNumberInput.text))
        {
            if (warningText != null) warningText.SetActive(true);
            Debug.LogWarning("Lütfen bir öðrenci numarasý giriniz!");
            return;
        }

        // Zamanlayýcýyý öðrenci numarasýyla baþlat
        if (LeaderboardManager.Instance != null)
        {
            LeaderboardManager.Instance.StartTimer(studentNumberInput.text);
        }

        SceneManager.LoadScene(1); // Oyun sahnesine geç
    }

    // 2. AYARLAR BUTONU
    public void OpenSettings()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    // 3. GERÝ BUTONU
    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    // 4. SES AYARI (SLIDER)
    public void SetVolume(float volume)
    {
        AudioListener.volume = volume; // Tüm oyunun ana sesini deðiþtirir
        Debug.Log("Ses Seviyesi: " + volume);
    }

    // 5. ÇIKIÞ BUTONU
    public void QuitGame()
    {
        Debug.Log("Oyundan çýkýlýyor...");
        Application.Quit(); // Oyun build alýndýðýnda çalýþýr
    }

}