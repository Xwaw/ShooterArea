using Game.Systems.Inventory.Pickups;
using UnityEngine;

public class PickupRender : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private PickupController _pickupLogic;

    private void Awake()
    {
        if (_pickupLogic == null) return;
        if (_spriteRenderer == null) return;

        _spriteRenderer.sprite = _pickupLogic.ItemData.Icon;
    }
}
