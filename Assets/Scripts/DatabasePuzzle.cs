using UnityEngine;
using TMPro;

public class DatabasePuzzle : MonoBehaviour
{
    [Header("Tablo Anahtar Seçimleri")]
    public TMP_Dropdown firstDropdown;  // 1. Dropdown (Beklenen cevap: 1)
    public TMP_Dropdown secondDropdown; // 2. Dropdown (Yeni eklediðin, Beklenen cevap: 1)
    public TMP_Dropdown thirdDropdown;  // 3. Dropdown (Beklenen cevap: 2)

    [Header("Oyun Baðlantýlarý")]
    public TaskManager taskManager;
    public int taskIndex = 3; // 4. Görev (Index 3)
    public GameObject currentPanel;

    [Header("Mesajlar")]
    public GameObject successMessageObj;
    public GameObject errorMessageObj;

    public void CheckDatabaseConnection()
    {
        // KURALLAR:
        // 1. Dropdown deðeri 1 olmalý.
        // 2. Dropdown deðeri 1 olmalý.
        // 3. Dropdown deðeri 2 olmalý.

        bool isFirstCorrect = (firstDropdown.value == 1);
        bool isSecondCorrect = (secondDropdown.value == 1);
        bool isThirdCorrect = (thirdDropdown.value == 2);

        // Eðer üçü de doðruysa iþlemi tamamla
        if (isFirstCorrect && isSecondCorrect && isThirdCorrect)
        {
            // Baðlantý kuruldu, enerji hattý aktif!
            taskManager.CompleteTask(taskIndex);
            successMessageObj.SetActive(true);
            currentPanel.SetActive(false);
            Debug.Log("Veritabaný Ýliþkisi Kuruldu: 3 kilit de doðru açýldý!");
        }
        else
        {
            // Herhangi biri bile yanlýþsa sistem kilitli kalýr
            errorMessageObj.SetActive(true);
            Debug.Log("Baðlantý Hatasý: Anahtarlar uyuþmuyor!");
        }
    }
}