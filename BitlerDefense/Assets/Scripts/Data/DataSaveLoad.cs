using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DataSaveLoad : MonoBehaviour
{
    private string SaveFile;
    void Awake()
    {
        SaveFile = "saveData"+SceneManager.GetActiveScene().name+".json";
    }

    private string GetFilePath()
    {
#if UNITY_EDITOR
        return SaveFile;
#else
        return Path.Combine(Application.persistentDataPath, SaveFile);
#endif
    }

    public bool HasSave(){
        return File.Exists(GetFilePath());
    }

    public void Save(SaveData data)
    {
        File.WriteAllText(GetFilePath(), JsonUtility.ToJson(data, true));
    }
    public SaveData Load()
    {
        return JsonUtility.FromJson<SaveData>(File.ReadAllText(GetFilePath()));
    }
    public void Delete() 
    { 
        if (HasSave())
        {
            File.Delete(GetFilePath()); 
        } 
    }
}

