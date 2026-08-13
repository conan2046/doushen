using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace ProjectX.Migration
{
    [Serializable] public sealed class ProjectXPetEquipmentHero { public int id; public string name; public int quality; public int initial_star; public int[] recommended_suits; }
    [Serializable] public sealed class ProjectXPetEquipmentTemplate { public int id; public string name; public int part; public int suit; public int quality; public string icon; }
    [Serializable] public sealed class ProjectXPetEquipmentCatalog
    {
        public int schema_version; public string logical_id; public string protocol_contract;
        public int acceptance_hero_id; public int acceptance_equipment_template_id;
        public ProjectXPetEquipmentHero[] heroes; public ProjectXPetEquipmentTemplate[] equipment;
    }
    [Serializable] public sealed class ProjectXPetEquipmentItem
    {
        public uint uid; public int templateId; public int heroId; public int equippedPart;
        public int star = 1; public int stoneLevel; public bool locked;
    }
    [Serializable] public sealed class ProjectXPetEquipmentState
    {
        public int schemaVersion = 1; public int revision; public ProjectXPetEquipmentItem[] items = Array.Empty<ProjectXPetEquipmentItem>();
    }

    public sealed class ProjectXStandalonePetEquipmentService
    {
        public const uint AcceptanceUid = 18010001;
        private readonly ProjectXPetEquipmentCatalog catalog;
        public ProjectXStandalonePetEquipmentService(ProjectXStandaloneDataService data)
        {
            catalog = JsonUtility.FromJson<ProjectXPetEquipmentCatalog>(data.LoadTableJson("standalone.pet_equipment.catalog"));
            if (catalog == null || catalog.logical_id != "standalone.pet_equipment.catalog" ||
                catalog.protocol_contract != "projectx.standalone.pet-equipment.v1" || catalog.equipment?.Length != 60)
                throw new InvalidDataException("Pet equipment catalog failed runtime validation.");
            StatePath = Path.Combine(Application.persistentDataPath, "ProjectX", "Profiles", "pet_equipment.json");
        }
        public string StatePath { get; }
        public ProjectXPetEquipmentCatalog Catalog => catalog;
        public ProjectXPetEquipmentState EnsureAcceptanceItem()
        {
            ProjectXPetEquipmentState state = File.Exists(StatePath) ? Load() : new ProjectXPetEquipmentState();
            if (state.items.Any(item => item.uid == AcceptanceUid)) return state;
            var list = state.items.ToList();
            list.Add(new ProjectXPetEquipmentItem { uid = AcceptanceUid, templateId = catalog.acceptance_equipment_template_id });
            state.items = list.ToArray(); state.revision++; Save(state); return state;
        }
        public ProjectXPetEquipmentState Load()
        {
            if (!File.Exists(StatePath)) throw new FileNotFoundException("Pet equipment state missing.", StatePath);
            ProjectXPetEquipmentState state = JsonUtility.FromJson<ProjectXPetEquipmentState>(File.ReadAllText(StatePath, Encoding.UTF8));
            if (state == null || state.schemaVersion != 1 || state.items == null || state.items.GroupBy(item => item.uid).Any(g => g.Count() != 1))
                throw new InvalidDataException("Pet equipment state is invalid.");
            return state;
        }
        public ProjectXPetEquipmentState EquipAcceptanceItem()
        {
            ProjectXPetEquipmentState state = Load();
            ProjectXPetEquipmentItem item = state.items.Single(value => value.uid == AcceptanceUid);
            ProjectXPetEquipmentTemplate template = catalog.equipment.Single(value => value.id == item.templateId);
            if (catalog.heroes.Single(value => value.id == catalog.acceptance_hero_id).recommended_suits.Contains(template.suit) == false)
                throw new InvalidDataException("Acceptance equipment is not a source-recommended suit.");
            item.heroId = catalog.acceptance_hero_id; item.equippedPart = template.part; state.revision++; Save(state); return state;
        }
        public ProjectXPetEquipmentState UnequipAcceptanceItem()
        {
            ProjectXPetEquipmentState state = Load(); ProjectXPetEquipmentItem item = state.items.Single(value => value.uid == AcceptanceUid);
            item.heroId = 0; item.equippedPart = 0; state.revision++; Save(state); return state;
        }
        public void Save(ProjectXPetEquipmentState state)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(StatePath)); string temporary = StatePath + ".tmp";
            File.WriteAllText(temporary, JsonUtility.ToJson(state, true) + "\n", new UTF8Encoding(false));
            if (File.Exists(StatePath)) { string backup = StatePath + ".replace-backup"; try { File.Replace(temporary, StatePath, backup); } finally { if (File.Exists(backup)) File.Delete(backup); } }
            else File.Move(temporary, StatePath);
        }
    }
}
