using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARTapToPlace : MonoBehaviour
{
    public GameObject[] experimentPrefabs; // assign prefabs in inspector
    public GameObject spawnedObject { get; private set; }
    public int currentIndex = 0;

    private ARRaycastManager raycastManager;
    static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Awake()
    {
        raycastManager = GetComponent<ARRaycastManager>();
        if (raycastManager == null) Debug.LogWarning("ARRaycastManager missing.");
    }

    void Update()
    {
        if (Input.touchCount == 0) return;

        Touch touch = Input.GetTouch(0);
        if (touch.phase != TouchPhase.Began) return;

        if (raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            if (spawnedObject == null)
            {
                spawnedObject = Instantiate(experimentPrefabs[currentIndex], hitPose.position, hitPose.rotation);
            }
            else
            {
                spawnedObject.transform.position = hitPose.position;
            }
        }
    }

    public void NextExperiment()
    {
        if (experimentPrefabs.Length == 0) return;
        currentIndex = (currentIndex + 1) % experimentPrefabs.Length;
        ReplaceSpawned();
    }

    public void PrevExperiment()
    {
        if (experimentPrefabs.Length == 0) return;
        currentIndex = (currentIndex - 1 + experimentPrefabs.Length) % experimentPrefabs.Length;
        ReplaceSpawned();
    }

    private void ReplaceSpawned()
    {
        if (spawnedObject != null)
        {
            Vector3 pos = spawnedObject.transform.position;
            Quaternion rot = spawnedObject.transform.rotation;
            Destroy(spawnedObject);
            spawnedObject = Instantiate(experimentPrefabs[currentIndex], pos, rot);
        }
    }
}