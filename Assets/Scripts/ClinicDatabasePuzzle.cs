using UnityEngine;
using TMPro;

public class ClinicDatabasePuzzle : MonoBehaviour
{
    [Header("Yabancý Anahtar (FK) Hedefleri")]
    public TMP_Dropdown insuranceFkDropdown; // Patient -> Insurance (Cevap: 1)
    public TMP_Dropdown doctorFkDropdown;    // Prescription -> Doctor (Cevap: 2)
    public TMP_Dropdown medicineFkDropdown;  // Detail -> Medicine (Cevap: 3)

    [Header("Oyun Baðlantýlarý")]
    public TaskManager clinicTaskManager;
    public int taskIndex = 3; // Klinik bölümünün 4. görevi (Index 3)
    public GameObject currentPanel;

    [Header("Mesajlar")]
    public GameObject successMessageObj;
    public GameObject errorMessageObj;

    public void CheckDatabaseIntegrity()
    {
        // KURALLAR (ER Diyagramý PK-FK Baðlantýlarý):
        // 1. Patient tablosundaki insurance_id, Insurance tablosuna baðlanýr (1)
        // 2. Prescription tablosundaki doctor_id, Doctor tablosuna baðlanýr (2)
        // 3. Detail tablosundaki medicine_id, Medicine tablosuna baðlanýr (3)

        bool isInsuranceCorrect = (insuranceFkDropdown.value == 1);
        bool isDoctorCorrect = (doctorFkDropdown.value == 2);
        bool isMedicineCorrect = (medicineFkDropdown.value == 3);

        if (isInsuranceCorrect && isDoctorCorrect && isMedicineCorrect)
        {
            // Sisteme yeþil tik at
            clinicTaskManager.CompleteTask(taskIndex);

            // Baþarýlý yazýsýný göster ve paneli kapat
            successMessageObj.SetActive(true);
            currentPanel.SetActive(false);

            Debug.Log("KLÝNÝK: Veritabaný (ER Diagram) baðlantýlarý baþarýyla onarýldý!");
        }
        else
        {
            // Hata yazýsýný göster
            errorMessageObj.SetActive(true);
            Debug.Log("HATA: Yabancý Anahtarlar (Foreign Key) yanlýþ tablolara baðlanýyor.");
        }
    }
}