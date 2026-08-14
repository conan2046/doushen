using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public sealed class ProjectXOriginalStandaloneGameController : MonoBehaviour
    {
        [SerializeField] private GameObject mainHud;
        [SerializeField] private GameObject roleWindowPrefab;
        [SerializeField] private Transform windowMount;
        [SerializeField] private ProjectXOriginalPetEquipmentController petEquipmentUi;
        [SerializeField] private Button roleButton;
        [SerializeField] private Button bagButton;
        [SerializeField] private Button petButton;
        [SerializeField] private Button petCloseButton;
        private ProjectXOriginalRoleUiController roleUi;
        private ProjectXLuaRoleWindowController luaRoleUi;
        private GameObject roleWindowInstance;

        public bool MainHudOpen => mainHud != null && mainHud.activeSelf;
        public ProjectXOriginalRoleUiController RoleUi => roleUi;
        public ProjectXOriginalPetEquipmentController PetEquipmentUi => petEquipmentUi;

        public void Configure(GameObject hud, GameObject rolePrefab, Transform mount,
            ProjectXOriginalPetEquipmentController pet, Button openRole, Button openBag, Button openPet,
            Button petClose)
        {
            mainHud = hud;
            roleWindowPrefab = rolePrefab;
            windowMount = mount;
            petEquipmentUi = pet;
            roleButton = openRole;
            bagButton = openBag;
            petButton = openPet;
            petCloseButton = petClose;
            Bind();
            ShowMain();
        }

        private void Awake()
        {
            Bind();
            if (mainHud != null && roleWindowPrefab != null && petEquipmentUi != null) ShowMain();
        }

        private void Bind()
        {
            if (roleButton == null) return;
            roleButton.onClick.RemoveListener(OpenRole);
            bagButton.onClick.RemoveListener(OpenBag);
            petButton.onClick.RemoveListener(OpenPetEquipment);
            petCloseButton.onClick.RemoveListener(ShowMain);
            roleButton.onClick.AddListener(OpenRole);
            bagButton.onClick.AddListener(OpenBag);
            petButton.onClick.AddListener(OpenPetEquipment);
            petCloseButton.onClick.AddListener(ShowMain);
        }

        public void ShowMain()
        {
            if (mainHud == null || petEquipmentUi == null) return;
            mainHud.SetActive(true);
            DestroyRoleWindow();
            petEquipmentUi.Close();
        }

        public void OpenRole()
        {
            OpenRoleTab(1);
        }

        public void OpenBag()
        {
            OpenRoleTab(2);
        }

        private void OpenRoleTab(int tab)
        {
            if (mainHud == null || roleWindowPrefab == null || petEquipmentUi == null) return;
            mainHud.SetActive(false);
            petEquipmentUi.Close();
            EnsureRoleWindow();
            if (luaRoleUi != null) luaRoleUi.Open(tab, OnLuaRoleClosed);
            else
            {
                roleUi.Open();
                roleUi.SelectTab(tab);
            }
        }

        public void OpenPetEquipment()
        {
            if (mainHud == null || petEquipmentUi == null) return;
            mainHud.SetActive(false);
            DestroyRoleWindow();
            petEquipmentUi.Open();
        }

        private void EnsureRoleWindow()
        {
            if (roleUi != null) return;
            Transform mount = windowMount != null ? windowMount : transform;
            GameObject instance = Instantiate(roleWindowPrefab, mount, false);
            instance.name = "RoleWindow";
            roleWindowInstance = instance;
            roleUi = instance.GetComponent<ProjectXOriginalRoleUiController>();
            luaRoleUi = instance.GetComponent<ProjectXLuaRoleWindowController>();
            if (roleUi == null)
                throw new MissingComponentException("Dynamic RoleWindow prefab has no ProjectXOriginalRoleUiController.");
            if (roleUi.CloseButton == null)
                throw new MissingReferenceException("Dynamic RoleWindow close button is missing.");
            if (luaRoleUi == null) roleUi.CloseButton.onClick.AddListener(ShowMain);
            ProjectXMainHudController hudController = mainHud.GetComponent<ProjectXMainHudController>();
            if (hudController != null)
            {
                roleUi.CombatPowerChanged += hudController.SetRuntimeCombatPower;
                hudController.SetRuntimeCombatPower(roleUi.CurrentCombatPower);
            }
        }

        private void DestroyRoleWindow()
        {
            if (roleUi == null) return;
            if (luaRoleUi != null) luaRoleUi.CloseSilently();
            else roleUi.Close();
            GameObject instance = roleWindowInstance != null ? roleWindowInstance : roleUi.gameObject;
            roleUi = null;
            luaRoleUi = null;
            roleWindowInstance = null;
            instance.SetActive(false);
            Destroy(instance);
        }

        private void OnLuaRoleClosed()
        {
            mainHud.SetActive(true);
            GameObject instance = roleWindowInstance;
            roleUi = null;
            luaRoleUi = null;
            roleWindowInstance = null;
            if (instance != null) Destroy(instance);
        }
    }
}
