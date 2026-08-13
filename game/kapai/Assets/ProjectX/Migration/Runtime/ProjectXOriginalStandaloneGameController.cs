using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public sealed class ProjectXOriginalStandaloneGameController : MonoBehaviour
    {
        [SerializeField] private GameObject mainHud;
        [SerializeField] private ProjectXOriginalRoleUiController roleUi;
        [SerializeField] private ProjectXOriginalPetEquipmentController petEquipmentUi;
        [SerializeField] private Button roleButton;
        [SerializeField] private Button bagButton;
        [SerializeField] private Button petButton;
        [SerializeField] private Button roleCloseButton;
        [SerializeField] private Button petCloseButton;

        public bool MainHudOpen => mainHud != null && mainHud.activeSelf;
        public ProjectXOriginalRoleUiController RoleUi => roleUi;
        public ProjectXOriginalPetEquipmentController PetEquipmentUi => petEquipmentUi;

        public void Configure(GameObject hud, ProjectXOriginalRoleUiController role,
            ProjectXOriginalPetEquipmentController pet, Button openRole, Button openBag, Button openPet,
            Button roleClose, Button petClose)
        {
            mainHud = hud;
            roleUi = role;
            petEquipmentUi = pet;
            roleButton = openRole;
            bagButton = openBag;
            petButton = openPet;
            roleCloseButton = roleClose;
            petCloseButton = petClose;
            Bind();
            ShowMain();
        }

        private void Awake()
        {
            Bind();
            if (mainHud != null && roleUi != null && petEquipmentUi != null) ShowMain();
        }

        private void Bind()
        {
            if (roleButton == null) return;
            roleButton.onClick.AddListener(OpenRole);
            bagButton.onClick.AddListener(OpenBag);
            petButton.onClick.AddListener(OpenPetEquipment);
            roleCloseButton.onClick.AddListener(ShowMain);
            petCloseButton.onClick.AddListener(ShowMain);
        }

        public void ShowMain()
        {
            if (mainHud == null || roleUi == null || petEquipmentUi == null) return;
            mainHud.SetActive(true);
            roleUi.Close();
            petEquipmentUi.Close();
        }

        public void OpenRole()
        {
            if (mainHud == null || roleUi == null || petEquipmentUi == null) return;
            mainHud.SetActive(false);
            petEquipmentUi.Close();
            roleUi.Open();
        }

        public void OpenBag()
        {
            OpenRole();
            roleUi.SelectTab(2);
        }

        public void OpenPetEquipment()
        {
            if (mainHud == null || roleUi == null || petEquipmentUi == null) return;
            mainHud.SetActive(false);
            roleUi.Close();
            petEquipmentUi.Open();
        }
    }
}
