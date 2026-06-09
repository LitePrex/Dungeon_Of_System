using UnityEngine;
using TMPro;

public class SchoolNPCDialogueManager : MonoBehaviour
{
    [Header("NPC Konuþma Balonu")]
    public TextMeshProUGUI npcSpeechText;

    private string defaultGreeting = "The school automation system has completely crashed! Which system do you want me to fix? I'll tell you where it is.";

    private void OnEnable()
    {
        if (npcSpeechText != null)
        {
            npcSpeechText.text = defaultGreeting;
        }
    }

    // 1. ÖÐRENCÝ ÝÞLERÝ BUTONU
    public void TellUseCaseInfo()
    {
        npcSpeechText.text = "If you want to fix the Student Affairs records (Use Case), you should check the Student Affairs PC at the entrance. The authentication credentials are there.";
    }

    // 2. SINIF PROGRAMI BUTONU
    public void TellClassInfo()
    {
        npcSpeechText.text = "To create the Class and Course Schedule hierarchy (Class Diagram), you need to go to the large lecture hall and examine the blackboard.";
    }

    // 3. SINAV NOT SÝSTEMÝ BUTONU
    public void TellSequenceInfo()
    {
        npcSpeechText.text = "The exam grading system sequence is malfunctioning. You need to find the book sitting in the middle of the teachers' lounge.";
    }

    // 4. OKUL ARÞÝVÝ BUTONU
    public void TellDatabaseInfo()
    {
        npcSpeechText.text = "The School Archive (ER Diagram) is a mess. You need to go down to the dusty database server on the lower floor and link the tables together.";
    }

    // 5. REKTÖRLÜK BUTONU
    public void TellDeploymentInfo()
    {
        npcSpeechText.text = "The Rectorate System (Deployment) is the biggest problem. Go to the Main Control Panel in the Rectorate room to start all layers.";
    }
}