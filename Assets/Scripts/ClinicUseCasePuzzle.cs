using UnityEngine;
using TMPro;

public class ClinicUseCasePuzzle : MonoBehaviour
{
    [Header("Aktör Eþleþtirmeleri")]
    public TMP_Dropdown triageDropdown;    // Üstteki eylemler (Cevap: 1 - Medical Staff)
    public TMP_Dropdown conditionDropdown; // Ortadaki eylem (Cevap: 2 - Patient)
    public TMP_Dropdown insuranceDropdown; // Alttaki eylem (Cevap: 3 - Insurance Rep)

    [Header("Oyun Baðlantýlarý")]
    public TaskManager clinicTaskManager; // KLÝNÝK ÝÇÝN YENÝ TASK MANAGER
    public int taskIndex = 0; // Klinik bölümünün 1. görevi
    public GameObject currentPanel;

    [Header("Görsel Efektler")]
    public GameObject successMessageObj;
    public GameObject errorMessageObj;

    public void CheckClinicUseCase()
    {
        // KURALLAR:
        // 1. Hasta kaydý ve triyaj skorunu Saðlýk Personeli (Medical Staff) yapar = 1
        // 2. Kendi durumunu Hasta (Patient) belirler = 2
        // 3. Sigorta onayýný Sigorta Temsilcisi (Insurance Rep) verir = 3

        bool isTriageCorrect = (triageDropdown.value == 1);
        bool isConditionCorrect = (conditionDropdown.value == 2);
        bool isInsuranceCorrect = (insuranceDropdown.value == 3);

        if (isTriageCorrect && isConditionCorrect && isInsuranceCorrect)
        {
            clinicTaskManager.CompleteTask(taskIndex);

            successMessageObj.SetActive(true);
            currentPanel.SetActive(false);

            Debug.Log("KLÝNÝK: Resepsiyon ve Triyaj Use Case baðlantýlarý baþarýyla kuruldu!");
        }
        else
        {
            errorMessageObj.SetActive(true);
            Debug.Log("HATA: Yetkisiz aktör atamasý! Hangi eylemi kimin yapacaðýný kontrol edin.");
        }
    }
}