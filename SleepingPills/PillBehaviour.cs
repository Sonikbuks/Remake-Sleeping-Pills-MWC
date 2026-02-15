using System.Collections.Generic;
using HutongGames.PlayMaker;
using SleepingPills;
using UnityEngine;

public class PillBehaviour : MonoBehaviour
{
    public List<GameObject> ShopList;

    public int Count = 15;

    private GameObject _register;

    private bool _bought;

    private bool _buying;

    private FsmBool _guiBuy;

    private FsmBool _guiUse;

    private FsmString _guiText;

    private const float _strength = 30f;

    private const float _speed = 3f;

    public static float Price => 999.95f;

    public static Vector3 CounterPos => new Vector3(-1736.849f, 4.08544f, 918.4596f);

    public static string ItemName => "plex sleeping pills";

    private void _swallow()
    {
        if (Count > 0 && global::SleepingPills.SleepingPills.Swallow(30f, 3f))
        {
            Count--;
        }
        if (Count <= 0)
        {
            Object.Destroy((Object)(object)((Component)this).gameObject);
        }
    }

    public void Activate()
    {
        ((Component)this).transform.parent = null;
        ((Object)((Component)this).gameObject).name = ItemName + "(Clone)";
        ((Component)this).gameObject.layer = LayerMask.NameToLayer("Parts");
        ((Component)this).gameObject.tag = "PART";
        ((Component)this).gameObject.GetComponent<Rigidbody>().isKinematic = false;
    }

    public void SetBought()
    {
        _bought = true;
    }

    private void _buy()
    {
        PlayMakerFSM component = _register.GetComponent<PlayMakerFSM>();
        FsmFloat fsmFloat = component.FsmVariables.GetFsmFloat("PriceTotal");
        fsmFloat.Value += Price;
        component.SendEvent("PURCHASE");
        _buying = true;
        ((Component)this).gameObject.SetActive(false);
    }

    private void _pay()
    {
        
        if (_buying)
        {
            ((Component)this).gameObject.SetActive(true);
            ((Component)this).transform.position = CounterPos;
            Activate();
            _buying = false;
            _bought = true;
            ShopList.Remove(((Component)this).gameObject);
        }
    }

    private void Awake()
    {
        _register = GameObject.Find("PERAPORTTI").transform.Find("Building/Store/Cashier/StoreCashRegister/CashRegisterLogic").gameObject;
        _guiBuy = PlayMakerGlobals.Instance.Variables.FindFsmBool("GUIbuy");
        _guiUse = PlayMakerGlobals.Instance.Variables.FindFsmBool("GUIuse");
        _guiText = PlayMakerGlobals.Instance.Variables.FindFsmString("GUIinteraction");
        GameHook.InjectStateHook(_register, "Purchase", delegate
        {
            _pay();
        });
    }

    private void Update()
    {
        
        bool keyDown = Input.GetKeyDown((KeyCode)323);
        bool buttonDown = cInput.GetButtonDown("Use");
        RaycastHit val = default(RaycastHit);
        RaycastHit hit;
        if (!Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out hit, 1f) ||
            hit.collider.gameObject != this.gameObject)
        {
            return;
        }
        if (_bought)
        {
            string value = ((global::SleepingPills.SleepingPills.OverdoseAmount <= 0f) ? $"sleeping pills ({Count} left)" : ((global::SleepingPills.SleepingPills.OverdoseAmount <= 50f) ? $"sleeping pills (already taken one) ({Count} left)" : $"sleeping pills (you still feel the effects of the last dose) ({Count} left)"));
            _guiUse.Value = true;
            _guiText.Value = value;
            if (buttonDown)
            {
                _swallow();
            }
        }
        else
        {
            _guiBuy.Value = true;
            _guiText.Value = $"{ItemName} ({Price} mk)";
            if (keyDown)
            {
                _buy();
            }
        }
    }
}
