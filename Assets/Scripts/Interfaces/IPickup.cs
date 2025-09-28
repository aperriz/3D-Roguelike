using UnityEngine;

public interface IPickup : IInteractable
{
    public string PickupName { get; set; }
    public string PickupDescription { get; set; }
}
