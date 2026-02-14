using UnityEngine;

public class GameDataManager : MonoBehaviour
{
    public static GameDataManager Instance;

    public Texture2D SelectedImage { get; private set; }
    public string SelectedImagePath { get; private set; }

    void Awake()
    {
        transform.SetParent(null); // 解除父级关系
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetSelectedImage(Texture2D image, string path)
    {
        SelectedImage = image;
        SelectedImagePath = path;
    }
}