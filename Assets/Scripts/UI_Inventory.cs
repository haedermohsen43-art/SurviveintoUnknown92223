using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UI_Inventory : MonoBehaviour
{
    [Header("Inventory References")]
    public Inventory inventory;
    public Transform holdPoint;

    [Header("Slot Selection Settings")]
    public List<GameObject> slotPrefabs;
    public Color selectedColor = Color.red;
    public Color normalColor = Color.white;

    [Header("Drop Settings")]
    public float throwForce = 10f;

    private int selectedSlotIndex = 0;
    private GameObject currentlyHeldObject;

    void Start()
    {
        // التأكد من أن كل شيء جاهز عند البدء
        inventory.onInventoryChangedCallback += OnInventoryChanged;
        UpdateSlotSelection(); // تحديد الفتحة الأولى
        RefreshHeldItem();      // إظهار العنصر في الفتحة الأولى
    }

    void Update()
    {
        HandleSlotSelectionInput();
        
        if (Input.GetKeyDown(KeyCode.Q))
        {
            DropCurrentItem();
        }
    }

    // يتم استدعاؤها عند تغير محتويات المخزون (إضافة أو إزالة عنصر)
    private void OnInventoryChanged()
    {
        UpdateInventoryUI();
    }

    private void HandleSlotSelectionInput()
    {
        int previousSelectedSlot = selectedSlotIndex;

        // --- التحكم بالأرقام ---
        if (Input.GetKeyDown(KeyCode.Alpha1)) { selectedSlotIndex = 0; Debug.Log("تم اختيار الفتحة 1"); }
        else if (Input.GetKeyDown(KeyCode.Alpha2)) { selectedSlotIndex = 1; Debug.Log("تم اختيار الفتحة 2"); }
        else if (Input.GetKeyDown(KeyCode.Alpha3)) { selectedSlotIndex = 2; Debug.Log("تم اختيار الفتحة 3"); }
        else if (Input.GetKeyDown(KeyCode.Alpha4)) { selectedSlotIndex = 3; Debug.Log("تم اختيار الفتحة 4"); }

        // --- التحكم بعجلة الماوس (تم تصحيح الاتجاه) ---
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll > 0f) // التمرير للأعلى ينتقل للفتحة التالية
        {
            selectedSlotIndex++;
            Debug.Log("التمرير للأعلى");
        }
        else if (scroll < 0f) // التمرير للأسفل ينتقل للفتحة السابقة
        {
            selectedSlotIndex--;
            Debug.Log("التمرير للأسفل");
        }

        // --- التفاف الفتحات ---
        if (selectedSlotIndex < 0) selectedSlotIndex = slotPrefabs.Count - 1;
        if (selectedSlotIndex >= slotPrefabs.Count) selectedSlotIndex = 0;

        // إذا تغيرت الفتحة المحددة، قم بتحديث الواجهة واليد
        if (previousSelectedSlot != selectedSlotIndex)
        {
            UpdateSlotSelection();
            RefreshHeldItem();
        }
    }

    public void SelectSlot(int index)
    {
        selectedSlotIndex = index;
        UpdateSlotSelection();
        RefreshHeldItem();
    }

    // الدالة التي تحدث المشكلة: إظهار العنصر في اليد
    private void RefreshHeldItem()
    {
        // تدمير العنصر الحالي أولاً إذا كان موجودًا
        if (currentlyHeldObject != null)
        {
            Destroy(currentlyHeldObject);
            currentlyHeldObject = null; // مهم جدًا: تفريغ المتغير بعد التدمير
        }

        string itemNameToHold = inventory.GetItemAt(selectedSlotIndex);

        if (!string.IsNullOrEmpty(itemNameToHold))
        {
            Debug.Log("محاولة إظهار العنصر في اليد: " + itemNameToHold);
            GameObject itemPrefab = Resources.Load<GameObject>(itemNameToHold);
            if (itemPrefab != null)
            {
                currentlyHeldObject = Instantiate(itemPrefab, holdPoint);
                currentlyHeldObject.transform.localPosition = Vector3.zero;
                currentlyHeldObject.transform.localRotation = Quaternion.identity;
                
                Rigidbody rb = currentlyHeldObject.GetComponent<Rigidbody>();
                if (rb != null) rb.isKinematic = true;
            }
            else
            {
                Debug.LogError("خطأ: لم يتم العثور على Prefab باسم " + itemNameToHold + " في مجلد Resources!");
            }
        }
    }

    // الدالة التي تحدث المشكلة: رمي العنصر
    private void DropCurrentItem()
    {
        if (currentlyHeldObject == null) return;

        Debug.Log("محاولة رمي العنصر...");

        // 1. قم بتفريغ المتغير أولاً لمنع `RefreshHeldItem` من تدمير العنصر
        GameObject objectToDrop = currentlyHeldObject;
        currentlyHeldObject = null;

        // 2. قم بمعالجة الفيزياء للكائن الذي سيتم إسقاطه
        Rigidbody rb = objectToDrop.GetComponent<Rigidbody>();
        if (rb != null)
        {
            objectToDrop.transform.parent = null;
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.AddForce(Camera.main.transform.forward * throwForce, ForceMode.Impulse);
        }

        // 3. قم بإزالة العنصر من بيانات المخزون (هذا سيقوم بتحديث واجهة المستخدم)
        inventory.RemoveItemAt(selectedSlotIndex);
    }

    private void UpdateSlotSelection()
    {
        for (int i = 0; i < slotPrefabs.Count; i++)
        {
            Image backgroundImage = slotPrefabs[i].GetComponent<Image>();
            if (backgroundImage != null)
            {
                backgroundImage.color = (i == selectedSlotIndex) ? selectedColor : normalColor;
            }
        }
    }

    private void UpdateInventoryUI()
    {
        for (int i = 0; i < slotPrefabs.Count; i++)
        {
            Transform iconTransform = slotPrefabs[i].transform.Find("Icon");
            if (iconTransform != null)
            {
                Image iconImage = iconTransform.GetComponent<Image>();
                string itemName = inventory.GetItemAt(i);
                
                if (!string.IsNullOrEmpty(itemName))
                {
                    iconImage.enabled = true;
                }
                else
                {
                    iconImage.enabled = false;
                }
            }
        }
    }
}