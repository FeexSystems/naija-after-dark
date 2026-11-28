using UnityEngine;
using System.Collections.Generic;

namespace NAAD.Wardrobe
{
    /// <summary>
    /// ScriptableObject for wardrobe data.
    /// </summary>
    public class WardrobeData : ScriptableObject
    {
        public List<WardrobeItem> clothingItems = new List<WardrobeItem>();
    }

    /// <summary>
    /// Individual clothing item data.
    /// </summary>
    [System.Serializable]
    public class WardrobeItem
    {
        public string name;
        public GameObject prefab;
        public string category;
        public int price;
    }
}
