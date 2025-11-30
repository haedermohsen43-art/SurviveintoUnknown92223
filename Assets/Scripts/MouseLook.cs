using UnityEngine;

public class MouseLook : MonoBehaviour
{
    public float mouseSensitivity = 100f;
    public float maxLookAngle = 80f;

    // المتغير الجديد للتحكم في عكس الماوس
    // القيمة الافتراضية هي false (غير معكوس)
    public bool invertY = false;

    private float xRotation = 0f;

    void Update()
    {
        // قراءة حركة الماوس العمودية
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // === التعديل الجديد هنا ===
        // تحقق مما إذا كان خيار العكس مفعلاً
        if (invertY)
        {
            // إذا كان مفعل، أضف قيمة mouseY (عكس السلوك الافتراضي)
            xRotation += mouseY;
        }
        else
        {
            // إذا كان معطلاً، اطرح قيمة mouseY (السلوك الافتراضي)
            xRotation -= mouseY;
        }
        // === نهاية التعديل ===

        // تقييد زاوية النظر العمودية بين قيمتين محددتين
        xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);

        // تطبيق الدوران العمودي على الكاميرا
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }
}