using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class PhotoList : MonoBehaviour
{
    public GameObject itemPrefab;
    public float itemWidth = 384f;
    public float itemHeight = 384f;
    public float spacing = 20f;
    private int itemsPerRow = 2;

    private ScrollRect scrollRect;
    private RectTransform content;
    private int totalRows;
    public List<string> imagePaths;

    private readonly Dictionary<int, RectTransform> _activeItems = new Dictionary<int, RectTransform>();
    private readonly Queue<RectTransform> _itemPoolQueue = new Queue<RectTransform>();
    
    private RectTransform _viewportRect;


    private void Awake()
    {
        scrollRect = GetComponent<ScrollRect>();
        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.inertia = false;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;

        content = scrollRect.content;
        EnsureAnchors(content);

        _viewportRect = scrollRect.viewport;

        float viewportHeight = _viewportRect.rect.height;
        int rowsVisibleInViewport = Mathf.CeilToInt(viewportHeight / (itemHeight + spacing));
        if ((float)Screen.height / (float)Screen.width <= 1.5f) itemsPerRow = 3;
        int poolSize = (rowsVisibleInViewport + 3) * itemsPerRow;

        for (int i = 0; i < poolSize; i++)
        {
            GameObject go = Instantiate(itemPrefab, content);
            RectTransform rt = go.GetComponent<RectTransform>();
            EnsureAnchors(rt);

            var btn = rt.GetComponent<ImageItem>();
            btn.OnPreferenceChanged = () => {};
            
            go.SetActive(false);
            _itemPoolQueue.Enqueue(rt);
        }

        scrollRect.onValueChanged.AddListener(_ => UpdateItems(false));
        StartCoroutine(InitializeAfterDelay());
    }

    private IEnumerator InitializeAfterDelay()
    {
        yield return null;
        Refresh();
    }

    public void Refresh()
    {
        if (content == null)
        {
            return;
        }
        
        totalRows = Mathf.CeilToInt((float)imagePaths.Count / itemsPerRow);
        content.sizeDelta = new Vector2(0, totalRows * (itemHeight + spacing));
        UpdateItems(true);
    }
    
    private void UpdateItems(bool forceRefresh)
    {
        if (forceRefresh)
        {
            foreach (var pair in _activeItems)
            {
                pair.Value.gameObject.SetActive(false);
                _itemPoolQueue.Enqueue(pair.Value);
            }
            _activeItems.Clear();
        }

        float viewportHeight = _viewportRect.rect.height;
        float viewportWidth = _viewportRect.rect.width; 
        
        int firstVisibleRow = Mathf.FloorToInt(content.anchoredPosition.y / (itemHeight + spacing));
        firstVisibleRow = Mathf.Max(0, firstVisibleRow);

        int visibleRowCount = Mathf.CeilToInt(viewportHeight / (itemHeight + spacing));
        
        int startRow = Mathf.Max(0, firstVisibleRow - 1);
        int endRow = Mathf.Min(totalRows, firstVisibleRow + visibleRowCount + 2); 

        List<int> toRecycle = new List<int>();
        foreach (var pair in _activeItems)
        {
            int row = pair.Key / itemsPerRow;
            if (row < startRow || row >= endRow)
            {
                toRecycle.Add(pair.Key);
            }
        }
        foreach (int dataIndex in toRecycle)
        {
            RectTransform rt = _activeItems[dataIndex];
            rt.gameObject.SetActive(false);
            _itemPoolQueue.Enqueue(rt);
            _activeItems.Remove(dataIndex);
        }

        for (int row = startRow; row < endRow; row++)
        {
            for (int col = 0; col < itemsPerRow; col++)
            {
                int dataIndex = row * itemsPerRow + col;

                if (dataIndex >= imagePaths.Count) continue;
                if (_activeItems.ContainsKey(dataIndex)) continue;

                if (_itemPoolQueue.Count == 0)
                {
                    Debug.LogWarning("UI对象池耗尽，请考虑增大池大小或检查逻辑。");
                    return;
                }
                
                RectTransform rt = _itemPoolQueue.Dequeue();
                var item = rt.GetComponent<ImageItem>();

                // 在设置图片前，将Viewport的引用传递给Item。
                item.SetViewport(_viewportRect);

                float groupWidth = (itemsPerRow * itemWidth) + ((itemsPerRow - 1) * spacing);
                float startX = (viewportWidth - groupWidth) / 2;
                
                float x = startX + col * (itemWidth + spacing);
                float y = -row * (itemHeight + spacing);
                rt.anchoredPosition = new Vector2(x, y);
                
                rt.sizeDelta = new Vector2(itemWidth, itemHeight);
                
                rt.gameObject.SetActive(true);
                item.SetImage(imagePaths[dataIndex]);
                item.UpdateButtonStates();
                
                _activeItems.Add(dataIndex, rt);
            }
        }
    }

    private void EnsureAnchors(RectTransform rt)
    {
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
    }
}