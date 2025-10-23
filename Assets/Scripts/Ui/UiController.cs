using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;
using Zenject;

public class UiController : MonoBehaviour
{
    [Inject] private BuildingImagesContainer buildingImagesContainer;
    [Inject] private IConfigService configService;
    
    [SerializeField] private Button buildButton;
    [SerializeField] private Button deleteButton;

    public event Action onBuildButtonPressed; 
    public event Action onDeleteButtonPressed;

    private void OnConfigsLoaded()
    {
        var configs = configService.GetAllBuildingConfigs();
        var paths = configs.Select(c => c.visuals.spritePath).ToList();
        var handle = Addressables.LoadAssetsAsync<Sprite>(
            paths, 
            (sprite) => Debug.Log(sprite.name),
            Addressables.MergeMode.Union);
        
        handle.Completed += (op) =>
        {
            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                buildingImagesContainer.InitializeImages(op.Result.ToList());
            }
            else
            {
                Debug.LogError("Failed load sprites from config");
            }
            Addressables.Release(handle);
        };
    }

    private void OnEnable()
    {
        buildButton.onClick.AddListener(OnBuildButtonClicked);
        deleteButton.onClick.AddListener(OnDeleteButtonClicked);
        configService.OnConfigsLoaded += OnConfigsLoaded;
    }
    
    private void OnDisable()
    {
        buildButton.onClick.RemoveAllListeners();
        deleteButton.onClick.RemoveAllListeners();
        configService.OnConfigsLoaded -= OnConfigsLoaded;
    }

    private void OnBuildButtonClicked()
    {
        onBuildButtonPressed?.Invoke();
    }

    private void OnDeleteButtonClicked()
    {
        onDeleteButtonPressed?.Invoke();
    }
}
