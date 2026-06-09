using System.Collections;
using UnityEngine;
using TMPro; // TextMeshPro kullanýyorsan bu kütüphane þart

public class TypewriterEffect : MonoBehaviour
{
    [Header("Daktilo Ayarlarý")]
    public float typeSpeed = 0.03f; // Harflerin yazýlma hýzý (düþürdükçe hýzlanýr)

    private string fullText;
    private TextMeshProUGUI textComponent;
    private bool isFirstTime = true; // Sadece ilk açýlýþta çalýþmasý için kontrol

    void Awake()
    {
        // Scriptin baðlý olduðu Text objesini bul
        textComponent = GetComponent<TextMeshProUGUI>();

        // Inspector'a önceden yazdýðýn asýl metni hafýzaya al
        fullText = textComponent.text;
    }

    // Bu fonksiyon obje (veya baðlý olduðu panel) SetActive(true) olduðunda otomatik çalýþýr!
    void OnEnable()
    {
        if (isFirstTime)
        {
            // Ýlk açýlýþsa daktilo animasyonunu baþlat
            StartCoroutine(TypeText());
        }
        else
        {
            // Daha önce yazýldýysa direkt tam halini ekrana bas
            textComponent.text = fullText;
        }
    }

    IEnumerator TypeText()
    {
        isFirstTime = false; // Bir kere baþladýðýnda bunu hemen false yapýyoruz
        textComponent.text = ""; // Ekranda görünen yazýyý sýfýrla

        // Hafýzadaki metnin harflerini tek tek dolaþ ve ekrana ekle
        foreach (char c in fullText)
        {
            textComponent.text += c;
            yield return new WaitForSeconds(typeSpeed); // Belirlediðimiz süre kadar bekle
        }
    }
}