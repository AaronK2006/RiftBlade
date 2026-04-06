using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

[ExecuteAlways]
public class GlowScript : MonoBehaviour
{

    public Light2D _light;


    private void Awake()
    {
        ApplyGlow();
    }

    private void OnValidate()
    {
        ApplyGlow();
    }

    public void ApplyGlow()
    {
        Loot loot = GetComponentInParent<Loot>();
        if (loot == null || loot.itemSO == null || _light == null) return;

        ItemSO itemSO = loot.itemSO;

        if (itemSO.glow)

        {
            _light.enabled = true;
            _light.color = itemSO.glowColor;
            _light.intensity = itemSO.glowIntensity;
            _light.pointLightOuterRadius = itemSO.glowRadius;
        }
        else
        {
            _light.enabled = false;
        }
    }
}


   

