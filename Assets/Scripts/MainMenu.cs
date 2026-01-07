using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // دالة زر اللعب
    public void PlayGame()
    {
        // هنا نطلب منه تحميل المرحلة الأولى
        // تأكد أن اسم مرحلتك هو SampleScene (كما رأيت في صورك السابقة)
        SceneManager.LoadScene("SampleScene");
    }

    // دالة زر الخروج
    public void QuitGame()
    {
        Debug.Log("تم الخروج من اللعبة!"); // رسالة لنعرف أن الزر يعمل في المحرر
        Application.Quit(); // هذا الأمر يغلق اللعبة الحقيقية (بعد التصدير)
    }
}