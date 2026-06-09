using UnityEngine;
using UnityEngine.UI;

public class TaskManager : MonoBehaviour
{
    [System.Serializable]
    public class TaskUI
    {
        public string taskName;
        public Image checkboxImage;
        public bool isCompleted = false;
    }

    public TaskUI[] tasks;
    public Sprite emptyBoxSprite;
    public Sprite greenTickSprite;

    // Oyunda bir bulmaca çözüldüðünde bu fonksiyonu çaðýracaksýn
    public void CompleteTask(int taskIndex)
    {
        if (taskIndex >= 0 && taskIndex < tasks.Length && !tasks[taskIndex].isCompleted)
        {
            tasks[taskIndex].isCompleted = true;
            tasks[taskIndex].checkboxImage.sprite = greenTickSprite;
        }
    }
    // Bütün görevlerin bitip bitmediðini kontrol eder
    public bool AreAllTasksCompleted()
    {
        foreach (var task in tasks)
        {
            // Eðer isCompleted deðeri "false" olan (bitmemiþ) tek bir görev bile bulursa, iþlemi kes ve "Hayýr" de.
            if (task.isCompleted == false)
            {
                return false;
            }
        }
        // Eðer bütün listeyi döner ve bitmemiþ görev bulamazsa "Evet, hepsi bitti" de.
        return true;
    }
    
}