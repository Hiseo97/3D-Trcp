using UnityEngine;

public class TitleUI : MonoBehaviour
{
    public void OnStartButtonClicked()
    {
        SceneLoader.Instance.LoadScene("BaseCampScene");
    }
}
