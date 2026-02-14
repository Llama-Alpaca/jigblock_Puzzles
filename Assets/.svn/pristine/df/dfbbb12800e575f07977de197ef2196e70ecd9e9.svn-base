using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 解决嵌套ScrollRect滑动冲突
public class NestedScrollManager : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private ScrollRect parentScrollRect; // 父级的ScrollRect，负责水平滑动

    private ScrollRect _childScrollRect; // 子级的ScrollRect，负责垂直滑动
    private bool _isDragging = false;

    void Awake()
    {
        _childScrollRect = GetComponent<ScrollRect>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (parentScrollRect == null || _childScrollRect == null) return;
        
        // 如果水平移动距离大于垂直移动距离，说明是水平滑动
        if (Mathf.Abs(eventData.delta.x) > Mathf.Abs(eventData.delta.y))
        {
            _isDragging = true;
            parentScrollRect.OnBeginDrag(eventData);
        }
        else
        {
            _isDragging = false;
            _childScrollRect.OnBeginDrag(eventData);
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (parentScrollRect == null || _childScrollRect == null) return;

        if (_isDragging)
        {
            parentScrollRect.OnDrag(eventData);
        }
        else
        {
            _childScrollRect.OnDrag(eventData);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (parentScrollRect == null || _childScrollRect == null) return;

        if (_isDragging)
        {
            parentScrollRect.OnEndDrag(eventData);
        }
        else
        {
            _childScrollRect.OnEndDrag(eventData);
        }
        _isDragging = false;
    }
}