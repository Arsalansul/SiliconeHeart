using UnityEngine;

public class GhostObject : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private SpriteRenderer background;

    public void SetSprite(Sprite sprite)
    {
        spriteRenderer.sprite = sprite;
    }

    public void SetBackgroundScale(Vector2 scale)
    {
        background.transform.localScale = new Vector3(scale.x, scale.y, 1);
    }

    public void SetSpriteEnable(bool enable)
    {
        spriteRenderer.gameObject.SetActive(enable);
    }

    public void SetBackgroundEnable(bool enable)
    {
        background.gameObject.SetActive(enable);
    }

    public void SetBackgroundColor(Color color)
    {
        background.color = color;
    }
}