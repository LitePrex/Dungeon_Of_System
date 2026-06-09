using UnityEngine;
using TMPro; // TextMeshPro kullanmak için þart

public class NPCDialogueManager : MonoBehaviour
{
    [Header("NPC Konuþma Balonu")]
    public TextMeshProUGUI npcSpeechText;

    private string defaultGreeting = "Welcome! The café systems have completely crashed. Where would you like to start, or what would you like to learn?";

    // Panel her açýldýðýnda NPC varsayýlan selamlama ile baþlar
    private void OnEnable()
    {
        if (npcSpeechText != null)
        {
            npcSpeechText.text = defaultGreeting;
        }
    }

    // 1. USE CASE BUTONU
    public void TellUseCaseInfo()
    {
        npcSpeechText.text = "If you want to learn about the actors and use cases, you should look at the paper in front of the cashier. That’s where we outline who does what.";
    }

    // 2. CLASS BUTONU
    public void TellClassInfo()
    {
        npcSpeechText.text = "If you're looking for the class hierarchy (Class Diagram), you should check out the coffee machine in the kitchen. That's where we keep our object structures.";
    }

    // 3. SEQUENCE BUTONU
    public void TellSequenceInfo()
    {
        npcSpeechText.text = "If you're curious about the timeline and sequence of events, you should look at the cash register in front of the barista.";
    }

    // 4. DATABASE BUTONU
    public void TellDatabaseInfo()
    {
        npcSpeechText.text = "Databases and tables (ER diagram)? You'll have to find that sack in the warehouse. The primary keys are hidden in there.";
    }

    // 5. ARCHITECTURE BUTONU
    public void TellArchitectureInfo()
    {
        npcSpeechText.text = "System Architecture is the final step. To integrate all the modules, you’ll need to go to the Main Switch (Control Center) in the middle of the room.";
    }
}