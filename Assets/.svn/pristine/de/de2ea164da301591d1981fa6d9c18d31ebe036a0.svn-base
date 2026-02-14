using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ImageItem : MonoBehaviour
{
    public Image image;
    public Button likeButton;
    public Button dislikeButton;
    public Button puzzleButton;
    [HideInInspector] public string imagePath;

    private static HashSet<string> likeImages;
    private static HashSet<string> dislikeImages;
    private static HashSet<string> _fadedInImagePaths = new HashSet<string>();

    private Coroutine _loadingCoroutine;
    private RectTransform _rectTransform;
    private RectTransform _viewportRect;
    private static readonly Vector3[] _worldCorners = new Vector3[4];

    private const string LIKE_KEY = "like_images";
    private const string DISLIKE_KEY = "dislike_images";

    public Action OnPreferenceChanged;
    public static event Action OnPreferenceChangedGlobal;

    private bool _isFadingIn = false;
    private int _loadVersion = 0;

    void Awake()
    {
        InitCache();
        likeButton.onClick.AddListener(ClickLike);
        dislikeButton.onClick.AddListener(ClickDislike);
        puzzleButton.onClick.AddListener(OnImageClicked);
        _rectTransform = GetComponent<RectTransform>();
    }

    private void OnDestroy()
    {
        if (_loadingCoroutine != null)
            StopCoroutine(_loadingCoroutine);
    }

    public void SetImage(string path)
    {
        imagePath = path;
        _loadVersion++;

        if (_loadingCoroutine != null)
            StopCoroutine(_loadingCoroutine);

        _loadingCoroutine = StartCoroutine(LoadImageCoroutine(path, _loadVersion));
    }

    public void SetViewport(RectTransform viewport)
    {
        _viewportRect = viewport;
    }

    private IEnumerator LoadImageCoroutine(string path, int version)
    {
        // 清空旧图像，防止显示错图或空白
        image.sprite = null;
        image.color = new Color(1, 1, 1, 0);

        string fullPath = path;
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        fullPath = "file://" + path;
#endif

        UnityWebRequest request = UnityWebRequestTexture.GetTexture(fullPath);
        yield return request.SendWebRequest();

        // 判断是否加载版本过时
        if (version != _loadVersion) yield break;

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("加载图片失败: " + request.error + " at path: " + fullPath);
            yield break;
        }

        Texture2D texture = DownloadHandlerTexture.GetContent(request);
        if (texture == null || texture.width == 0 || texture.height == 0)
        {
            Debug.LogWarning("图像为空或无效: " + path + "，尝试重试");
            yield return new WaitForSeconds(0.1f);
            _loadingCoroutine = StartCoroutine(LoadImageCoroutine(path, version));
            yield break;
        }

        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
        image.sprite = sprite;

        if (!_fadedInImagePaths.Contains(path))
        {
            _isFadingIn = true;
            yield return StartCoroutine(FadeInCoroutine());
            _fadedInImagePaths.Add(path);
            _isFadingIn = false;
        }
        else
        {
            image.color = new Color(1, 1, 1, 1);
        }
    }

    private IEnumerator FadeInCoroutine()
    {
        // 等待可见时再执行淡入（如果有设置 viewport）
        if (_viewportRect != null)
        {
            while (!IsVisible())
                yield return null;
        }

        float duration = 0.3f;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, time / duration);
            image.color = new Color(1, 1, 1, alpha);
            yield return null;
        }

        image.color = new Color(1, 1, 1, 1);
    }

    private bool IsVisible()
    {
        if (_viewportRect == null || !gameObject.activeInHierarchy)
            return false;

        _rectTransform.GetWorldCorners(_worldCorners);
        Vector3 localPos0 = _viewportRect.InverseTransformPoint(_worldCorners[0]);
        Vector3 localPos2 = _viewportRect.InverseTransformPoint(_worldCorners[2]);

        Rect viewportRect = _viewportRect.rect;
        return viewportRect.Overlaps(new Rect(localPos0.x, localPos0.y,
                                              localPos2.x - localPos0.x,
                                              localPos2.y - localPos0.y), true);
    }

    private void InitCache()
    {
        if (likeImages == null)
        {
            string likePrefs = PlayerPrefs.GetString(LIKE_KEY, "");
            likeImages = new HashSet<string>(likePrefs.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries));
        }

        if (dislikeImages == null)
        {
            string dislikePrefs = PlayerPrefs.GetString(DISLIKE_KEY, "");
            dislikeImages = new HashSet<string>(dislikePrefs.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries));
        }
    }

    private void ClickLike()
    {
        bool isLiked = likeImages.Contains(imagePath);
        if (isLiked) likeImages.Remove(imagePath);
        else
        {
            likeImages.Add(imagePath);
            dislikeImages.Remove(imagePath);
        }

        SaveAll();
        UpdateButtonStates();
        OnPreferenceChanged?.Invoke();
    }

    private void ClickDislike()
    {
        bool isDisliked = dislikeImages.Contains(imagePath);
        if (isDisliked) dislikeImages.Remove(imagePath);
        else
        {
            dislikeImages.Add(imagePath);
            likeImages.Remove(imagePath);
        }

        SaveAll();
        UpdateButtonStates();
        OnPreferenceChanged?.Invoke();
    }

    private void OnImageClicked()
    {
        // 等待图片加载完成
        if (image.sprite == null || image.sprite.texture == null) return;

        // 保存选择的图片
        GameDataManager.Instance.SetSelectedImage(image.sprite.texture, imagePath);

        // 加载拼图场景
        SceneManager.LoadScene("PuzzleScene");
    }

    public void UpdateButtonStates()
    {
        bool liked = likeImages.Contains(imagePath);
        bool disliked = dislikeImages.Contains(imagePath);
        likeButton.GetComponent<Image>().color = liked ? Color.green : Color.white;
        dislikeButton.GetComponent<Image>().color = disliked ? Color.red : Color.white;
    }

    private void SaveAll()
    {
        PlayerPrefs.SetString(LIKE_KEY, string.Join(";", likeImages));
        PlayerPrefs.SetString(DISLIKE_KEY, string.Join(";", dislikeImages));
        PlayerPrefs.Save();
        OnPreferenceChangedGlobal?.Invoke();
    }
}
