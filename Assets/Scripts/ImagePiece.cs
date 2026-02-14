using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

public class ImagePiece : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    [HideInInspector] public int Row;
    [HideInInspector] public int Col;
    [HideInInspector] public int Index;
	[HideInInspector] public int direction;

    [HideInInspector] public CanvasGroup canvasGroup;
    [HideInInspector] public bool isLocked = false;

    public RectTransform rectTransform;

    private Image pieceImage;
    private Image maskImage;
    private Canvas parentCanvas;
    private Transform originalParent;
    private Vector2 originalPosition;
    private bool isDragging = false;

    // 旋转设置
    private bool _isRotating;
    private const float ROTATION_DURATION = 0.3f;

    private RectTransform scrollViewContentRect; // ScrollView的Content区域
    private ScrollRect scrollRect; // ScrollView组件

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
        parentCanvas = GetComponentInParent<Canvas>();

        scrollRect = GetComponentInParent<ScrollRect>();
        if (scrollRect != null)
        {
            scrollViewContentRect = scrollRect.content;
        }
    }

    public void Initialize(int row, int col, int index, Texture2D image, Sprite maskSprite)
    {
        Row = row;
        Col = col;
        Index = index;
        direction = Random.Range(0, 4); // 随机方向，0-3

        pieceImage = transform.Find("RoundedMask/Image").GetComponent<Image>();
        maskImage = transform.Find("RoundedMask").GetComponent<Image>();

        Sprite pieceSprite = Sprite.Create(image, new Rect(0, 0, image.width, image.height),
            new Vector2(0.5f, 0.5f));
        pieceImage.sprite = pieceSprite;
        maskImage.sprite = maskSprite;

        transform.DORotate(new Vector3(0, 0, -90 * direction), ROTATION_DURATION)
            .SetRelative(false)
            .SetEase(Ease.OutQuad)
            .OnComplete(() => _isRotating = false);

        originalPosition = rectTransform.anchoredPosition;
        originalParent = transform.parent;

        if (scrollRect == null)
        {
            scrollRect = GetComponentInParent<ScrollRect>();
            if (scrollRect != null)
            {
                scrollViewContentRect = scrollRect.content;
            }
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!_isRotating && !isLocked)
        {
            RotatePiece();
        }
    }

    private void RotatePiece()
    {
        _isRotating = true;
        direction = (direction + 1) % 4;

        transform.DORotate(new Vector3(0, 0, -90 * direction), ROTATION_DURATION)
            .SetRelative(false)
            .SetEase(Ease.OutQuad)
            .OnComplete(() => _isRotating = false);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isLocked) return;

        isDragging = true;
        originalPosition = rectTransform.anchoredPosition;
        originalParent = transform.parent;

        // 提升到Canvas层级
        transform.SetParent(parentCanvas.transform, true);
        transform.SetAsLastSibling();
        canvasGroup.blocksRaycasts = false;

        PuzzleController.Instance.piecesScrollContent.sizeDelta = new Vector2(PuzzleController.Instance.piecesScrollContent.childCount * PuzzleController.Instance.subImageSize, 0);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isLocked || !isDragging) return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentCanvas.transform as RectTransform,
            eventData.position,
            parentCanvas.worldCamera,
            out Vector2 localPoint);

        rectTransform.localPosition = localPoint;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (isLocked) return;

        isDragging = false;
        canvasGroup.blocksRaycasts = true;

        // 只有在接近目标位置时才尝试放置
        if (PuzzleController.Instance.ShouldSnapToTarget(this))
        {
            PuzzleController.Instance.TryPlacePieceOnBoard(this);
        }
        // 检查是否在ScrollView区域内
        else if (IsInsideScrollViewArea())
        {
            ReturnToScrollView();
        }
        // 否则保持当前位置
    }

    private bool IsInsideScrollViewArea()
    {
        if (scrollRect == null || scrollViewContentRect == null)
            return false;

        // 获取ScrollView视口的四个角的世界坐标
        Vector3[] viewportCorners = new Vector3[4];
        scrollRect.viewport.GetWorldCorners(viewportCorners);

        // 获取拼图碎片的四个角的世界坐标
        Vector3[] pieceCorners = new Vector3[4];
        rectTransform.GetWorldCorners(pieceCorners);

        // 检查拼图碎片是否至少有一部分在视口内
        bool isInside = false;
        foreach (var corner in pieceCorners)
        {
            if (corner.x > viewportCorners[0].x && corner.x < viewportCorners[2].x &&
                corner.y > viewportCorners[0].y && corner.y < viewportCorners[2].y)
            {
                isInside = true;
                break;
            }
        }

        return isInside;
    }

    private void ReturnToScrollView()
    {
        // 设置父对象为ScrollView的Content
        transform.SetParent(scrollViewContentRect);

        // 保持当前屏幕位置，但转换为ScrollView的局部坐标
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            scrollViewContentRect,
            rectTransform.position,
            parentCanvas.worldCamera,
            out localPoint);

        rectTransform.anchoredPosition = localPoint;

        // 确保在ScrollView的布局中
        Canvas.ForceUpdateCanvases();
    }

    public void ResetDirection()
    {
        if (_isRotating) return;

        _isRotating = true;

        transform.DORotate(new Vector3(0, 0, 0), ROTATION_DURATION)
            .SetRelative(false)
            .SetEase(Ease.OutQuad)
            .OnComplete(() => {
                _isRotating = false;
                direction = 0;
            });
    }

    public void LockInPlace()
    {
        isLocked = true;
        canvasGroup.blocksRaycasts = true;
    }
}