using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Punto de recolección ambiental que reaparece tras un tiempo (GDD VI.1). Opcional: recolección única persistente
    /// (<see cref="onceFlag"/>, p. ej. documentos de misión) y visibilidad condicionada (<see cref="requiredFlag"/>).
    /// </summary>
    public class ResourceNode : Interactable
    {
        public string itemId;
        public int amount = 1;
        public float respawnTime = 15f;
        [Tooltip("Recolección única: se guarda esta bandera y el punto no vuelve a aparecer")] public string onceFlag;
        [Tooltip("Solo aparece con esta bandera activa (p. ej. misión aceptada)")] public string requiredFlag;
        [Tooltip("Texto alternativo del aviso (vacío = Recoger <objeto>)")] public string promptOverride;
        float _readyAt;
        Renderer[] _r;

        void Start() { _r = GetComponentsInChildren<Renderer>(); }

        bool Available =>
            (string.IsNullOrEmpty(onceFlag) || !GameServices.Flags.Has(onceFlag)) &&
            (string.IsNullOrEmpty(requiredFlag) || GameServices.Flags.Has(requiredFlag));

        public override bool CanInteract => Time.time >= _readyAt && Available;
        public override string Prompt => string.IsNullOrEmpty(promptOverride) ? $"Recoger {GameServices.Db.ItemName(itemId)}" : promptOverride;

        public override void Interact()
        {
            int left = GameServices.Inventory.Add(itemId, amount);
            if (left >= amount) return;
            GameServices.Audio?.PlaySfx(SfxId.Pickup);
            if (!string.IsNullOrEmpty(onceFlag)) GameServices.Flags.Set(onceFlag);
            _readyAt = Time.time + respawnTime;
        }

        void Update()
        {
            bool show = CanInteract;
            if (_r != null) foreach (var r in _r) if (r != null) r.enabled = show;
        }
    }
}
