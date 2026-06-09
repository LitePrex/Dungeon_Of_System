using UnityEngine;
using TMPro;
using System.Collections;

public class ArchitecturePuzzle : MonoBehaviour
{
    [Header("Modül Baðlantýlarý")]
    public TMP_Dropdown posDropdown;
    public TMP_Dropdown bankDropdown;
    public TMP_Dropdown inventoryDropdown;
    public TMP_Dropdown machineDropdown;

    [Header("Oyun Baðlantýlarý")]
    public TaskManager taskManager;
    public int taskIndex = 4;
    public GameObject currentPanel;

    [Header("Final Efektleri")]
    public GameObject successMessageObj;
    public GameObject errorMessageObj;
    public GameObject cafeMainLight;

    public void RebootSystem()
    {
        bool isPosCorrect = posDropdown.value == 1;
        bool isBankCorrect = bankDropdown.value == 2;
        bool isInvCorrect = inventoryDropdown.value == 3;
        bool isMachineCorrect = machineDropdown.value == 4;

        if (isPosCorrect && isBankCorrect && isInvCorrect && isMachineCorrect)
        {
            taskManager.CompleteTask(taskIndex);
            successMessageObj.SetActive(true);

            // DÝKKAT: currentPanel.SetActive(false) satýrýný BURADAN SÝLDÝK!
            // Sadece ýþýk animasyonunu baþlatýyoruz.
            if (cafeMainLight != null)
            {
                StartCoroutine(FlickerLightEffect());
            }

            Debug.Log("SÝSTEM TAMAMEN ÇALIÞIYOR! Kafe aydýnlandý.");
        }
        else
        {
            errorMessageObj.SetActive(true);
            Debug.Log("HATA: Modül baðlantýlarý uyumsuz.");
        }
    }

    IEnumerator FlickerLightEffect()
    {
        // 1. Elektrik ilk gelir (Çýt!)
        cafeMainLight.SetActive(true);
        yield return new WaitForSeconds(0.1f);

        // 2. Aniden kesilir
        cafeMainLight.SetActive(false);
        yield return new WaitForSeconds(0.2f);

        // 3. Tekrar kýsa bir deneme (Pýr!)
        cafeMainLight.SetActive(true);
        yield return new WaitForSeconds(0.05f);

        // 4. Son bir karanlýk
        cafeMainLight.SetActive(false);
        yield return new WaitForSeconds(0.4f);

        // 5. Þalter tam oturur ve ýþýk tamamen açýk kalýr!
        cafeMainLight.SetActive(true);

        // EN SON ADIM: Iþýklar yandýktan sonra paneli kapat!
        currentPanel.SetActive(false);
    }
}