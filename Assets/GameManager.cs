using UnityEngine;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject[] points;
    public float detectionRadius = 0.5f;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI pointsText;
    public Button restartButton;
    public GameObject playerBall;

    private int currentPoint = 0;
    private int errors = 0;
    private float startTime;
    private List<string> sessionData = new List<string>();
    private int attempt = 1;
    private bool finished = false;
    private Vector3 ballStartPosition;

    void Start()
    {
        ballStartPosition = playerBall.transform.position;
        startTime = Time.time;
        sessionData.Add("attempt,point,time,errors");
        restartButton.gameObject.SetActive(false);
        restartButton.onClick.AddListener(Restart);
    }

    void Update()
    {
        if (finished) return;

        float elapsed = Time.time - startTime;
        timerText.text = "Tiempo: " + elapsed.ToString("F1") + "s";
        pointsText.text = "Puntos: " + currentPoint + "/5";

        if (currentPoint >= points.Length) return;

        GameObject target = points[currentPoint];
        float distance = Vector3.Distance(
            playerBall.transform.position,
            target.transform.position
        );

        if (distance < detectionRadius)
        {
            sessionData.Add(attempt + "," + (currentPoint + 1) + "," + elapsed.ToString("F2") + "," + errors);
            Debug.Log("Punto " + (currentPoint + 1) + " alcanzado en " + elapsed.ToString("F2") + "s");
            currentPoint++;

            if (currentPoint >= points.Length)
            {
                finished = true;
                timerText.text = "Completado en: " + elapsed.ToString("F1") + "s";
                pointsText.text = "Intento " + attempt + " completado!";
                restartButton.gameObject.SetActive(true);
                SaveData();
            }
        }
    }

    void Restart()
    {
        attempt++;
        currentPoint = 0;
        errors = 0;
        finished = false;
        startTime = Time.time;
        playerBall.transform.position = ballStartPosition;
        restartButton.gameObject.SetActive(false);
        pointsText.text = "Puntos: 0/5";
    }

    void SaveData()
    {
        string path = Application.persistentDataPath + "/training_data.csv";
        File.WriteAllLines(path, sessionData);
        Debug.Log("Datos guardados en: " + path);
    }
}