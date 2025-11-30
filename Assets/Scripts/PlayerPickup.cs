using UnityEngine;

public class PlayerPickup : MonoBehaviour
{
    [Header("Pickup Settings")]
    public float pickupRange = 3f;
    public Inventory inventory; // مرجع إلى نظام المخزون

    void Start()
    {
        // البحث عن سكربت المخزون في المشهد عند بدء اللعبة
        inventory = FindObjectOfType<Inventory>();
    }

    void Update()
    {
        // التحقق من ضغط زر الالتقاط (E)
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryPickupItem();
        }
    }

    void TryPickupItem()
    {
        // إطلاق شعاع من الكاميرا للأمام
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
        
        if (Physics.Raycast(ray, out RaycastHit hit, pickupRange))
        {
            // التحقق مما إذا كان المجسم الذي اصطدم به الشعاع يحمل وسم "Pickupable"
            if (hit.transform.CompareTag("Pickupable"))
            {
                string itemName = hit.transform.gameObject.name;

                // محاولة إضافة العنصر إلى المخزون
                if (inventory.Add(itemName))
                {
                    // إذا تمت الإضافة بنجاح، قم بتدمير العنصر من المشهد
                    Destroy(hit.transform.gameObject);
                }
            }
        }
    }
}