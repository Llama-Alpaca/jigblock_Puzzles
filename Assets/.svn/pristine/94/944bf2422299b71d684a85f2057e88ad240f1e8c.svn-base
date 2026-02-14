using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class BottomTabs : MonoBehaviour
{
    [SerializeField] private RectTransform tab1;
    [SerializeField] private RectTransform tab2;
    [SerializeField] private float tabHeight = 100f;

    private GameObject GalleryTab;
    private GameObject MyTab;

    private bool isGallery = true;

    private void Start()
    {
        GalleryTab = GameObject.Find("GalleryTab");
        MyTab = GameObject.Find("MyTab");

        MyTab.SetActive(false);
        GalleryTab.SetActive(true);

        // 屏幕最下方中心
        tab1.anchorMin = new Vector2(0 / 2f, 0);
        tab2.anchorMin = new Vector2(1 / 2f, 0);
        tab1.anchorMax = new Vector2(1 / 2f, 0);
        tab2.anchorMax = new Vector2(2 / 2f, 0);
        tab1.pivot = new Vector2(0.5f, 0);
        tab2.pivot = new Vector2(0.5f, 0);
        tab1.anchoredPosition = Vector2.zero;
        tab2.anchoredPosition = Vector2.zero;
        tab1.sizeDelta = new Vector2(0f, tabHeight);
        tab2.sizeDelta = new Vector2(0f, tabHeight);

        tab1.GetComponent<Button>().onClick.AddListener(() => GoToGallery());
        tab2.GetComponent<Button>().onClick.AddListener(() => GoToMyPhotos());
    }

    private void GoToGallery()
    {
        if (isGallery) return;
        else
        {
            isGallery = true;
            MyTab.SetActive(false);
            GalleryTab.SetActive(true);
        }
    }

    private void GoToMyPhotos()
    {
        if (!isGallery) return;
        else
        {
            isGallery = false;
            GalleryTab.SetActive(false);
            MyTab.SetActive(true);
        }
    }
}