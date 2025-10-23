using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SelectBuildingImage : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private RawImage selectedImage;
    [SerializeField] private RawImage mainImage;

    public event Action<SelectBuildingImage> OnSelect;
    
    public Sprite SelectedSprite => selectedSprite;
    
    private Sprite selectedSprite;

    public void OnPointerClick(PointerEventData eventData)
    {
        Select();
    }

    public void SetImage(Sprite sprite)
    {
        mainImage.texture = sprite.texture;
        selectedSprite = sprite;
    }

    public void SetSelected(bool isSelected)
    {
        selectedImage.enabled = isSelected;
    }

    public void Select()
    {
        OnSelect?.Invoke(this);
    }
}