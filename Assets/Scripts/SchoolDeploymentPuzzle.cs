using UnityEngine;
using TMPro;
using System.Collections;

public class SchoolDeploymentPuzzle : MonoBehaviour
{
    [Header("Mimari Baðlantýlar (Portlar ve Modüller)")]
    public TMP_Dropdown clientProtocolDropdown; // HTTPS (Cevap: 1)
    public TMP_Dropdown dbProtocolDropdown;     // TCP/IP (Cevap: 2)
    public TMP_Dropdown coreModuleDropdown;     // Rector's Module (Cevap: 3)

    [Header("Oyun Baðlantýlarý")]
    public TaskManager taskManager;
    public int taskIndex = 4; // Okul bölümünün 5. ve son görevi (Index 4)
    public GameObject currentPanel;

    [Header("Final Efektleri")]
    public GameObject successMessageObj;
    public GameObject errorMessageObj;
    public GameObject schoolMainLight; // Okulu aydýnlatacak devasa bölgesel ýþýk

    public void RebootSchoolSystem()
    {
        // KURALLAR:
        // 1. Ýstemci (Client) Uygulamaya HTTPS ile baðlanýr (1)
        // 2. Uygulama (App) Veritabanýna TCP/IP ile baðlanýr (2)
        // 3. Merkezi kontrolü Rector's Module saðlar (3)

        bool isClientCorrect = (clientProtocolDropdown.value == 1);
        bool isDbCorrect = (dbProtocolDropdown.value == 2);
        bool isCoreCorrect = (coreModuleDropdown.value == 3);

        if (isClientCorrect && isDbCorrect && isCoreCorrect)
        {
            // Görev yöneticisine son tiki at
            taskManager.CompleteTask(taskIndex);

            // Baþarýlý mesajýný çýkar
            successMessageObj.SetActive(true);

            // Paneli anýnda kapatmak yerine ýþýk animasyonunu baþlat
            if (schoolMainLight != null)
            {
                StartCoroutine(SystemRebootEffect());
            }
            else
            {
                currentPanel.SetActive(false); // Iþýk yoksa direkt kapat
            }

            Debug.Log("REKTÖRLÜK: Tüm katmanlar baðlandý, Okul Sistemi ayaða kalkýyor!");
        }
        else
        {
            errorMessageObj.SetActive(true);
            Debug.Log("HATA: Katman protokolleri (Portlar) veya çekirdek modül eksik/yanlýþ.");
        }
    }

    // Sistemin ayaða kalkma (Iþýklarýn yanma) efekti
    IEnumerator SystemRebootEffect()
    {
        schoolMainLight.SetActive(true);
        yield return new WaitForSeconds(0.1f);

        schoolMainLight.SetActive(false);
        yield return new WaitForSeconds(0.2f);

        schoolMainLight.SetActive(true);
        yield return new WaitForSeconds(0.05f);

        schoolMainLight.SetActive(false);
        yield return new WaitForSeconds(0.4f);

        // Sistem tamamen oturdu
        schoolMainLight.SetActive(true);

        // Animasyon bitince paneli kapat
        currentPanel.SetActive(false);
    }
}