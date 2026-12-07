using UnityEngine;

public class BackButton : MonoBehaviour
{
    private MultiScanManager manager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = GameObject.Find("XR Origin (AR Rig)").GetComponent<MultiScanManager>();
    }

    public void PressedBack()
    {
        manager.RemoveScannedAnimal();
    }
}
