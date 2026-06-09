using UnityEngine;
using TMPro;
using System.Collections;

public class SchoolUseCasePuzzle : MonoBehaviour
{
    [Header("Diyagram Boþluklarý")]
    public TMP_Dropdown topArrowDropdown;    // Üst ok (Cevap: 1 - include)
    public TMP_Dropdown middleEllipseDropdown; // Orta elips (Cevap: 3 - Complete Course Registration)
    public TMP_Dropdown bottomArrowDropdown; // Alt ok (Cevap: 2 - extend)

    [Header("Oyun Baðlantýlarý")]
    public TaskManager taskManager;
    public int taskIndex = 0; // Okul bölümünün 1. görevi
    public GameObject currentPanel;

    [Header("Görsel Efektler")]
    public GameObject successMessageObj;
    public GameObject errorMessageObj;

    public void CheckUseCaseLogic()
    {
        // KURALLAR:
        // 1. Üst ok zorunlu doðrulamadýr: <<include>> (1)
        // 2. Orta elips ana eylemdir: Complete Course Registration (3)
        // 3. Alt ok opsiyonel uyarýdýr: <<extend>> (2)

        bool isTopCorrect = (topArrowDropdown.value == 1);
        bool isMiddleCorrect = (middleEllipseDropdown.value == 3);
        bool isBottomCorrect = (bottomArrowDropdown.value == 2);

        if (isTopCorrect && isMiddleCorrect && isBottomCorrect)
        {
            taskManager.CompleteTask(taskIndex);

            // Baþarý mesajýný aç ve paneli kapat
            successMessageObj.SetActive(true);
            currentPanel.SetActive(false);

            Debug.Log("ÖÐRENCÝ ÝÞLERÝ: Use Case baþarýyla doðrulandý!");
        }
        else
        {
            // Hata mesajýný aç (AutoCloseUI scripti sayesinde kendi kapanacak)
            errorMessageObj.SetActive(true);
            Debug.Log("HATA: Zorunlu (include) ve Opsiyonel (extend) iliþkiler karýþmýþ olabilir.");
        }
    }
}