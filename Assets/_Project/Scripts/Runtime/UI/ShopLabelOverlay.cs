using TMPro;
using UnityEngine;

namespace Game.UI
{
    /// <summary>Affiche le texte de la boutique au-dessus du rendu de la caméra.</summary>
    [DisallowMultipleComponent]
    public sealed class ShopLabelOverlay : MonoBehaviour
    {
        [SerializeField, Tooltip("Canvas du texte de la boîte.")]
        Canvas canvas;

        [SerializeField, Tooltip("Zone du texte à placer devant la boîte.")]
        TMP_Text label;

        Canvas _screenCanvas;
        TMP_Text _screenLabel;
        RectTransform _canvasRect;
        Camera _camera;

        void Awake()
        {
            if (canvas == null || label == null) return;

            // Un canvas Overlay doit être à la racine pour s'afficher après les effets de caméra.
            _screenCanvas = Instantiate(canvas);
            _screenLabel = _screenCanvas.GetComponentInChildren<TMP_Text>();
            _canvasRect = (RectTransform)_screenCanvas.transform;
            _canvasRect.localRotation = Quaternion.identity;
            _canvasRect.localScale = Vector3.one;
            _screenCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _screenCanvas.sortingOrder = 5;
            _screenCanvas.enabled = false;
            canvas.enabled = false;
        }

        void LateUpdate()
        {
            if (_screenLabel == null) return;
            if (_camera == null || !_camera.isActiveAndEnabled) _camera = Camera.main;
            if (_camera == null || Time.timeScale == 0f)
            {
                _screenCanvas.enabled = false;
                return;
            }

            Vector3 viewport = _camera.WorldToViewportPoint(canvas.transform.position);
            bool visible = viewport.z > 0f && viewport.x >= 0f && viewport.x <= 1f &&
                viewport.y >= 0f && viewport.y <= 1f;
            _screenCanvas.enabled = visible;
            if (!visible) return;

            var screen = _camera.ViewportToScreenPoint(viewport);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasRect, screen, null, out Vector2 position);
            var rect = _screenLabel.rectTransform;
            rect.anchoredPosition = position;
            rect.localScale = Vector3.one * (0.55f * _camera.pixelHeight / 720f);
            if (_screenLabel.text != label.text) _screenLabel.text = label.text;
        }

        void OnDisable()
        {
            if (_screenCanvas != null) _screenCanvas.enabled = false;
        }

        void OnDestroy()
        {
            if (_screenCanvas != null) Destroy(_screenCanvas.gameObject);
        }
    }
}
