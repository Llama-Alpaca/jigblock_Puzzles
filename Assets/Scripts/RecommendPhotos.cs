using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class RecommendPhotos : MonoBehaviour, IBeginDragHandler, IEndDragHandler
{
    [Header("基本设置")]
    public GameObject itemPrefab;
    public float itemWidth = 384f;
    public float itemHeight = 384f;
    public float spacing = 30f;

    [Header("轮播设置")]
    public float autoScrollInterval = 5f;
    public float scrollDuration = 0.5f;
    public float dragThreshold = 50f;

    private ScrollRect scrollRect;
    private RectTransform viewport;
    private RectTransform content;
    private List<RectTransform> items = new List<RectTransform>();
    private List<string> imagePaths = new List<string>();
    private int currentIndex = 0;
    private bool isDragging = false;
    private float autoScrollTimer = 0f;
    private bool isAnimating = false;
    private Vector2 dragStartPos;

    private void Awake()
    {
        scrollRect = GetComponent<ScrollRect>();
        viewport = scrollRect.viewport;
        content = scrollRect.content;
        InitializeScrollView();
    }

    // 初始化ScrollView
    private void InitializeScrollView()
    {
        scrollRect.horizontal = true;
        scrollRect.vertical = false;
        scrollRect.inertia = false;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;

        content.anchorMin = new Vector2(0.5f, 0.5f);
        content.anchorMax = new Vector2(0.5f, 0.5f);
        content.pivot = new Vector2(0.5f, 0.5f);

        float contentWidth = (itemWidth + spacing) * 3;
        content.sizeDelta = new Vector2(contentWidth, itemHeight);

        for (int i = 0; i < 3; i++)
        {
            GameObject item = Instantiate(itemPrefab, content);
            RectTransform rt = item.GetComponent<RectTransform>();
            SetupItemTransform(rt);
            items.Add(rt);

            // 左-1、中0、右1
            float xPos = (i - 1) * (itemWidth + spacing);
            rt.anchoredPosition = new Vector2(xPos, 0);
        }

        // 初始位置居中
        CenterToCurrentItem();
    }

    private void SetupItemTransform(RectTransform rt)
    {
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(itemWidth, itemHeight);
    }

    public void SetImagePaths(List<string> paths)
    {
        imagePaths = paths;
        if (imagePaths.Count > 0)
        {
            ResetItems();
            RefreshAllItems();
        }
    }

    private void ResetItems()
    {
        currentIndex = 0;
        CenterToCurrentItem();
        RefreshAllItems();
    }

    private void RefreshAllItems()
    {
        if (imagePaths.Count == 0) return;

        for (int i = 0; i < items.Count; i++)
        {
            int pathIndex = GetImageIndexForItem(i);
            var item = items[i].GetComponent<ImageItem>();
            item.SetImage(imagePaths[pathIndex]);
            item.UpdateButtonStates();
        }
    }

    private int GetImageIndexForItem(int itemIndex)
    {
        if (itemIndex == 0)
            return (currentIndex - 1 + imagePaths.Count) % imagePaths.Count;

        if (itemIndex == 2)
            return (currentIndex + 1) % imagePaths.Count;

        return currentIndex;
    }

    private void CenterToCurrentItem()
    {
        content.anchoredPosition = Vector2.zero;
    }

    private void Update()
    {
        if (!isDragging && !isAnimating && imagePaths.Count > 1)
        {
            autoScrollTimer += Time.deltaTime;
            if (autoScrollTimer >= autoScrollInterval)
            {
                autoScrollTimer = 0f;
                ScrollToNext();
            }
        }
    }

    private void ScrollToNext()
    {
        currentIndex = (currentIndex + 1) % imagePaths.Count;
        StartCoroutine(SmoothScroll(Vector2.left));
    }

    private void ScrollToPrev()
    {
        currentIndex = (currentIndex - 1 + imagePaths.Count) % imagePaths.Count;
        StartCoroutine(SmoothScroll(Vector2.right));
    }

    // 平滑滚动
    private IEnumerator SmoothScroll(Vector2 direction)
    {
        isAnimating = true;

        Vector2 startPos = content.anchoredPosition;
        Vector2 targetPos = startPos + direction * (itemWidth + spacing);

        float elapsed = 0f;
        while (elapsed < scrollDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / scrollDuration);
            content.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            yield return null;
        }

        // 滚动结束后重置位置并更新图片
        CenterToCurrentItem();
        RefreshAllItems();

        isAnimating = false;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isAnimating) return;

        isDragging = true;
        autoScrollTimer = 0f;
        dragStartPos = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (isAnimating || !isDragging) return;

        isDragging = false;

        float dragDistance = eventData.position.x - dragStartPos.x;

        if (Mathf.Abs(dragDistance) > dragThreshold)
        {
            if (dragDistance > 0)
            {
                ScrollToPrev();
            }
            else
            {
                ScrollToNext();
            }
        }
        else
        {
            StartCoroutine(SmoothReturn());
        }
    }

    // 返回原位
    private IEnumerator SmoothReturn()
    {
        isAnimating = true;

        Vector2 startPos = content.anchoredPosition;
        float elapsed = 0f;

        while (elapsed < scrollDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / scrollDuration);
            content.anchoredPosition = Vector2.Lerp(startPos, Vector2.zero, t);
            yield return null;
        }

        CenterToCurrentItem();
        isAnimating = false;
    }

    // 重置轮播器
    public void ResetCarousel()
    {
        StopAllCoroutines();
        currentIndex = 0;
        autoScrollTimer = 0f;
        isDragging = false;
        isAnimating = false;
        CenterToCurrentItem();
        RefreshAllItems();
    }
}