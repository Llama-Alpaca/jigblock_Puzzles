using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PuzzleController : MonoBehaviour
{
    public static PuzzleController Instance;

    public Texture2D sourceImage;
    public GameObject imagePiecePrefab;
    public RectTransform piecesScrollContent;
    public float pieceSize = 160f;
    public float subImageSize = 235f;
    public Image completeImagePreview;
    public Button showImageButton;
    public Button hintButton;
    public Button cleanButton;
    public int hintsPerClick = 3;

    public int gridSize = 6;
    public float snapDistance = 50f;

    private List<ImagePiece> allPieces = new List<ImagePiece>();
    private ImagePiece[,] boardPieces = new ImagePiece[6, 6];
    private int[,] piecesState = new int[6, 6];
    private Dictionary<Vector2Int, Vector2> boardPositions = new Dictionary<Vector2Int, Vector2>();
    private bool isPreviewShowing = false;

    void Awake()
    {
        Instance = this;
        InitializeBoardPositions();

        showImageButton.onClick.AddListener(ToggleCompleteImage);
        hintButton.onClick.AddListener(ShowHint);
        cleanButton.onClick.AddListener(CleanUpPieces);
    }

    void InitializeBoardPositions()
    {
        float startX = 140f;
        float startY = -560f;

        for (int row = 0; row < gridSize; row++)
        {
            for (int col = 0; col < gridSize; col++)
            {
                Vector2 pos = new Vector2(startX + col * pieceSize, startY - row * pieceSize);
                boardPositions[new Vector2Int(row, col)] = pos;
                piecesState[row, col] = 0;
            }
        }
    }

    void Start()
    {
        if (GameDataManager.Instance.SelectedImage != null)
        {
            sourceImage = GameDataManager.Instance.SelectedImage;
        }
        else
        {
            Debug.LogWarning("No image selected, using default image");
            // 可以在这里设置一个默认图片
        }

        completeImagePreview.sprite = Sprite.Create(sourceImage,
            new Rect(0, 0, sourceImage.width, sourceImage.height),
            new Vector2(0.5f, 0.5f));
        completeImagePreview.gameObject.SetActive(false);

        Texture2D resizedImage = ResizeTexture(sourceImage, 960, 960);
        Texture2D extendedImage = ExtendImageTo1035x1035(resizedImage);
        Sprite[] maskSprites = Resources.LoadAll<Sprite>("shape");

        piecesScrollContent.sizeDelta = new Vector2(gridSize * gridSize * subImageSize, 0);

        List<int> indices = new List<int>();
        for (int i = 0; i < gridSize * gridSize; i++)
        {
            indices.Add(i);
        }

        ShuffleList(indices);

        for (int row = 0; row < gridSize; row++)
        {
            for (int col = 0; col < gridSize; col++)
            {
                int index = row * gridSize + col;
                int shuffledIndex = indices[index];

                int actualRow = shuffledIndex / gridSize;
                int actualCol = shuffledIndex % gridSize;

                Texture2D subImage = GetSubImage(extendedImage,
                    actualCol * (int)pieceSize,
                    (gridSize - 1 - actualRow) * (int)pieceSize,
                    (int)subImageSize, (int)subImageSize);

                GameObject pieceObj = Instantiate(imagePiecePrefab, piecesScrollContent);
                ImagePiece imagePiece = pieceObj.GetComponent<ImagePiece>();
                imagePiece.Initialize(actualRow, actualCol, shuffledIndex, subImage, maskSprites[shuffledIndex]);

                allPieces.Add(imagePiece);
            }
        }
    }

    private void ShuffleList<T>(List<T> list)
    {
        System.Random rng = new System.Random();
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }

    // 是否接近
    public bool ShouldSnapToTarget(ImagePiece piece)
    {
        Vector2 piecePos = piece.rectTransform.anchoredPosition;
        Vector2 targetPos = boardPositions[new Vector2Int(piece.Row, piece.Col)];
        if (Vector2.Distance(piecePos, targetPos) <= snapDistance && piece.direction == 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    // 固定图片
    public bool TryPlacePieceOnBoard(ImagePiece piece)
    {
        if (!IsValidPlacement(piece.Row, piece.Col))
        {
            return false;
        }

        // 确保从ScrollView中移除
        if (allPieces.Contains(piece))
        {
            allPieces.Remove(piece);
            piecesScrollContent.sizeDelta = new Vector2(allPieces.Count * subImageSize, 0);
        }

        Vector2 targetPos = boardPositions[new Vector2Int(piece.Row, piece.Col)];
        piece.rectTransform.anchoredPosition = targetPos;
        piece.transform.SetParent(transform); // 设置到拼图板
        piece.LockInPlace();
        piecesState[piece.Row, piece.Col] = 1;
        boardPieces[piece.Row, piece.Col] = piece;
        allPieces.Remove(piece);

        // 更新Content大小
        piecesScrollContent.sizeDelta = new Vector2(allPieces.Count * subImageSize, 0);

        CheckPuzzleComplete();
        return true;
    }

    bool IsValidPlacement(int row, int col)
    {
        if (row == 0 || col == 0 || row == gridSize - 1 || col == gridSize - 1)
        {
            return true;
        }

        if ((row > 0 && piecesState[row - 1, col] == 1) ||
            (col > 0 && piecesState[row, col - 1] == 1) ||
            (row < gridSize - 1 && piecesState[row + 1, col] == 1) ||
            (col < gridSize - 1 && piecesState[row, col + 1] == 1))
        {
            return true;
        }

        return false;
    }

    void CheckPuzzleComplete()
    {
        for (int row = 0; row < gridSize; row++)
        {
            for (int col = 0; col < gridSize; col++)
            {
                if (piecesState[row, col] == 0)
                {
                    return;
                }
            }
        }

        Debug.Log("Puzzle Complete!");

        ShowCompletionUI();
    }

    private void ShowCompletionUI()
    {
        // 创建一个简单的完成UI
        GameObject completionUI = new GameObject("CompletionUI");
        completionUI.transform.SetParent(transform);

        // 添加背景
        Image bg = completionUI.AddComponent<Image>();
        bg.color = new Color(0, 0, 0, 0.7f);
        bg.rectTransform.anchorMin = Vector2.zero;
        bg.rectTransform.anchorMax = Vector2.one;
        bg.rectTransform.sizeDelta = Vector2.zero;

        bg.rectTransform.offsetMin = new Vector2(0, 0);
        bg.rectTransform.offsetMax = new Vector2(0, 0);
        bg.rectTransform.localScale = Vector3.one;

        // 添加完成文字
        GameObject textObj = new GameObject("CompletionText");
        textObj.transform.SetParent(completionUI.transform);
        Text text = textObj.AddComponent<Text>();
        text.text = "拼图完成!";
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.color = Color.white;
        text.fontSize = 50;
        text.alignment = TextAnchor.MiddleCenter;

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.5f, 0.6f);
        textRect.anchorMax = new Vector2(0.5f, 0.6f);
        textRect.sizeDelta = new Vector2(300, 100);
        textRect.anchoredPosition = Vector2.zero;
        textRect.localScale = Vector3.one;

        // 添加返回按钮
        GameObject buttonObj = new GameObject("ReturnButton");
        buttonObj.transform.SetParent(completionUI.transform);
        Button button = buttonObj.AddComponent<Button>();
        Image buttonImage = buttonObj.AddComponent<Image>();
        buttonImage.color = Color.green;

        GameObject buttonTextObj = new GameObject("ButtonText");
        buttonTextObj.transform.SetParent(buttonObj.transform);
        Text buttonText = buttonTextObj.AddComponent<Text>();
        buttonText.text = "返回图库";
        buttonText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        buttonText.color = Color.white;
        buttonText.fontSize = 30;
        buttonText.alignment = TextAnchor.MiddleCenter;

        RectTransform buttonRect = buttonObj.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.4f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.4f);
        buttonRect.sizeDelta = new Vector2(200, 60);
        buttonRect.anchoredPosition = Vector2.zero;
        buttonRect.localScale = Vector3.one;

        RectTransform buttonTextRect = buttonTextObj.GetComponent<RectTransform>();
        buttonTextRect.anchorMin = Vector2.zero;
        buttonTextRect.anchorMax = Vector2.one;
        buttonTextRect.sizeDelta = Vector2.zero;
        buttonTextRect.localScale = Vector3.one;

        button.onClick.AddListener(ReturnToGallery);
    }

    public void ReturnToGallery()
    {
        SceneManager.LoadScene("GalleryScene");
    }

    void ToggleCompleteImage()
    {
        isPreviewShowing = !isPreviewShowing;
        completeImagePreview.gameObject.SetActive(isPreviewShowing);
    }

    void ShowHint()
    {
        if (allPieces.Count == 0) return;

        List<ImagePiece> validPieces = new List<ImagePiece>();
        foreach (var piece in allPieces)
        {
            if (IsValidPlacement(piece.Row, piece.Col))
            {
                validPieces.Add(piece);
            }
        }

        if (validPieces.Count == 0) return;

        int hintsToShow = Mathf.Min(hintsPerClick, validPieces.Count);
        for (int i = 0; i < hintsToShow; i++)
        {
            int randomIndex = Random.Range(0, validPieces.Count);
            ImagePiece piece = validPieces[randomIndex];

            piece.transform.SetParent(transform);
            piece.rectTransform.anchoredPosition = boardPositions[new Vector2Int(piece.Row, piece.Col)];
            piece.ResetDirection();

            piece.LockInPlace();
            piecesState[piece.Row, piece.Col] = 1;
            boardPieces[piece.Row, piece.Col] = piece;
            allPieces.Remove(piece);
            validPieces.RemoveAt(randomIndex);
        }

        piecesScrollContent.sizeDelta = new Vector2(allPieces.Count * subImageSize, 0);
        CheckPuzzleComplete();
    }

    public void CleanUpPieces()
    {
        ImagePiece[] loosePieces = FindObjectsOfType<ImagePiece>();

        foreach (ImagePiece piece in loosePieces)
        {
            if (piece.isLocked || piece.transform.IsChildOf(piecesScrollContent))
                continue;

            piece.transform.SetParent(piecesScrollContent);
            piece.canvasGroup.blocksRaycasts = true;
        }

        piecesScrollContent.sizeDelta = new Vector2(allPieces.Count * subImageSize, 0);
        Canvas.ForceUpdateCanvases();
    }

    Texture2D ResizeTexture(Texture2D original, int width, int height)
    {
        RenderTexture rt = RenderTexture.GetTemporary(width, height);
        RenderTexture.active = rt;
        Graphics.Blit(original, rt);
        Texture2D result = new Texture2D(width, height);
        result.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        result.Apply();
        RenderTexture.active = null;
        RenderTexture.ReleaseTemporary(rt);
        return result;
    }

    Texture2D ExtendImageTo1035x1035(Texture2D original)
    {
        int newWidth = 1035;
        int newHeight = 1035;

        Texture2D extendedImage = new Texture2D(newWidth, newHeight, TextureFormat.RGBA32, false);

        Color transparentColor = new Color(0f, 0f, 0f, 0f);
        for (int y = 0; y < newHeight; y++)
        {
            for (int x = 0; x < newWidth; x++)
            {
                extendedImage.SetPixel(x, y, transparentColor);
            }
        }

        int startX = (newWidth - original.width) / 2;
        int startY = (newHeight - original.height) / 2;

        for (int y = 0; y < original.height; y++)
        {
            for (int x = 0; x < original.width; x++)
            {
                extendedImage.SetPixel(startX + x, startY + y, original.GetPixel(x, y));
            }
        }

        extendedImage.Apply();
        return extendedImage;
    }

    Texture2D GetSubImage(Texture2D original, int x, int y, int width, int height)
    {
        Texture2D subImage = new Texture2D(width, height);
        subImage.SetPixels(original.GetPixels(x, y, width, height));
        subImage.Apply();
        return subImage;
    }
}