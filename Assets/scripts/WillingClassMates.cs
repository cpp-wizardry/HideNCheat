using UnityEngine;

public class WillingClassmate : Classmate
{
    public override void Interact(PlayerController player)
    {
        if (!hasGivenAnswer)
        {
            GiveAnswer();
            GameManager.Instance.SetSpeech(classmateName + ": Here is the anwser my friend. Next time we'll study together", Color.black);
        }
        else
        {
            GameManager.Instance.SetSpeech(classmateName + " has already given you their answer.", Color.black);
        }
    }
    public override string GetProximityMessage(PlayerController player)
    => "Press E to interact with " + classmateName;
}
