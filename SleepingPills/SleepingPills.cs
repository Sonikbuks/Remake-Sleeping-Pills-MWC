using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using MSCLoader;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace SleepingPills
{
    public class SleepingPills : Mod
    {
        private GameObject _bottle;

        private List<GameObject> _list;

        private GameObject stand;

        public static float AmountLeft = 0f;

        public static float FatigueSpeed = 1f;

        public static float OverdoseAmount = 0f;

        public static FsmFloat FatigueFsm;

        public static FsmFloat StressFsm;

        public static FsmFloat DrunkFsm;

        private static readonly List<Vector3> _pos = new List<Vector3>
    {
        new Vector3(-1736.887f, 4.35935f, 915.8618f),
        new Vector3(-1736.887f, 4.35935f, 915.9048f),
        new Vector3(-1736.887f, 4.35935f, 915.9485f)
    };
        public override string ID => "SleepingPills"; // Your (unique) mod ID 
        public override string Name => "Sleeping pills"; // Your mod name
        public override string Author => "Sonikbuks"; // Name of the Author (your name)
        public override string Version => "1.0.0"; // Version
        public override string Description => "Added PLEX Sleeping Pills"; // Short description of your mod 
        public override Game SupportedGames => Game.MyWinterCar;

        public override void ModSetup()
        {
            SetupFunction(Setup.OnLoad, Mod_OnLoad);
            SetupFunction(Setup.OnSave, OnSave);
            SetupFunction(Setup.Update, Update);
        }
        public SleepingPills()
        {
            PillSaveData.SavePath = Path.Combine(Application.persistentDataPath, "sleeping_pills.xml");
        }
        public static bool Swallow(float amount, float speed)
        {
            AmountLeft += amount;
            FatigueSpeed = speed;
            OverdoseAmount += amount;
            ModConsole.Print(string.Format("[Pills] Took a sleeping pill: {0}, speed: {1}, overdose: {2}", AmountLeft.ToString("0"), FatigueSpeed.ToString("0"), OverdoseAmount.ToString("0")));
            return true;
        }
        public void InitShop()
        {

            if (_list != null && _list.Count <= 0)
            {
                foreach (GameObject item in _list)
                {
                    Object.Destroy((Object)(object)item);
                }
            }
            _list = new List<GameObject>();
            for (int i = 0; i < 3; i++)
            {
                GameObject val = Object.Instantiate<GameObject>(_bottle);
                ((Object)val).name = "plex sleeping pills(Clone)";
                val.tag = "Untagged";
                val.layer = 0;
                val.transform.position = _pos[i];
                val.transform.rotation = Quaternion.Euler(0f, -90f, 0f);
                val.GetComponent<Rigidbody>().isKinematic = true;
                val.AddComponent<PillBehaviour>().ShopList = _list;
                _list.Add(val);
            }
            Object.Destroy((Object)(object)_bottle);
        }



        private void Mod_OnLoad()
        {
            
            AssetBundle obj = LoadAssets.LoadBundle("SleepingPills.Assets.pills");
            GameObject val = obj.LoadAsset<GameObject>("bottle.prefab");
            _bottle = Object.Instantiate<GameObject>(val);
            _bottle.name = "plex sleeping pills";
            Object.Destroy((Object)(object)val);
            GameObject ab = obj.LoadAsset<GameObject>("stand.prefab");
            stand = Object.Instantiate(ab);
            stand.transform.localPosition = new Vector3(-1736.887f, 4.387351f, 915.9059f);
            stand.transform.localEulerAngles = new Vector3(0f, 270f, 0f);
            obj.Unload(false);
            PillSaveData pillSaveData = PillSaveData.Deserialize<PillSaveData>(PillSaveData.SavePath);
            for (int i = 0; i < pillSaveData.Pos.Count; i++)
            {
                GameObject obj2 = Object.Instantiate<GameObject>(_bottle);
                obj2.transform.position = pillSaveData.Pos[i];
                obj2.transform.rotation = pillSaveData.Rot[i];
                PillBehaviour pillBehaviour = obj2.AddComponent<PillBehaviour>();
                pillBehaviour.ShopList = _list;
                pillBehaviour.Count = pillSaveData.PillCount[i];
                pillBehaviour.Activate();
                pillBehaviour.SetBought();
            }
            FatigueFsm = PlayMakerGlobals.Instance.Variables.FindFsmFloat("PlayerFatigue");
            StressFsm = PlayMakerGlobals.Instance.Variables.FindFsmFloat("PlayerStress");
            DrunkFsm = PlayMakerGlobals.Instance.Variables.FindFsmFloat("PlayerDrunk");
            InitShop();
        }
        public void OnSave()
        {
            
            PillSaveData pillSaveData = new PillSaveData(new List<Vector3>(), new List<Quaternion>(), new List<int>(), OverdoseAmount);
            foreach (GameObject item in from o in Object.FindObjectsOfType<GameObject>()
                                        where (Object)(object)o.GetComponent<PillBehaviour>() != (Object)null && !_list.Contains(o)
                                        select o)
            {
                pillSaveData.Pos.Add(item.transform.position);
                pillSaveData.Rot.Add(item.transform.rotation);
                pillSaveData.PillCount.Add(item.GetComponent<PillBehaviour>().Count);
            }
            PillSaveData.Serialize(pillSaveData, PillSaveData.SavePath);
        }
        public void Update()
        {
            if (AmountLeft > 0f)
            {
                float num = FatigueSpeed * Time.deltaTime;
                FsmFloat fatigueFsm = FatigueFsm;
                fatigueFsm.Value += num;
                AmountLeft -= num;
            }
            if (OverdoseAmount > 0f)
            {
                OverdoseAmount -= 0.3f * Time.deltaTime;
            }
            if (OverdoseAmount >= 100f)
            {
                StressFsm.Value = 800f;
                DrunkFsm.Value = 3f;
                ModConsole.Print("[Pills] !!!!Overdose!!!!");
                OverdoseAmount = 50f;
            }
        }
        
    }
}
