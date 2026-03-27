using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using Michsky.MUIP;
using MoonChsarp.Manager.Welcome;

namespace MoonChsarp.Main.SelectRoad
{
    public class SelectRoadController : MonoBehaviour
    {
        private List<Road> _allRoads = new();
        private string path = "Roads/Roads List";

        public Transform _content;

        public GameObject _selectRoadPrefab;

        private List<MapSelectRow> _selectRoadRows = new();

        public ButtonManager PlayButton;

        private void Awake()
        {
            PlayButton.Interactable(false);
            PlayButton.UpdateUI();

            PlayButton.onClick.AddListener(WelcomeController.Play);
            var Asset = Resources.Load<RoadsList>(path);
            if (Asset != null)
            {
                foreach (Road r in Asset.roads_List)
                {
                    _allRoads.Add(r);
                }
            }
            else
            {
                Debug.LogError("Error: Njt found RoadList asset!");
            }
        }

        private void Start()
        {
            foreach(Road road in _allRoads)
            {
               GameObject go = Instantiate(_selectRoadPrefab,_content,false);
                var view = go.GetComponent<MapSelectRow>();
                if (view != null)
                {
                    view.Title.text = road.name;
                    view.Preview.sprite = road.Preview;
                    _selectRoadRows.Add(view);
                    view.SelectMapButton.onClick.AddListener(() =>
                    {
                        OnSelectedRoad(view.SelectToggle, road.SceneName);
                    });
                    go.gameObject.SetActive(true);

                }
                else
                {
                    Debug.LogError("MapSelectRoad not set on prefab!");
                }
            }
        }

        private void OnSelectedRoad(Toggle t,string sceneName)
        {
            PlayerPrefs.SetString("SelectMap", sceneName);
            for (int i = 0; i < _selectRoadRows.Count; i++)
            {
                var toggle = _selectRoadRows[i].SelectToggle;
                toggle.isOn = false;
                toggle.gameObject.GetComponent<CustomToggle>().UpdateState();

            }
            t.isOn = true;
            t.gameObject.GetComponent<CustomToggle>().UpdateState();
            PlayButton.Interactable(true);
            PlayButton.UpdateUI();
        }


    }
}

