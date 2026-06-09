using UnityEngine;
using TMPro;

public class ClinicNPCDialogueManager : MonoBehaviour
{
    [Header("NPC Konuþma Balonu")]
    public TextMeshProUGUI npcSpeechText;

    private string defaultGreeting = "Welcome to the clinic! The automation systems have crashed, and the patients are waiting! Which system do you want to fix? I’ll tell you right where it is.";

    private void OnEnable()
    {
        if (npcSpeechText != null)
        {
            npcSpeechText.text = defaultGreeting;
        }
    }

    // 1. RESEPSÝYON BUTONU
    public void TellUseCaseInfo()
    {
        npcSpeechText.text = "To fix the Reception and Triage (Use Case) processes, you need to go to the “Reception Desk” right at the entrance. We can't register patients!";
    }

    // 2. PERSONEL ARÞÝVÝ BUTONU
    public void TellClassInfo()
    {
        npcSpeechText.text = "To organize staff permissions and the inheritance structure (Class Diagram), you should check the locked “Staff File Cabinet” in the hallway.";
    }

    // 3. LABORATUVAR BUTONU
    public void TellSequenceInfo()
    {
        npcSpeechText.text = "There is an issue with the laboratory data stream (Sequence). Results are not being generated. Locate the “Blood Analyzer” (Centrifuge) at the end of the room and correct the data stream.";
    }

    // 4. VERÝTABANI BUTONU
    public void TellDatabaseInfo()
    {
        npcSpeechText.text = "The connections to the Clinical Database (ER Diagram) have been disconnected. Go to the air-conditioned server room and reconnect the cables.";
    }

    // 5. BAÞHEKÝMLÝK BUTONU
    public void TellDeploymentInfo()
    {
        npcSpeechText.text = "To get the entire system up and running (Component) and save the clinic, you must go to the “Chief Medical Officer's Main Control Console” on the top floor!";
    }
}