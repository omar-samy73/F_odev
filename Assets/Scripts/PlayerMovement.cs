using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{

    // 1. أماكن نضع فيها ملفات الصوت في الـ Inspector
    [Header("Audio Clips")]
    public AudioClip walkSound; // صوت المشي
    public AudioClip coinSound; // صوت العملة
    public AudioClip winSound;  // صوت الفوز
    public AudioClip deathSound;// صوت الموت
    public AudioClip damage;
    AudioSource audioSource; // المكون الذي يشغل الأصوات

    public float speed = 5f;
    public float jumpForce = 10f;
    public LayerMask groundLayer;
    public Transform feetPos;
    public int maxHealth = 3; // عدد القلوب الكلي
    private int currentHealth; // عدد القلوب الحالي

    // بدل المسافة، سنستخدم أبعاد المربع (العرض والارتفاع)
    public Vector2 boxSize = new Vector2(1f, 0.1f);
    private SpriteRenderer sprite;

    private Rigidbody2D rb;
    int b = 0;
    private Animator anim;
    private float moveInput;
    private bool isGrounded;
    private float defaultScaleX;
    public GameObject winText;
    public TextMeshProUGUI CoinsScore;
    public TextMeshProUGUI healthText;
    private bool levelFinished = false; // (جديد) متغير يمنع الحركة عند الفوز
    private bool isDead = false;

    void Start()
    {
        // جلب مكون الصوت تلقائياً
        audioSource = GetComponent<AudioSource>();

        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        // حفظنا حجم اللاعب الحالي عند تشغيل اللعبة
        defaultScaleX = transform.localScale.x;
        currentHealth = maxHealth;
        UpdateHealthUI();
        sprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // إذا كان اللاعب ميتاً أو أنهى المرحلة، لا تفعل شيئاً
        if (isDead || levelFinished) return;
        moveInput = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);

        HandleFootsteps(); // استدعاء دالة المشي

        // --- التغيير هنا: استخدام المربع بدلاً من الدائرة ---
        // نقوم برسم مربع وهمي ونفحص هل يلمس الأرض
        isGrounded = Physics2D.OverlapBox(feetPos.position, boxSize, 0f, groundLayer);
        // إرسال حالة ملامسة الأرض إلى الأنيميتور
        anim.SetBool("IsGrounded", isGrounded);
        // ------------------------------------------------

        if (Input.GetKeyDown(KeyCode.V) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        if (moveInput > 0)
            transform.localScale = new Vector3(Mathf.Abs(defaultScaleX), transform.localScale.y, transform.localScale.z);
        else if (moveInput < 0)
            transform.localScale = new Vector3(-Mathf.Abs(defaultScaleX), transform.localScale.y, transform.localScale.z);

        if (moveInput != 0) anim.SetBool("IsRunning", true);
        else anim.SetBool("IsRunning", false);

        // إذا نزل اللاعب تحت ارتفاع -10 (أو أي رقم تراه مناسباً للهاوية)
        if (transform.position.y < -26f)
        {
            Die();

        }
    }

    // دالة خاصة للتحكم في صوت الخطوات
    void HandleFootsteps()
    {
        // فحص هل اللاعب يضغط على أزرار الحركة؟
        if (Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0)
        {
            // إذا كان يتحرك، والصوت لا يعمل حالياً -> شغله
            if (!audioSource.isPlaying)
            {
                audioSource.clip = walkSound;
                audioSource.Play();
            }
        }
        else
        {
            // إذا توقف عن الحركة، وكان صوت المشي يعمل -> أوقفه
            // الشرط الثاني مهم لكي لا نوقف أصوات الكوين أو الفوز بالخطأ
            if (audioSource.isPlaying && audioSource.clip == walkSound)
            {
                audioSource.Stop();
            }
        }
    }


    // هذه الدالة تعمل عندما يدخل اللاعب في منطقة الـ Trigger (الصبارة)
    private void OnTriggerEnter2D(Collider2D collision)
    {


        // إذا لمسنا الصبارة
        if (collision.CompareTag("Cactus"))
        {
            audioSource.PlayOneShot(damage);
            TakeDamage(1); // انقص 1 من الحياة
        }

        // --- (جديد) كود الفوز ---
        if (collision.CompareTag("Finish"))
        {
            audioSource.Stop(); // إيقاف صوت المشي
            audioSource.PlayOneShot(winSound);
            WinLevel();
        }

        if (collision.CompareTag("coin"))
        {
            audioSource.PlayOneShot(coinSound);
            TakeCoin();
            Destroy(collision.gameObject);

        }


    }

    void TakeCoin()
   {
        b++;
        UpdatScore(b);


    }



    void WinLevel()
    {
        if (levelFinished) return;
        levelFinished = true;

        // إيقاف اللاعب
        rb.linearVelocity = Vector2.zero;
        anim.SetBool("IsRunning", false);

        // إظهار رسالة الفوز
        if (winText != null)
        {
            winText.SetActive(true);
        }
    }

    // دالة لإنقاص الصحة
    void TakeDamage(int damage)
    {
        // إذا كان ميتاً بالفعل، لا تنقص الصحة مرة أخرى
        if (isDead) return;
        currentHealth -= damage;
        Debug.Log("Ouch! Health is now: " + currentHealth); // رسالة في الكونسول للتأكد
        UpdateHealthUI(); // تحديث الرقم على الشاشة
        StartCoroutine(FlashColor());

        // إذا انتهت الحياة، أعد المرحلة

        if (currentHealth <= 0)
        {
            Die(); // شغل دالة الموت
        }
    }

    // --- (جديد) دالة الوميض ---
    IEnumerator FlashColor()
    {
        // 1. تغيير اللون للأحمر
        sprite.color = Color.red;

        // 2. الانتظار لمدة 0.1 ثانية (جزء صغير جداً من الثانية)
        yield return new WaitForSeconds(0.1f);

        // 3. إعادة اللون للأبيض (اللون الطبيعي للصورة)
        sprite.color = Color.white;
    }

    // --- (جديد) دالة الموت ---
    void Die()
    {
        if (isDead) return; // لضمان عدم تكرار الموت
        isDead = true;
        audioSource.Stop();
        audioSource.PlayOneShot(deathSound);
        anim.SetBool("IsGrounded", true);
        anim.SetBool("IsRunning", false);
        // 1. تشغيل أنيميشن الموت
        anim.Play("Death");

        // 2. إيقاف حركة اللاعب تماماً
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static; // يثبت اللاعب مكانه حتى لا يقع

        // 3. تأخير إعادة المرحلة لمدة 1.5 ثانية (عدل الرقم حسب طول الأنيميشن عندك)
        Invoke("RestartLevel", 1f);
    }

    // دالة إعادة المرحلة
    void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    void UpdatScore(int score)
    {
        if (CoinsScore != null)
        {
            CoinsScore.text = score.ToString();
        }
    }
    void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = currentHealth.ToString();
        }
    }





    // هذا الكود لرسم المربع الأحمر في الشاشة لتستطيع ضبط حجمه
    void OnDrawGizmosSelected()
    {
        if (feetPos == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(feetPos.position, boxSize);
    }
}