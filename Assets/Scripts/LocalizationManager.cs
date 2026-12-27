using System.Collections.Generic;
using UnityEngine;
public class LocalizationManager : MonoBehaviour {
    public static LocalizationManager Instance { get; private set; }
    public string Locale { get; private set; } = "en";
    readonly Dictionary<string,string> strings = new Dictionary<string,string>();
    void Awake(){ if(Instance!=null){Destroy(gameObject);return;} Instance=this; DontDestroyOnLoad(gameObject); }
    public void SetLocale(string locale){ Locale=locale; strings.Clear(); foreach(var file in Resources.LoadAll<TextAsset>("Localization/"+locale)){ var data=JsonUtility.FromJson<LocalizationChunk>(file.text); if(data==null||data.entries==null) continue; foreach(var pair in data.entries) strings[pair.key]=pair.value; } }
    public string Get(string key){return strings.TryGetValue(key,out var value)?value:key;}
    [System.Serializable] class LocalizationChunk { public Entry[] entries; }
    [System.Serializable] class Entry { public string key; public string value; }
}