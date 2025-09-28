using UnityEngine;

public interface IInteractable
{
    public void Interact(PlayerEntity player);
    public void SetInteraction(PlayerEntity player);
    public int interactionRange { get; }
    public void SpawnPopup(PlayerEntity player);
}
