using UnityEngine;
using TMPro;
using System.Collections;

public class ClinicComponentPuzzle : MonoBehaviour
{
    [Header("Mimari Bileþenler")]
    public TMP_Dropdown databaseDropdown;  // Sol Silindir (Cevap: 1)
    public TMP_Dropdown dashboardDropdown; // Sol Üst Modül (Cevap: 2)
    public TMP_Dropdown notifDropdown;     // Alt Orta Modül (Cevap: 3)

    [Header("Oyun Baðlantýlarý")]
    public TaskManager clinicTaskManager;
    public int taskIndex = 4; // Klinik bölümünün 5. ve SON görevi (Index 4)
    public GameObject currentPanel;

    [Header("Final Efektleri")]
    public GameObject successMessageObj;
    public GameObject errorMessageObj;
    public GameObject clinicMainLight; // Hastaneyi aydýnlatacak ana ýþýk objesi

    public void RebootClinicSystem()
    {
        // KURALLAR (Bileþen Entegrasyonu):
        // 1. Verilerin toplandýðý yer = Central Database (1)
        // 2. Baþhekimin kontrol ekraný = Chief Physician Dashboard (2)
        // 3. SMS ve Mail gönderen modül = Notification Service (3)

        bool isDbCorrect = (databaseDropdown.value == 1);
        bool isDashboardCorrect = (dashboardDropdown.value == 2);
        bool isNotifCorrect = (notifDropdown.value == 3);

        if (isDbCorrect && isDashboardCorrect && isNotifCorrect)
        {
            // Görev yöneticisine son tiki at
            clinicTaskManager.CompleteTask(taskIndex);

            // Baþarýlý mesajýný çýkar
            successMessageObj.SetActive(true);

            // Iþýk animasyonunu baþlat
            if (clinicMainLight != null)
            {
                StartCoroutine(SystemRebootEffect());
            }
            else
            {
                currentPanel.SetActive(false);
            }

            Debug.Log("BAÞHEKÝMLÝK: Tüm modüller entegre edildi. Klinik Sistemi ayaða kalkýyor! OYUN BÝTTÝ!");
        }
        else
        {
            errorMessageObj.SetActive(true);
            Debug.Log("HATA: Sistem mimarisinde kritik modüller yanlýþ baðlandý.");
        }
    }

    // Sistemin ayaða kalkma (Iþýklarýn yanma) efekti
    IEnumerator SystemRebootEffect()
    {
        // Pýr pýr efekti
        clinicMainLight.SetActive(true);
        yield return new WaitForSeconds(0.1f);

        clinicMainLight.SetActive(false);
        yield return new WaitForSeconds(0.2f);

        clinicMainLight.SetActive(true);
        yield return new WaitForSeconds(0.05f);

        clinicMainLight.SetActive(false);
        yield return new WaitForSeconds(0.5f);

        // Sistem tamamen oturdu - Hastane aydýnlandý!
        clinicMainLight.SetActive(true);

        // Animasyon bitince paneli kapat
        currentPanel.SetActive(false);
        // Bunu mevcut IEnumerator SystemRebootEffect() fonksiyonunun EN ALTINA ekliyoruz:

        // Jeneriði baþlatmak için sahnedeki GameEndingManager'ý bul ve çalýþtýr
        GameEndingManager endingManager = FindObjectOfType<GameEndingManager>();
        if (endingManager != null)
        {
            endingManager.StartCreditsSequence();
        }
        
    }
}