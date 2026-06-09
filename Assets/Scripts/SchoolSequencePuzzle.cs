using UnityEngine;
using TMPro;

public class SchoolSequencePuzzle : MonoBehaviour
{
    [Header("Diyagram Boþluklarý")]
    public TMP_Dropdown altConditionDropdown; // Mavi alt kutusu üst þartý (Cevap: 1)
    public TMP_Dropdown databaseMsgDropdown;  // Veritabanýna giden ok (Cevap: 3)
    public TMP_Dropdown optConditionDropdown; // Kýrmýzý opt kutusu þartý (Cevap: 2)

    [Header("Oyun Baðlantýlarý")]
    public TaskManager taskManager;
    public int taskIndex = 2; // Okul bölümünün 3. görevi (Index 2)
    public GameObject currentPanel;

    [Header("Mesajlar")]
    public GameObject successMessageObj;
    public GameObject errorMessageObj;

    public void CheckSequenceFlow()
    {
        // KURALLAR:
        // 1. alt (if/else) çerçevesinin üst kýsmý hata koþuludur: [ grade < 0 OR grade > 100 ] (1)
        // 2. else durumunda veritabanýna kayýt yapýlýr: saveGrade(studentID, grade) (3)
        // 3. opt (opsiyonel) çerçeve sadece final notunda çalýþýr: [ grade = Final Exam Grade ] (2)

        bool isAltCorrect = (altConditionDropdown.value == 1);
        bool isDbMsgCorrect = (databaseMsgDropdown.value == 3);
        bool isOptCorrect = (optConditionDropdown.value == 2);

        if (isAltCorrect && isDbMsgCorrect && isOptCorrect)
        {
            // Sisteme yeþil tik at
            taskManager.CompleteTask(taskIndex);

            // Baþarýlý yazýsýný göster (Kendi kendine kapanacak)
            successMessageObj.SetActive(true);

            // Bulmaca ekranýný kapat
            currentPanel.SetActive(false);

            Debug.Log("SINAV SÝSTEMÝ: Zaman akýþý ve koþullar doðru baðlandý!");
        }
        else
        {
            // Hata yazýsýný göster (Kendi kendine kapanacak)
            errorMessageObj.SetActive(true);
            Debug.Log("HATA: alt ve opt çerçeve koþullarý veya mesaj sýrasý yanlýþ.");
        }
    }
}