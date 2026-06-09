using UnityEngine;
using TMPro;

public class SchoolClassPuzzle : MonoBehaviour
{
    [Header("Sýnýf Kutularý")]
    public TMP_Dropdown topClassDropdown;    // En üstteki kutu (Person olmalý)
    public TMP_Dropdown leftClassDropdown;   // Soldaki kutu (Student olmalý)
    public TMP_Dropdown associationDropdown; // Kesik çizgili kutu (CourseEnrollment olmalý)

    [Header("Oyun Baðlantýlarý")]
    public TaskManager taskManager;
    public int taskIndex = 1; // Okul bölümünün 2. görevi (Index 1'dir)
    public GameObject currentPanel;

    [Header("Görsel Efektler")]
    public GameObject successMessageObj;
    public GameObject errorMessageObj;

    public void CheckClassDiagram()
    {
        // KURALLAR:
        // 1. Üst kutu Soyut (Abstract) sýnýftýr: Person (1)
        // 2. Sol kutu 'enrolls' iliþkisine sahiptir: Student (2)
        // 3. Kesik çizgili kutu Ýliþki (Association) sýnýfýdýr: CourseEnrollment (4)

        bool isTopCorrect = (topClassDropdown.value == 1);
        bool isLeftCorrect = (leftClassDropdown.value == 2);
        bool isAssociationCorrect = (associationDropdown.value == 4);

        if (isTopCorrect && isLeftCorrect && isAssociationCorrect)
        {
            // Görevi tamamla ve Bilbord'a yeþil tiki at!
            taskManager.CompleteTask(taskIndex);

            successMessageObj.SetActive(true);
            currentPanel.SetActive(false);

            Debug.Log("SINIF PROGRAMI: Kalýtým ve Association Class çözüldü!");
        }
        else
        {
            errorMessageObj.SetActive(true);
            Debug.Log("HATA: Sýnýflarýn hiyerarþisi veya iliþki yapýsý yanlýþ.");
        }
    }
}