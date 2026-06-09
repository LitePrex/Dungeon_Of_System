using UnityEngine;
using TMPro;

public class ClassPuzzle : MonoBehaviour
{
    [Header("Diyagram Üzerindeki Menüler")]
    public TMP_Dropdown leftInheritanceDropdown;  // Altýnda "milk_type" yazan sol kutu (Latte olmalý)
    public TMP_Dropdown rightInheritanceDropdown; // Altýnda "shot_count" yazan sað/orta kutu (Espresso olmalý)
    public TMP_Dropdown aggregationDropdown;      // Coffee'nin yanýndaki "Uses" kutusu (Ingredient olmalý)

    [Header("Oyun Baðlantýlarý")]
    public TaskManager taskManager;
    public int taskIndex = 1; // 2. Görev (Sýfýrdan baþladýðý için Index 1)
    public GameObject currentPanel;

    [Header("Mesajlar")]
    public GameObject successMessageObj;
    public GameObject errorMessageObj;

    public void CheckAnswers()
    {
        // KURALLAR KESÝNLEÞTÝ:
        // Sol kutu KESÝNLÝKLE Latte (1) olmalý (Çünkü süt özelliði orada)
        // Sað kutu KESÝNLÝKLE Espresso (2) olmalý (Çünkü shot özelliði orada)
        // Aggregation kutusu KESÝNLÝKLE Ingredient (3) olmalý.

        bool isLeftCorrect = (leftInheritanceDropdown.value == 1);
        bool isRightCorrect = (rightInheritanceDropdown.value == 2);
        bool isAggregationCorrect = (aggregationDropdown.value == 3);

        if (isLeftCorrect && isRightCorrect && isAggregationCorrect)
        {
            // Tüm eþleþtirmeler doðruysa
            taskManager.CompleteTask(taskIndex);
            successMessageObj.SetActive(true); // Baþarýlý yazýsý (kendi kendine kapanacak)
            currentPanel.SetActive(false);     // Diyagramý kapat
        }
        else
        {
            // Herhangi biri bile yanlýþsa
            errorMessageObj.SetActive(true);   // Hata yazýsý (kendi kendine kapanacak)
            Debug.Log("Hatalý Sýnýf Tasarýmý! Özellikleri (Attributes) ve Metodlarý tekrar incele.");
        }
    }
}