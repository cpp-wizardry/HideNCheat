using UnityEngine;

public class CollectibleObject : MonoBehaviour, IInteractable
{
    public string objectName = "X";

    public void Interact(PlayerController player)
    {
        if (player.heldObject == null)
        {
            player.PickupObject(this);
        }
    }
    public string GetProximityMessage(PlayerController player)
    => "Press E to pick up " + objectName;
}
