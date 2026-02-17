using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using System.Collections.Generic;

public class GPSTracker : MonoBehaviour
{

    public GameObject pokemonPrefab; 
    private GameObject spawnedObject;
    private bool isSpawned = false;
    private double targetLat = 37.19216540167725; 
    private double targetLon = -3.6167304620255285;
    private float detectionRadius = 15f; 

    public TextMeshProUGUI gpsStatusText;
    private ARRaycastManager raycastManager;

    public double currentLat;
    public double currentLon;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        raycastManager = FindObjectOfType<ARRaycastManager>();

        if(!Input.location.isEnabledByUser) return;
        Input.location.Start();
        //Input.compass.enabled = true;
    }

    // Update is called once per frame
    void Update()
    {
      //  UIManager.Instance.MostrarMensaje(Input.location.status.ToString());
        if(Input.location.status == LocationServiceStatus.Running)
        {
            currentLat = Input.location.lastData.latitude;
            currentLon = Input.location.lastData.longitude;

            double distance = CalculateDistance(currentLat, currentLon, targetLat, targetLon); 
            if(distance <= detectionRadius && !isSpawned) 
            {
              //  UIManager.Instance.MostrarMensaje("Has encontrado un objeto!");
                SpawnObjectInAR_Plane();
            }
            else
            {
                gpsStatusText.text = $"GPS Movil: {currentLat}, {currentLon}  Target (Google) : {targetLat}, {targetLon}  Distancia: {distance} metros";
            }
        }

    }

    double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        double R = 6371000; // Radio de la Tierra en metros
        double dLat = ToRadians(lat2 - lat1);
        double dLon = ToRadians(lon2 - lon1);

        double a = Mathf.Sin((float)dLat / 2) * Mathf.Sin((float)dLat / 2) +
                   Mathf.Cos((float)ToRadians(lat1)) * Mathf.Cos((float)ToRadians(lat2)) *
                   Mathf.Sin((float)dLon / 2) * Mathf.Sin((float)dLon / 2);

        double c = 2 * Mathf.Atan2(Mathf.Sqrt((float)a), Mathf.Sqrt((float)(1 - a)));
        return R * c;
    }

    double ToRadians(double degrees) => degrees * Mathf.PI / 180;

    void SpawnObjectInAR()
    {
        Vector3 spawnPosition = Camera.main.transform.position + Camera.main.transform.forward * 2f;

        spawnPosition.y = -1.5f;

        spawnedObject = Instantiate(pokemonPrefab, spawnPosition, Quaternion.identity);
        isSpawned = true;
    }

    void SpawnObjectInAR_Plane()
    {
        List<ARRaycastHit> hits = new List<ARRaycastHit>();
        if(raycastManager.Raycast(
            new Vector2(Screen.width/2, Screen.height/2),
            hits,
            UnityEngine.XR.ARSubsystems.TrackableType.Planes))
        {
            Instantiate(pokemonPrefab, hits[0].pose.position, Quaternion.identity);
            isSpawned = true;
        }
    }
}