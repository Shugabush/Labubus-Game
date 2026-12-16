using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Canvas)), AutoStaticsCleanup]
public partial class MainScreen : MonoBehaviour
{
    [SerializeField] Canvas screen;
    readonly List<UIBehaviour> elements = new List<UIBehaviour>();

    public static MainScreen Instance { get; private set; }
    public static Canvas Screen => Instance.screen;

    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        Instance = null;
    }

    public static T AddElement<T>(T prefab) where T : UIBehaviour
    {
        T spawnedElement = Instantiate(prefab, Instance.transform);
        Instance.elements.Add(spawnedElement);
        return spawnedElement;
    }

    public static bool RemoveElement<T>(T element) where T : UIBehaviour
    {
        try
        {
            Destroy(element.gameObject);
            return Instance.elements.Remove(element);
        }
        catch
        {
            return false;
        }
    }
}
