using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class DungeonEntrance : MonoBehaviour, IPointerClickHandler
{
#if UNITY_EDITOR
    [SerializeField] private UnityEditor.SceneAsset dungeonScene;
#endif
    [SerializeField, HideInInspector] private string dungeonSceneName;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            SceneManager.LoadScene(dungeonSceneName);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        dungeonSceneName = dungeonScene != null ? dungeonScene.name : "";
    }
#endif
}
