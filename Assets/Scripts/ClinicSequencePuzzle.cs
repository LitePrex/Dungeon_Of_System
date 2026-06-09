using UnityEngine;
using TMPro;

public class ClinicSequencePuzzle : MonoBehaviour
{
    [Header("Zaman Akýþý (Sequence)")]
    public TMP_Dropdown successConditionDropdown; // Baþarý koþulu (Cevap: 1)
    public TMP_Dropdown failConditionDropdown;    // Hata koþulu (Cevap: 2)
    public TMP_Dropdown actionDropdown;           // Hata mesajý (Cevap: 3)

    [Header("Oyun Baðlantýlarý")]
    public TaskManager clinicTaskManager; // KLÝNÝK TASK MANAGER
    public int taskIndex = 2; // Klinik bölümünün 3. görevi (Index 2)
    public GameObject currentPanel;

    [Header("Görsel Efektler")]
    public GameObject successMessageObj;
    public GameObject errorMessageObj;

    public void CheckSequenceLogic()
    {
        // KURALLAR:
        // 1. Üst bölme baþarýlý analiz durumu = [Analysis Succesful] (1)
        // 2. Alt bölme yetersiz numune durumu = [Sample Insufficient] (2)
        // 3. Yetersiz numunede yeni numune istenir = requestNewSample() (3)

        bool isSuccessCorrect = (successConditionDropdown.value == 1);
        bool isFailCorrect = (failConditionDropdown.value == 2);
        bool isActionCorrect = (actionDropdown.value == 3);

        if (isSuccessCorrect && isFailCorrect && isActionCorrect)
        {
            // Sisteme yeþil tik at
            clinicTaskManager.CompleteTask(taskIndex);

            successMessageObj.SetActive(true);
            currentPanel.SetActive(false);

            Debug.Log("KLÝNÝK: Laboratuvar veri akýþý baþarýyla onarýldý!");
        }
        else
        {
            errorMessageObj.SetActive(true);
            Debug.Log("HATA: Koþullar veya hata durumunda gönderilecek mesajlar yanlýþ.");
        }
    }
}