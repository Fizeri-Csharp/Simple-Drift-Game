using Michsky.MUIP;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MoonChsarp.Main
{
    public class SelectCarRow : MonoBehaviour
    {
        [SerializeField]
        private CarData carData;


        [Header("UI")]
        public GameObject LockState;
        public TextMeshProUGUI LockStateText;
        public Button SelectButton;
        public CustomToggle Customtoggle;
        public Toggle toggle;



        private void Start()
        {
            CheckLockState();
            if (isSelected())
            {
                toggle.isOn = true;
                Customtoggle.UpdateState();
                FindAnyObjectByType<SelectCarController>().SelectedCar = this.gameObject;
            }
            else
            {
                toggle.isOn = false;
                Customtoggle.UpdateState();
            }
            SelectButton.onClick.AddListener(SelectCar);
        }


        protected void CheckLockState()
        {
            if (!carData.ISopen())
            {
                SelectButton.interactable = false;
                toggle.gameObject.SetActive(false);
                LockState.SetActive(true);
                LockStateText.text = $"Need {carData.TargetDriftScore} Max Score";
            }
            else
            {
                toggle.gameObject.SetActive(true);
                SelectButton.interactable = true;
                LockState.SetActive(false);
            }
        }


        public bool isSelected()
        {
            if(PlayerPrefs.GetString("SelectedCar") == carData.Mark + "_" + carData.Model)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        protected void SelectCar()
        {
            if (PlayerPrefs.HasKey("SelectedCar"))
            {
                FindAnyObjectByType<SelectCarController>().removeSelectUI();
            }

            toggle.isOn = true;
            Customtoggle.UpdateState();
            string carAssetName = carData.Mark +"_"+ carData.Model;
            PlayerPrefs.SetString("SelectedCar", carAssetName);
            FindAnyObjectByType<SelectCarController>().SelectedCar = this.gameObject;
        }

    }

}

