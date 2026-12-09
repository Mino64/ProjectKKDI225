using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif


[RequireComponent(typeof(RectTransform))]
public class ButtonHoverHighlight : MonoBehaviour
{
    [Header("Look")]
    [SerializeField] private Color highlightColor = Color.white;
    [Range(0f, 1f)]
    [SerializeField] private float hoverAlpha = 0.25f;
    [SerializeField] private float fadeSpeed = 10f;

    [Header("Edge fade (fraction of the width / height, 0 = hard edge)")]
    [Tooltip("How wide the soft fade is on the LEFT and RIGHT sides. 0.5 = the whole half is a gradient.")]
    [Range(0f, 0.5f)]
    [SerializeField] private float horizontalFade = 0.4f;
    [Tooltip("How wide the soft fade is on the TOP and BOTTOM sides.")]
    [Range(0f, 0.5f)]
    [SerializeField] private float verticalFade = 0.2f;

    [Header("Size")]
    [Tooltip("Extra space around the button's rectangle, in UI units. Negative values shrink it.")]
    [SerializeField] private float paddingX = 40f;
    [SerializeField] private float paddingY = 5f;

    [Header("Options")]
    [Tooltip("Makes the button's own Image invisible (it stays clickable).")]
    [SerializeField] private bool hideOwnImage = true;

    private RectTransform _rect;
    private Canvas _canvas;
    private Image _highlight;
    private Texture2D _texture;
    private Sprite _sprite;
    private float _current;

    private void Awake()
    {
        _rect = (RectTransform)transform;
        _canvas = GetComponentInParent<Canvas>();

        if (hideOwnImage)
        {
            Image own = GetComponent<Image>();
            if (own != null)
            {
                Color c = own.color;
                c.a = 0f;
                own.color = c;
            }
        }

        CreateHighlight();
    }

    private void CreateHighlight()
    {
        GameObject go = new GameObject("HoverHighlight", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(transform, false);
        go.transform.SetAsFirstSibling(); // behind the text

        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(-paddingX, -paddingY);
        rt.offsetMax = new Vector2(paddingX, paddingY);

        BuildGradientSprite();

        _highlight = go.GetComponent<Image>();
        _highlight.sprite = _sprite;
        _highlight.type = Image.Type.Simple;
        _highlight.raycastTarget = false; 
        SetAlpha(0f);
    }

    
    private void BuildGradientSprite()
    {
        const int w = 256;
        const int h = 64;

        _texture = new Texture2D(w, h, TextureFormat.RGBA32, false);
        _texture.wrapMode = TextureWrapMode.Clamp;
        _texture.filterMode = FilterMode.Bilinear;

        Color32[] pixels = new Color32[w * h];
        for (int y = 0; y < h; y++)
        {
            float v = (y + 0.5f) / h;
            float edgeY = Mathf.Min(v, 1f - v); 
            float ay = verticalFade <= 0f ? 1f : Smooth(edgeY / verticalFade);

            for (int x = 0; x < w; x++)
            {
                float u = (x + 0.5f) / w;
                float edgeX = Mathf.Min(u, 1f - u);
                float ax = horizontalFade <= 0f ? 1f : Smooth(edgeX / horizontalFade);

                byte a = (byte)Mathf.RoundToInt(ax * ay * 255f);
                pixels[y * w + x] = new Color32(255, 255, 255, a);
            }
        }

        _texture.SetPixels32(pixels);
        _texture.Apply();

        _sprite = Sprite.Create(_texture, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
    }

    private static float Smooth(float t)
    {
        t = Mathf.Clamp01(t);
        return t * t * (3f - 2f * t);
    }

    private void Update()
    {
        float target = IsHovered() ? hoverAlpha : 0f;
        _current = Mathf.MoveTowards(_current, target, fadeSpeed * Time.unscaledDeltaTime);
        SetAlpha(_current);
    }

    private bool IsHovered()
    {
        if (!Application.isFocused) return false;
        if (Cursor.lockState == CursorLockMode.Locked) return false;

        Vector2 mouse = GetMousePosition();
        if (mouse.x < 0 || mouse.y < 0 || mouse.x > Screen.width || mouse.y > Screen.height)
            return false;

        Camera cam = null;
        if (_canvas != null && _canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            cam = _canvas.worldCamera != null ? _canvas.worldCamera : Camera.main;

        return RectTransformUtility.RectangleContainsScreenPoint(_rect, mouse, cam);
    }

    private static Vector2 GetMousePosition()
    {
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current == null) return new Vector2(-1f, -1f);
        return Mouse.current.position.ReadValue();
#else
        return Input.mousePosition;
#endif
    }

    private void SetAlpha(float a)
    {
        if (_highlight == null) return;
        Color c = highlightColor;
        c.a = a;
        _highlight.color = c;
    }

    private void OnDisable()
    {
        _current = 0f;
        SetAlpha(0f);
    }

    private void OnDestroy()
    {
        if (_sprite != null) Destroy(_sprite);
        if (_texture != null) Destroy(_texture);
    }
}