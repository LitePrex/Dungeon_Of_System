using UnityEngine;
using System.Collections;

public class AutoCloseUI : MonoBehaviour
{
    [Header("Ekranda Kalma Süresi")]
    public float waitTime = 3f;

    // Bu fonksiyon obje her aktif (SetActive true) olduðunda otomatik çalýþýr
    void OnEnable()
    {
        StartCoroutine(CloseAfterTime());
    }

    IEnumerator CloseAfterTime()
    {
        yield return new WaitForSeconds(waitTime); // Belirlenen süre kadar bekle
        gameObject.SetActive(false); // Kendi kendini kapat!
    }
}