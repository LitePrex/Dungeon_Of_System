using UnityEngine;
using TMPro;

public class SequencePuzzle : MonoBehaviour
{
    [Header("Diyagram Üzerindeki Menüler")]
    public TMP_Dropdown step1Dropdown; // En üstteki ok (Customer -> Barista)
    public TMP_Dropdown step2Dropdown; // Ortadaki ok (Barista -> POS)
    public TMP_Dropdown step3Dropdown; // En alttaki ok (POS -> Database)

    [Header("Oyun Baðlantýlarý")]
    public TaskManager taskManager;
    public int taskIndex = 2; // 3. Görev (Sýfýrdan baþladýðý için Index 2)
    public GameObject currentPanel;

    [Header("Mesajlar (AutoCloseUI)")]
    public GameObject successMessageObj;
    public GameObject errorMessageObj;

    public void CheckAnswers()
    {
        // KURALLAR (Kronolojik Sýra):
        // 1. Adým Müþteri Sipariþi Verir = 1 (States Order)
        // 2. Adým Barista Ödemeyi Onaylar = 2 (Confirms Payment)
        // 3. Adým Sistem Veritabanýna Kaydeder = 3 (Save Sale & Reduce Stock)

        if (step1Dropdown.value == 1 && step2Dropdown.value == 2 && step3Dropdown.value == 3)
        {
            taskManager.CompleteTask(taskIndex); // Görev listesine yeþil tik
            successMessageObj.SetActive(true);   // "Sistem Onarýldý" yazýsý
            currentPanel.SetActive(false);       // Paneli kapat
        }
        else
        {
            errorMessageObj.SetActive(true);     // Hata yazýsý
            Debug.Log("Sýralama Hatasý: Ýletiþim akýþý (kronoloji) yanlýþ!");
        }
    }
}