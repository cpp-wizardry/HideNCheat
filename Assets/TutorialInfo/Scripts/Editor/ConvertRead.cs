using System.Globalization;
using UnityEditor;
using UnityEngine;

public class ConvertRead : MonoBehaviour
{

    static void OnEnableAll()
    {
        string[] guids = AssetDatabase.FindAssets("t:Model");

        int x = 0;

        foreach (string guid in guids)
        {

            string path = AssetDatabase.GUIDToAssetPath(guid);
            ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer != null && !importer.isReadable)
            {
                importer.isReadable = true;
                importer.SaveAndReimport();
                x++;
                Debug.Log("enbled it successfuly" + importer.name);
            }
        }
    }
}
