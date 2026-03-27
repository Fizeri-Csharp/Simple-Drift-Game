using Michsky.MUIP;
using MoonChsarp.Main;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectCarController : MonoBehaviour
{
    public GameObject SelectedCar;
    public Transform _content;


    private void Start()
    {
       
    }

   

    public void removeSelectUI()
    {
        var customtoggle = SelectedCar.transform.Find("Toggle - Standard").gameObject.GetComponent<CustomToggle>();
        var toggle = customtoggle.gameObject.GetComponent<Toggle>();
        toggle.isOn = false;
        customtoggle.UpdateState();
    }

}
