using UnityEngine;

public class ScenePortal : MonoBehaviour
{
    [SerializeField] public string targetSceneName;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        SceneLoader.Instance.LoadScene(targetSceneName);
    }
}
