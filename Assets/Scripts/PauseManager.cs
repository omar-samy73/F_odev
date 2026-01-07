using UnityEngine;
using UnityEngine.SceneManagement; // ضروري للانتقال بين المشاهد

public class PauseManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject pausePanel; // المكان الذي سنربط فيه اللوحة المخفية

    // دالة إيقاف اللعبة
    public void PauseGame()
    {
        pausePanel.SetActive(true); // إظهار القائمة
        Time.timeScale = 0f; // تجميد الوقت تماماً (إيقاف اللعبة)
    }

    // دالة استكمال اللعب
    public void ResumeGame()
    {
        pausePanel.SetActive(false); // إخفاء القائمة
        Time.timeScale = 1f; // إعادة الوقت لسرعته الطبيعية
    }

    // دالة الذهاب للمنيو (سنستخدمها لاحقاً)
    public void GoToMenu()
    {
        Time.timeScale = 1f; // هام جداً: يجب إعادة الوقت للعمل قبل تغيير المشهد!

        // تأكد لاحقاً أن اسم مشهد المنيو هو "Menu"
        // حالياً سأجعلها تعيد نفس المرحلة لكي لا يحدث خطأ
        SceneManager.LoadScene("Menu");
    }
}