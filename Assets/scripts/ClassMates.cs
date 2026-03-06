using UnityEngine;

public abstract class Classmate : MonoBehaviour, IInteractable
{
    [Header("Classmate Info")]
    public string classmateName = "Student";
    public bool hasGivenAnswer = false;
    public abstract void Interact(PlayerController player);
    public abstract string GetProximityMessage(PlayerController player);
    protected void GiveAnswer()
    {
        hasGivenAnswer = true;
        SoundManager.Instance.PlayItemGiven();
        GameManager.Instance.SetSpeech("Got answer from " + classmateName, Color.black);
        GameManager.Instance.CollectAnswer();
    }
}
