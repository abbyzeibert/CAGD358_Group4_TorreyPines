using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.UI;
using Unity.Scripting.LifecycleManagement;
public class MultiScanManager : MonoBehaviour
{
    //prefabs to scan
    [SerializeField] List<GameObject> prefabsToSpawn = new List<GameObject>();

    //ARTrackedImageManager reference
    //public ARTrackedImageManager imageManager;
    public ARTrackedImageManager imageManager;
    public XRReferenceImageLibrary imageLibrary;
    private bool shouldScan = true;
    public Button backButton;

    //Dictionary to reference spawned prefabs with tracked image name
    private Dictionary<string, GameObject> arObjects;

    //Initialization and references assigning
    private void Start()
    {
        //imageManager = gameObject.AddComponent<ARTrackedImageManager>();
        imageManager.enabled = true;
        imageManager.referenceLibrary = imageLibrary;
        if (imageManager == null) return;
        imageManager.trackablesChanged.AddListener(OnImagesTrackedChanged);
        arObjects = new Dictionary<string, GameObject>();
        SetupSceneElements();
    }

    private void OnDestroy()
    {
        imageManager.trackablesChanged.RemoveListener(OnImagesTrackedChanged);
    }

    //setup scene elements
    private void SetupSceneElements()
    {
        foreach (GameObject prefab in prefabsToSpawn)
        {
            var arObject = Instantiate(prefab, Vector3.zero, Quaternion.identity);
            arObject.name = prefab.name;
            arObject.gameObject.SetActive(false);
            arObjects.Add(arObject.name, arObject);
        }
    }

    //update traccked images and prefabs
    private void OnImagesTrackedChanged(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)
    {
        if (shouldScan)
        {
            foreach (var trackedImage in eventArgs.added)
            {
                UpdateTrackedImage(trackedImage);
            }
            foreach (var trackedImage in eventArgs.updated)
            {
                UpdateTrackedImage(trackedImage);
            }
            /*foreach (ARTrackedImage trackedImage in eventArgs.added)
            {
               UpdateTrackedImage(trackedImage);
            }*/
        }
        /*else if (backButton.IsActive() == false)
        {
            foreach (var trackedImage in eventArgs.added)
            {
                RemoveScannedAnimal(trackedImage);
            }
            foreach (var trackedImage in eventArgs.updated)
            {
                RemoveScannedAnimal(trackedImage);
            }
            foreach (var trackedImage in eventArgs.removed)
            {
                RemoveScannedAnimal(trackedImage.Value);
            }
            RemoveScannedAnimal();
            shouldScan = true;
        }*/
    }
    private void UpdateTrackedImage(ARTrackedImage trackedImage)
    {
        if (trackedImage == null) return;
        /*if (trackedImage.trackingState is TrackingState.Limited or TrackingState.None)
        {
            arObjects[trackedImage.referenceImage.name].gameObject.SetActive(false);
        }
        */
        //Currently some error with switching images, loaded first fine, then covered first and scanned
        //another, flickered a bit between first and other, usually settling on first but eventually swapped to second
        //Then couldn't swap back to first, no flickering or anything.  Should try printing prevname and stuff..
        //Update: Only cottontail causes this?  Swapping between deer and coyote worked fine, swapping to cottontail fine
        //But can't scan other codes once on cottontail??  Unsure whats causing this, needs further testing.
        /*if (prevName != "None" && trackedImage.referenceImage.name != prevName)
        {
            arObjects[prevName].gameObject.SetActive(false);
        }
        Debug.Log("Objects!!:");
        foreach (var curImages in arObjects)
        {
            Debug.Log(curImages.Key);
        }*/
        arObjects[trackedImage.referenceImage.name].gameObject.SetActive(true);
        arObjects[trackedImage.referenceImage.name].transform.position = trackedImage.transform.position;
        arObjects[trackedImage.referenceImage.name].transform.rotation = trackedImage.transform.rotation;
        shouldScan = false;
        //backButton.gameObject.SetActive(true);
    }

    public void RemoveScannedAnimal()
    {
        //arObjects[trackedImage.referenceImage.name].gameObject.SetActive(false);
        foreach (var prefabsToSpawn in arObjects)
        {
            prefabsToSpawn.Value.gameObject.SetActive(false);
        }
        Destroy(imageManager);
        StartCoroutine(AddTrackedImageManager());
    }

    public IEnumerator AddTrackedImageManager()
    {
        yield return new WaitForSeconds(0.1f);
        imageManager = gameObject.AddComponent<ARTrackedImageManager>();
        imageManager.enabled = true;
        imageManager.referenceLibrary = imageLibrary;
        imageManager.trackablesChanged.AddListener(OnImagesTrackedChanged);
        arObjects = new Dictionary<string, GameObject>();
        shouldScan = true;
    }

    private void Update()
    {
        imageManager.enabled = true;      
    }
}
