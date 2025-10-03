using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneObjectController : MonoBehaviour
{
    [Header("비활성화할 대상 오브젝트")]
    public GameObject targetObject;

    [Header("비활성화할 씬 이름")]
    public string disableInSceneName = "SampleScene"; // 여기서 원하는 씬 이름 입력

    private void Start()
    {
        if (targetObject == null)
        {
            Debug.LogWarning("Target Object가 설정되지 않았습니다.");
            return;
        }

        // 현재 씬 이름 가져오기
        string currentScene = SceneManager.GetActiveScene().name;

        // 특정 씬일 경우에만 비활성화
        if (currentScene == disableInSceneName)
        {
            targetObject.SetActive(false);
        }
        else
        {
            targetObject.SetActive(true);
        }
    }
}
