using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Fizeri.Car;
using MoonChsarp.UI;
using MoonChsarp.Game.Utility;

public class GameController :MonoBehaviour
{
	[SerializeField] KeyCode NextCarKey = KeyCode.N;
	[SerializeField] UnityEngine.UI.Button NextCarButton;
	public static GameController Instance;
	public static CarController PlayerCar { get { return Instance.m_PlayerCar; } }
	public static bool RaceIsStarted { get { return true; } }
	public static bool RaceIsEnded { get { return false; } }

	CarController m_PlayerCar;
	List<CarController> Cars = new List<CarController>();

	[SerializeField]
	private GameObject LoadScene;

    [SerializeField]
    private Transform StartPosition;

    [SerializeField]
    private CameraController _camera;


    private void Start()
    {
        StartCoroutine(Load());
    }

    private void Init()
    {
        Instance = this;

        //Find all cars in current game.
        Cars.AddRange(GameObject.FindObjectsOfType<CarController>());
        Cars = Cars.OrderBy(c => c.name).ToList();

        foreach (var car in Cars)
        {
            var userControl = car.GetComponent<UserControl>();
            var audioListener = car.GetComponent<AudioListener>();

            if (userControl == null)
            {
                userControl = car.gameObject.AddComponent<UserControl>();
            }

            if (audioListener == null)
            {
                audioListener = car.gameObject.AddComponent<AudioListener>();
            }

            userControl.enabled = false;
            audioListener.enabled = false;
        }

        m_PlayerCar = Cars[0];
        m_PlayerCar.GetComponent<UserControl>().enabled = true;
        m_PlayerCar.GetComponent<AudioListener>().enabled = true;
    }


    private IEnumerator Load()
    {
        LoadScene.SetActive(true);

        
        AsyncOperation mapOp = SceneManager.LoadSceneAsync(PlayerPrefs.GetString("SelectMap"), LoadSceneMode.Additive);
        mapOp.allowSceneActivation = false;

        while (mapOp.progress < 0.9f)
        {
            LoadingController.UpdateLoadingText?.Invoke("Loading Map");
            yield return null; 
        }

        mapOp.allowSceneActivation = true;

        
        while (!mapOp.isDone)
        {
            yield return null;
        }

       
        var startPos = FindAnyObjectByType<StartPos>();
        if (startPos != null)
        {
            StartPosition = startPos.StartPositionTransform;
        }
        else
        {
            Debug.LogError("StartPos не найден на сцене TestMap!");
        }

       
        SpawnCar();
       
        AsyncOperation uiOp = SceneManager.LoadSceneAsync("GameHud", LoadSceneMode.Additive);
        uiOp.allowSceneActivation = false;

        while (uiOp.progress < 0.9f)
        {
            LoadingController.UpdateLoadingText?.Invoke("Loading Interface");
            yield return null;
        }

        uiOp.allowSceneActivation = true;

        
        while (!uiOp.isDone)
        {
            yield return null;
        }

       
        Init();

        yield return new WaitForSeconds(0.5f);
        LoadScene.SetActive(false);
    }

    private void SpawnCar()
    {
        GameObject CarPrefab = Resources.Load<CarController>($"Cars/{PlayerPrefs.GetString("SelectedCar")}").gameObject;
        if (CarPrefab != null)
        {
           GameObject go = Instantiate(CarPrefab, StartPosition.position,Quaternion.identity);
            _camera.target = go.transform.Find("CameraRect").gameObject.transform;
        }
    }
}
