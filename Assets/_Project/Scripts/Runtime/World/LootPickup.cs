using UnityEngine;

namespace AtramMag
{
    /// <summary>Material soltado por un enemigo. Se recoge automáticamente al acercarse.</summary>
    public class LootPickup : MonoBehaviour
    {
        public string itemId; public int count;
        float _t;
        const float PickupRadius = 2.2f;

        public static void Spawn(string itemId, int count, Vector3 pos)
        {
            var def = GameServices.Db.Item(itemId);
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "Loot_" + itemId;
            Destroy(go.GetComponent<Collider>());
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * 0.35f;
            go.GetComponent<Renderer>().sharedMaterial = PlaceholderVisuals.Lit(def != null ? def.iconColor : Color.white);
            var l = go.AddComponent<LootPickup>(); l.itemId = itemId; l.count = count;
        }

        void Update()
        {
            _t += Time.deltaTime;
            transform.Rotate(0f, 120f * Time.deltaTime, 0f);
            var p = GameServices.Player; if (p == null) return;
            Vector3 target = p.transform.position + Vector3.up;
            float d = Vector3.Distance(transform.position, target);
            if (_t > 0.4f && d < PickupRadius * 2f) transform.position = Vector3.MoveTowards(transform.position, target, 10f * Time.deltaTime);
            if (_t > 0.4f && d < 0.8f)
            {
                int left = GameServices.Inventory.Add(itemId, count);
                GameServices.Audio?.PlaySfx(SfxId.Pickup);
                if (left <= 0) Destroy(gameObject); else { count = left; _t = -2f; }
            }
        }
    }
}
