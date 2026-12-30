using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public class TiledImageLoop : MonoBehaviour
{
    [SerializeField] private Vector2 _scrollSpeed = new Vector2(0.1f, 0f);

    private RawImage _rawImage;
    private Rect _uvRect;

    private void Awake()
    {
        _rawImage = GetComponent<RawImage>();

        _rawImage.texture.wrapMode = TextureWrapMode.Repeat;
        _uvRect = _rawImage.uvRect;
    }

    private void Update()
    {
        _uvRect.x = Mathf.Repeat(_uvRect.x + _scrollSpeed.x * Time.unscaledDeltaTime, 1f);
        _uvRect.y = Mathf.Repeat(_uvRect.y + _scrollSpeed.y * Time.unscaledDeltaTime, 1f);
        _rawImage.uvRect = _uvRect;
    }
}
