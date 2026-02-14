using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class MySwipeController : MonoBehaviour, IBeginDragHandler, IEndDragHandler
{
    private ScrollRect horizontalScrollRect;
    
    [SerializeField] private Button likeTabButton;
    [SerializeField] private Button dislikeTabButton;
    
    [SerializeField] private MyController myController;
    [SerializeField] private RectTransform contentRect; // content的RectTransform

    private int _currentPageIndex = 0;
    private bool _isAnimating = false;
    private float _targetNormalizedX;
    
    private const float SNAP_SPEED = 10f;

    void Awake()
    {
        horizontalScrollRect = GetComponent<ScrollRect>();
    }

    void Start()
    {
        likeTabButton.onClick.AddListener(() => SwitchToPage(0));
        dislikeTabButton.onClick.AddListener(() => SwitchToPage(1));
        
        StartCoroutine(InitializeAfterLayout());
    }

    private IEnumerator InitializeAfterLayout()
    {
        // yield return new WaitForEndOfFrame();
        
        float pageWidth = horizontalScrollRect.viewport.rect.width;

        // 设置content的宽度为两倍的list宽度
        Vector2 currentOffsetMax = contentRect.offsetMax;
        currentOffsetMax.x = pageWidth;
        contentRect.offsetMax = currentOffsetMax;
        
        /*
        var likeListLayout = myController.likeList.GetComponent<LayoutElement>();
        var dislikeListLayout = myController.dislikeList.GetComponent<LayoutElement>();

        if (likeListLayout != null) likeListLayout.preferredWidth = pageWidth;
        if (dislikeListLayout != null) dislikeListLayout.preferredWidth = pageWidth;
        */

        // 调整likeList和dislikeList的宽度
        RectTransform rt = myController.likeList.GetComponent<RectTransform>();
        myController.likeList.GetComponent<RectTransform>().sizeDelta = new Vector2(pageWidth, rt.rect.height);
        myController.dislikeList.GetComponent<RectTransform>().sizeDelta = new Vector2(pageWidth, rt.rect.height);

        horizontalScrollRect.horizontalNormalizedPosition = 0;

        yield return null;
    }
    
    private void OnEnable()
    {
        if (myController != null)
        {
            myController.LoadLikeData();
            myController.LoadDislikeData();
        }
    }

    void Update()
    {
        if (_isAnimating)
        {
            // 使用Lerp平滑地改变 normalizedPosition
            horizontalScrollRect.horizontalNormalizedPosition = Mathf.Lerp(
                horizontalScrollRect.horizontalNormalizedPosition, 
                _targetNormalizedX, 
                Time.deltaTime * SNAP_SPEED);
            
            // 当足够接近时，直接设置为目标值并停止动画
            if (Mathf.Abs(horizontalScrollRect.horizontalNormalizedPosition - _targetNormalizedX) < 0.001f)
            {
                horizontalScrollRect.horizontalNormalizedPosition = _targetNormalizedX;
                _isAnimating = false;
            }
        }
    }
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        _isAnimating = false;
    }
    
    // 结束拖拽时，判断吸附
    public void OnEndDrag(PointerEventData eventData)
    {
        int targetPage = (horizontalScrollRect.horizontalNormalizedPosition > 0.5f) ? 1 : 0;
        SwitchToPage(targetPage);
    }

    public void SwitchToPage(int pageIndex)
    {
        _currentPageIndex = Mathf.Clamp(pageIndex, 0, 1);
        
        _targetNormalizedX = _currentPageIndex;
        
        _isAnimating = true;
    }
}