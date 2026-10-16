using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    [Header("Dependencies")]
    [SerializeField] private SaveLoad saveScript;
    [SerializeField] private Stat score;
    [SerializeField] private Stat currency;
    [SerializeField] private UpgradeDatabase upgradeDatabase;
    [SerializeField] private InventoryData inventoryData;

    [Header("Scenes")]
    [SerializeField] private string uiScene;

    private void Awake()
    {

    }

    void Start()
    {
        
    }
}
