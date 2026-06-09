using UnityEngine;
using TMPro;

public class ClinicClassPuzzle : MonoBehaviour
{
    [Header("Sýnýf Kutularý (Kalýtým)")]
    public TMP_Dropdown superclassDropdown; // Üst kutu (Cevap: 1 - HospitalStaff)
    public TMP_Dropdown doctorDropdown;     // Sol alt kutu (Cevap: 2 - Doctor)
    public TMP_Dropdown techDropdown;       // Saðdan 2. alt kutu (Cevap: 3 - Technician)

    [Header("Oyun Baðlantýlarý")]
    public TaskManager clinicTaskManager; // KLÝNÝK TASK MANAGER
    public int taskIndex = 1; // Klinik bölümünün 2. görevi (Index 1)
    public GameObject currentPanel;

    [Header("Görsel Efektler")]
    public GameObject successMessageObj;
    public GameObject errorMessageObj;

    public void CheckInheritanceLogic()
    {
        // KURALLAR:
        // 1. Üst sýnýf tüm ortak özellikleri tutar = HospitalStaff (1)
        // 2. planSurgery() (Ameliyat planlama) özel metodu = Doctor (2)
        // 3. performDeviceCalibration() (Cihaz kalibrasyonu) özel metodu = Technician (3)

        bool isSuperCorrect = (superclassDropdown.value == 1);
        bool isDoctorCorrect = (doctorDropdown.value == 2);
        bool isTechCorrect = (techDropdown.value == 3);

        if (isSuperCorrect && isDoctorCorrect && isTechCorrect)
        {
            // Görevi tamamla ve Bilbord'a yeþil tiki at
            clinicTaskManager.CompleteTask(taskIndex);

            successMessageObj.SetActive(true);
            currentPanel.SetActive(false);

            Debug.Log("KLÝNÝK: Kalýtým (Inheritance) hiyerarþisi baþarýyla çözüldü!");
        }
        else
        {
            errorMessageObj.SetActive(true);
            Debug.Log("HATA: Sýnýf yetkileri ve kalýtým yapýsý yanlýþ eþleþtirildi.");
        }
    }
}