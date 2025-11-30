using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public List<string> items = new List<string>(); // القائمة التي تخزن أسماء العناصر
    public int inventorySpace = 4; // عدد الفتحات الإجمالي

    // حدث لإعلام الواجهة الرسومية عند التغيير
    public delegate void OnInventoryChanged();
    public OnInventoryChanged onInventoryChangedCallback; // <-- التصحيح هنا

    void Start()
    {
        // تهيئة المخزون بفتحات فارغة عند بدء اللعبة
        // نستخدم "null" لتمثيل الفتحة الفارغة
        for (int i = 0; i < inventorySpace; i++)
        {
            items.Add(null);
        }
    }

    // دالة لإضافة عنصر إلى أول فتحة فارغة
    public bool Add(string itemName)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] == null)
            {
                items[i] = itemName;

                // إطلاق الحدث لإعلام الواجهة بالتحديث
                if (onInventoryChangedCallback != null)
                {
                    onInventoryChangedCallback.Invoke();
                }
                Debug.Log(itemName + " تمت إضافته إلى الفتحة " + (i + 1));
                return true; // نجح الإضافة
            }
        }

        Debug.LogWarning("المخزون ممتلئ!");
        return false; // فشل في الإضافة
    }

    // دالة للحصول على اسم العنصر في فتحة معينة
    public string GetItemAt(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < items.Count)
        {
            return items[slotIndex];
        }
        return null; // فتحة غير موجودة
    }
    
    // دالة لإزالة عنصر من فتحة معينة (ستكون مفيدة لاحقًا)
    public void RemoveItemAt(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < items.Count)
        {
            items[slotIndex] = null;
            if (onInventoryChangedCallback != null)
            {
                onInventoryChangedCallback.Invoke();
            }
        }
    }
}