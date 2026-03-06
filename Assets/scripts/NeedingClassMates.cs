using UnityEngine;

public class NeedingClassmate : Classmate
{
    [Header("Required Object")]
    public string requiredObjectName = "Eraser";
    public override string GetProximityMessage(PlayerController player)
    => player.HasObject(requiredObjectName)
        ? "Press E to give " + requiredObjectName + " to " + classmateName
        : classmateName + " needs a " + requiredObjectName;

    public override void Interact(PlayerController player)
    {
        if (hasGivenAnswer)
        {
            GameManager.Instance.SetSpeech(classmateName + " has already given you their answer.", Color.black);
            return;
        }

        if (player.HasObject(requiredObjectName))
        {

            GameManager.Instance.SetSpeech(classmateName + ": Thank you for the " + requiredObjectName + "!", Color.black);
            player.RemoveObject();
            GiveAnswer();
        }
        else
        {
            GameManager.Instance.SetSpeech(classmateName + " needs a " + requiredObjectName + " first!", Color.yellowGreen);
        }
    }
}