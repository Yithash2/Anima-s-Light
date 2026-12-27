using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class FXManager : MonoBehaviour
{
    public static FXManager Instance {get; protected set;}
    void Awake()
    {
        if(Instance != null){
            Debug.Log("Found more then one TotalDeathCounter, and destoyed it");
            Destroy(this.gameObject);
            return;
        }
        Instance = this;

    }

    private void Update()
    {
        _doHueShift = PlayerPrefs.GetInt("DoHueShift") == 1;

    }

    void Start(){
        //_hueAdjustments.hueShift.value = 0f;
    }

    public void WaterTint(bool active){
        _waterTintFX.SetActive(active);
        
    }

    public void LerpHue(float lerpValue){

        /*if (!_doHueShift) return;

        lerpValue = Mathf.Clamp(lerpValue, 0, 1);
        
        float _targetHue = 95f;
        float _originalHue = 0f;

        
        float _hue = Mathf.Lerp(_targetHue,_originalHue, lerpValue);
        
        _hueAdjustments.hueShift.value = _hue;*/
        
        if(lerpValue < 0.5f)
        {
            _hueShiftMaterial.SetInt("_DoPaletteSwap", 1);
        }
        else
        {
            _hueShiftMaterial.SetInt("_DoPaletteSwap", 0);
        }
    }

    bool _doHueShift = true;
    [SerializeField] Image _speedLineImage;
    [SerializeField] GameObject _waterTintFX;

    [SerializeField] Material _hueShiftMaterial;
    ColorAdjustments _hueAdjustments;
}
