using UnityEngine;
using TMPro;

public class DiagramPuzzle : MonoBehaviour
{
    [Header("Resmin Üzerindeki Menüler")]
    public TMP_Dropdown topDropdown;
    public TMP_Dropdown bottomDropdown;

    [Header("Oyun Baðlantýlarý")]
    public TaskManager taskManager;
    public int taskIndex = 0;
    public GameObject currentPanel;

    [Header("Mesajlar")]
    public GameObject successMessageObj;
    public GameObject errorMessageObj;

    public void CheckAnswers()
    {
        if (topDropdown.value == 1 && bottomDropdown.value == 2)
        {
            taskManager.CompleteTask(taskIndex);

            // Baþarýlý yazýsýný aç (O kendi kendini 3 sn sonra kapatacak)
            successMessageObj.SetActive(true);

            // Paneli kapat
            currentPanel.SetActive(false);
        }
        else
        {
            // Hata yazýsýný aç (O kendi kendini 2 sn sonra kapatacak)
            errorMessageObj.SetActive(true);
        }
    }
}