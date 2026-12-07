using UnityEngine;
using UnityEngine.SceneManagement;

public class ReloadScene : MonoBehaviour
{
    public MultiScanManager managerRef;
    public void Reload()
    {
        managerRef.imageManager.subsystem.Destroy();
        SceneManager.LoadScene("TutorialScene");
    }
}
