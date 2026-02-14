using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class MyController : MonoBehaviour
{
    public PhotoList likeList;
    public PhotoList dislikeList;

    private void OnEnable()
    {
        // item被点击出发
        ImageItem.OnPreferenceChangedGlobal += RefreshAllLists;
        
        RefreshAllLists();
    }

    private void OnDisable()
    {
        ImageItem.OnPreferenceChangedGlobal -= RefreshAllLists;
    }
    
    private void RefreshAllLists()
    {
        LoadLikeData();
        LoadDislikeData();
    }

    public void LoadLikeData()
    {
        LoadImages("like", likeList);
    }

    public void LoadDislikeData()
    {
        LoadImages("dislike", dislikeList);
    }

    void LoadImages(string key, PhotoList list)
    {
        string raw = PlayerPrefs.GetString($"{key}_images", "");
        if (string.IsNullOrEmpty(raw))
        {
            list.imagePaths = new List<string>();
        }
        else
        {
            string[] entries = raw.Split(';');
            List<string> validPaths = new List<string>();
            foreach (var entry in entries)
            {
                if (!string.IsNullOrEmpty(entry) && File.Exists(entry.Trim()))
                    validPaths.Add(entry.Trim());
            }
            list.imagePaths = validPaths;
        }
        list.Refresh();
    }
}