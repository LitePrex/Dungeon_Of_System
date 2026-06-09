using UnityEngine;
using TMPro;

public class SchoolDatabasePuzzle : MonoBehaviour
{
    [Header("Yabancý Anahtar (FK) Hedefleri")]
    public TMP_Dropdown studentFkDropdown; // Öðrenci FK (Cevap: 1)
    public TMP_Dropdown courseFkDropdown;  // Ders FK (Cevap: 2)
    public TMP_Dropdown teacherFkDropdown; // Öðretmen FK (Cevap: 3)

    [Header("Oyun Baðlantýlarý")]
    public TaskManager taskManager;
    public int taskIndex = 3; // Okul bölümünün 4. görevi (Index 3)
    public GameObject currentPanel;

    [Header("Mesajlar")]
    public GameObject successMessageObj;
    public GameObject errorMessageObj;

    public void CheckDatabaseIntegrity()
    {
        // KURALLAR (3. Normal Form Baðlantýlarý):
        // 1. FK StudentID, Students tablosuna baðlanmalýdýr (1)
        // 2. FK CourseID, Courses tablosuna baðlanmalýdýr (2)
        // 3. FK TeacherID, Teachers tablosuna baðlanmalýdýr (3)

        bool isStudentFkCorrect = (studentFkDropdown.value == 1);
        bool isCourseFkCorrect = (courseFkDropdown.value == 2);
        bool isTeacherFkCorrect = (teacherFkDropdown.value == 3);

        if (isStudentFkCorrect && isCourseFkCorrect && isTeacherFkCorrect)
        {
            // Sisteme yeþil tik at
            taskManager.CompleteTask(taskIndex);

            // Baþarýlý yazýsýný göster ve paneli kapat
            successMessageObj.SetActive(true);
            currentPanel.SetActive(false);

            Debug.Log("OKUL ARÞÝVÝ: Veritabaný (3NF) baþarýyla normalize edildi ve baðlandý!");
        }
        else
        {
            // Hata yazýsýný göster
            errorMessageObj.SetActive(true);
            Debug.Log("HATA: Yabancý Anahtarlar (Foreign Key) yanlýþ tablolara baðlanýyor.");
        }
    }
}