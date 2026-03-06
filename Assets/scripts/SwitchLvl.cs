using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SwitchLvl : MonoBehaviour
{
    public void LoadOnclick()
    {
        SceneManager.LoadScene("School");
    }
}
