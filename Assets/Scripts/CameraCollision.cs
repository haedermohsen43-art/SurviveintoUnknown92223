using UnityEngine;

public class CameraCollision : MonoBehaviour
{
    [Header("Collision Settings")]
    public Transform playerTransform; // مرجع إلى موقع اللاعب
    public float minDistance = 0.5f;  // أقرب مسافة يمكن أن تقترب منها الكاميرا من اللاعب
    public float maxDistance = 3f;    // المسافة الافتراضية بين الكاميرا واللاعب
    public float smoothSpeed = 10f;   // مدى سلاسة حركة الكاميرا عند الاقتراب أو الابتعاد
    public LayerMask obstacleLayer;  // الطبقات التي تعتبر عوائق (الجدران، إلخ)

    private Vector3 direction;
    private float currentDistance;

    void Start()
    {
        // ضبط المسافة الحالية على المسافة القصوى في البداية
        currentDistance = maxDistance;
    }

    void LateUpdate()
    {
        // حساب الاتجاه من اللاعب إلى الكاميرا
        direction = transform.position - playerTransform.position;
        direction.Normalize();

        // التحقق من وجود عائق باستخدام SphereCast (أفضل من Raycast للكاميرا)
        // نطلق شعاعًا كرويًا من اللاعب باتجاه الكاميرا
        if (Physics.SphereCast(playerTransform.position, 0.2f, direction, out RaycastHit hit, maxDistance, obstacleLayer))
        {
            // إذا وجد عائق، اضبط المسافة الحالية ليكون أقرب مسافة ممكنة قبل الاصطدام
            currentDistance = Mathf.Min(hit.distance, maxDistance);
        }
        else
        {
            // إذا لم يكن هناك عائق، عد ببطء إلى المسافة القصوى
            currentDistance = Mathf.Lerp(currentDistance, maxDistance, Time.deltaTime * smoothSpeed);
        }

        // تأكد من أن الكاميرا لا تقترب أكثر من المسافة الدنيا
        currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);

        // تطبيق الموقع الجديد للكاميرا بسلاسة
        Vector3 desiredPosition = playerTransform.position + direction * currentDistance;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * smoothSpeed);
    }
}