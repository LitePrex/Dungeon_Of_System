using UnityEngine;
using UnityEngine.UI; // Image (UI) kullanacaðýmýz için bu þart!
using System.Collections;

public class MapTeleporter : MonoBehaviour
{
    [Header("Baðlantýlar")]
    public TaskManager currentMapTaskManager;
    public Transform targetSpawnPoint;

    [Header("Geçiþ Efekti (Fade)")]
    public Image fadeImage; // 1. Adýmda oluþturduðumuz siyah ekran
    public float fadeDuration = 1f; // Kararma ve aydýnlanma süresi (1 saniye)

    [Header("Uyarý (Ýsteðe Baðlý)")]
    public GameObject warningMessageObj;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (currentMapTaskManager.AreAllTasksCompleted())
            {
                // Artýk anýnda ýþýnlamýyoruz, Kararma animasyonunu baþlatýyoruz!
                StartCoroutine(FadeAndTeleport(collision.transform));
            }
            else
            {
                if (warningMessageObj != null)
                {
                    warningMessageObj.SetActive(true);
                }
                Debug.Log("Geçiþ reddedildi. Henüz bitmeyen görevler var!");
            }
        }
    }

    // Ekran Kararma ve Iþýnlanma Animasyonu
    private IEnumerator FadeAndTeleport(Transform playerTransform)
    {
        // 1. EKRAN YAVAÞÇA KARARIR (Fade Out)
        fadeImage.raycastTarget = true; // Kararýrken oyuncunun bir yere týklamasýný engelle
        Color c = fadeImage.color;
        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            // Saydamlýðý (A) 0'dan 1'e doðru yavaþça artýrýyoruz
            c.a = Mathf.Clamp01(elapsedTime / fadeDuration);
            fadeImage.color = c;
            yield return null; // Bir sonraki kareyi bekle ki animasyon akýcý olsun
        }

        // 2. IÞINLANMA GERÇEKLEÞÝR (Ekran tam siyahken, kimse görmez!)
        playerTransform.position = targetSpawnPoint.position;
        Debug.Log("Oyuncu yeni haritaya ýþýnlandý!");

        // Ekran simsiyahken oyuncuyu hemen aydýnlatmak yerine yarým saniye bekletiyoruz (Sinematik etki)
        yield return new WaitForSeconds(0.5f);

        // 3. EKRAN YAVAÞÇA AYDINLANIR (Fade In)
        elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            // Saydamlýðý (A) 1'den 0'a doðru yavaþça düþürüyoruz
            c.a = 1f - Mathf.Clamp01(elapsedTime / fadeDuration);
            fadeImage.color = c;
            yield return null;
        }

        // Geçiþ bitti, týklamalarý tekrar serbest býrak
        fadeImage.raycastTarget = false;
    }
}