using UnityEngine;

public class CameraShake : MonoBehaviour
{
    // متغيرات قابلة للتعديل من محرر يونتي
    [Header("Shake Settings")]
    public float shakeIntensity = 0.1f; // شدة الاهتزاز
    public float shakeFrequency = 5f;   // سرعة/تردد الاهتزاز

    private Vector3 initialLocalPosition; // الموقع الأصلي للكاميرا
    private bool isShaking = false;

    void Start()
    {
        // حفظ الموقع الأصلي للكاميرا عند بدء اللعبة
        initialLocalPosition = transform.localPosition;
    }

    void Update()
    {
        if (isShaking)
        {
            Shake();
        }
        else
        {
            // إعادة الكاميرا إلى مكانها الأصلي بسلاسة عند التوقف
            transform.localPosition = Vector3.Lerp(transform.localPosition, initialLocalPosition, Time.deltaTime * 5f);
        }
    }

    private void Shake()
    {
        // استخدام Perlin Noise لإنشاء حركة عشوائية سلسة
        float offsetX = Mathf.PerlinNoise(Time.time * shakeFrequency, 0) * 2 - 1;
        float offsetY = Mathf.PerlinNoise(0, Time.time * shakeFrequency) * 2 - 1;

        // تطبيق الاهتزاز على الموقع الأصلي
        Vector3 shakeOffset = new Vector3(offsetX, offsetY, 0) * shakeIntensity;
        transform.localPosition = initialLocalPosition + shakeOffset;
    }

    // دالة لتشغيل الاهتزاز
    public void StartShake()
    {
        isShaking = true;
    }

    // دالة لإيقاف الاهتزاز
    public void StopShake()
    {
        isShaking = false;
    }
}