using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class BuildingImagesContainer : MonoBehaviour
{
    [Inject] private SelectBuildingImage _selectBuildingImagePrefab;

    private List<SelectBuildingImage> selectBuildingImages = new List<SelectBuildingImage>();
    
    public event Action<int> OnSelectBuildingImage;
    
    private SelectBuildingImage selectedBuildingImage;

    public void InitializeImages(List<Sprite> sprites)
    {
        foreach (var sprite in sprites)
        {
            var selectBuildingImage = Instantiate(_selectBuildingImagePrefab, transform);
            selectBuildingImage.SetImage(sprite);
            selectBuildingImages.Add(selectBuildingImage);

            if (!selectedBuildingImage)
            {
                selectedBuildingImage = selectBuildingImage;
            }
        }
    }

    private void OnSelect(SelectBuildingImage selectBuildingImage)
    {
        foreach (var image in selectBuildingImages)
        {
            image.SetSelected(image == selectBuildingImage);
        }

        selectedBuildingImage = selectBuildingImage;
        OnSelectBuildingImage?.Invoke(selectBuildingImages.IndexOf(selectedBuildingImage));
    }

    private void OnEnable()
    {
        foreach (var selectBuildingImage in selectBuildingImages)
        {
            selectBuildingImage.OnSelect += OnSelect;
            if (selectBuildingImage == selectedBuildingImage)
            {
                selectBuildingImage.Select();
            }
        }
    }

    private void OnDisable()
    {
        foreach (var selectBuildingImage in selectBuildingImages)
        {
            selectBuildingImage.OnSelect -= OnSelect;
        }
    }
}