using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GalleryController : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public RecommendPhotos recommendPhotos;
    public PhotoList photoList;

    // 刷新设置
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private GameObject refreshIndicator;
    [SerializeField] private float refreshThreshold = 100f;
    private bool isRefreshing = false;
    private bool canRefresh = true;
    private Vector2 _pointerStartPos;

    private List<string> allImages = new();
    public bool ascending = true;

    private const string RECOMMEND_KEY = "recommend_images";


    void Awake()
    {
        LoadImages();
    }

    void LoadImages()
    {
        string dir = Application.streamingAssetsPath + "/预览图资源";
        allImages = new List<string>(Directory.GetFiles(dir, "*.jpg"));
    }

    // 新的一天刷新推荐图片
    public void RefreshRecommendPhotos()
    {
        if (IsNewDay())
        {
            SaveToday();
            List<string> randomFive = new(allImages);
            Shuffle(randomFive);
            randomFive = randomFive.GetRange(0, Mathf.Min(5, randomFive.Count));
            PlayerPrefs.SetString(RECOMMEND_KEY, string.Join(";", randomFive));
            PlayerPrefs.Save();
            recommendPhotos.SetImagePaths(randomFive);
        }
        else
        {
            string savedRecommendations = PlayerPrefs.GetString(RECOMMEND_KEY, "");
            List<string> randomFive = new List<string>(savedRecommendations.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries));
            recommendPhotos.SetImagePaths(randomFive);
        }
    }

    public void RefreshPhotoList()
    {
        List<string> list = new(allImages);
        if (!ascending) list.Reverse();
        photoList.imagePaths = list;
        photoList.Refresh();
    }

    bool IsNewDay()
    {
        string today = System.DateTime.Now.ToString("yyyyMMdd");
        return PlayerPrefs.GetString("last_date", "") != today;
    }

    void SaveToday()
    {
        PlayerPrefs.SetString("last_date", System.DateTime.Now.ToString("yyyyMMdd"));
        PlayerPrefs.Save();
    }

    void Shuffle(List<string> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int j = UnityEngine.Random.Range(i, list.Count);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _pointerStartPos = scrollRect.content.anchoredPosition;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (isRefreshing || !canRefresh) return;
        float pullDistance = _pointerStartPos.y - scrollRect.content.anchoredPosition.y;
        if (pullDistance <= refreshThreshold) 
        {
            scrollRect.content.anchoredPosition = Vector2.zero;
        }
        if (pullDistance > refreshThreshold && scrollRect.content.anchoredPosition.y < -refreshThreshold)
        {
            StartRefresh();
        }
    }

    void StartRefresh()
    {
        isRefreshing = true;
        //refreshIndicator.SetActive(true);
        ascending = !ascending;
        Invoke("OnRefreshComplete", 0.5f);
    }

    void OnRefreshComplete()
    {
        isRefreshing = false;
        //refreshIndicator.SetActive(false);
        canRefresh = false;

        scrollRect.content.anchoredPosition = Vector2.zero;
        RefreshRecommendPhotos();
        RefreshPhotoList();

        // 允许下次刷新
        Invoke("EnableRefresh", 0.5f);
    }

    void EnableRefresh()
    {
        canRefresh = true;
    }

    private void OnEnable()
    {
        RefreshRecommendPhotos();
        RefreshPhotoList();
    }

    private void OnDisable()
    {
    }
}
