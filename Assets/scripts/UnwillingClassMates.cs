using System.Data;
using UnityEngine;

public class UnwillingClassmate : Classmate
{
    [Header("Stealth Settings")]
    public float detectionAngle = 120f;
    public float detectionRange = 2f;
    public float stealTime = 3f; 

    [Header("Look Direction")]
    public Vector3 lookDirection = Vector3.forward;
    public float lookChangeInterval = 3f;

    private float currentStealProgress = 0f;
    private bool playerBehind = false;
    private float nextLookChangeTime;

    private void Start()
    {
        nextLookChangeTime = Time.time + lookChangeInterval;
    }

    private void Update()
    {
        if (hasGivenAnswer)
            return;

        if (Time.time >= nextLookChangeTime)
        {
            ChangeLookDirection();
            nextLookChangeTime = Time.time + lookChangeInterval;
        }

        CheckPlayerPosition();

        if (playerBehind)
        {
            currentStealProgress += Time.deltaTime;

            if (currentStealProgress >= stealTime)
            {
                GiveAnswer();
                GameManager.Instance.SetSpeech("Successfully stole answer from " + classmateName + "!", Color.darkGreen);
            }
        }
        else
        {
            currentStealProgress = Mathf.Max(0, currentStealProgress - Time.deltaTime * 2);
        }
    }

    private void CheckPlayerPosition()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            playerBehind = false;
            return;
        }

        Vector3 toPlayer = player.transform.position - transform.position;
        float distance = toPlayer.magnitude;

        if (distance > detectionRange)
        {
            playerBehind = false;
            return;
        }
        float angle = Vector3.Angle(-lookDirection, toPlayer.normalized);

        if (angle < detectionAngle / 2)
        {
            playerBehind = true;
        }
        else if (angle > 180 - detectionAngle / 2)
        {
            SoundManager.Instance.PlayStudentCaught();
            GameManager.Instance.SetSpeech(classmateName + " caught you looking!",Color.red);
            currentStealProgress = 0;
            playerBehind = false;
        }
        else
        {
            playerBehind = false;
        }
    }

    private void ChangeLookDirection()
    {
        int random = Random.Range(0, 4);
        switch (random)
        {
            case 0: lookDirection = Vector3.forward; break;
            case 1: lookDirection = Vector3.back; break;    
            case 2: lookDirection = Vector3.left; break;
            case 3: lookDirection = Vector3.right; break;
        }

        transform.rotation = Quaternion.LookRotation(lookDirection);
    }


    public override void Interact(PlayerController player)
    {
        if (hasGivenAnswer)
        {
            GameManager.Instance.SetSpeech("You already got the answer from " + classmateName, Color.black);
        }
        else
        {
            SoundManager.Instance.PlayStudentCopying();
            GameManager.Instance.SetSpeech("Stay behind " + classmateName + " without being seen! Progress: " +
                      (currentStealProgress / stealTime * 100f).ToString("F0") + "%",Color.black);
        }
    }
    public override string GetProximityMessage(PlayerController player)
    => "Stay behind " + classmateName + " to steal their answer";

    public float GetStealProgress()
    {
        return currentStealProgress / stealTime;
    }
}