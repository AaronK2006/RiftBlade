using UnityEngine;
using UnityEngine.Rendering.Universal;

public class GlowScript : MonoBehaviour
{   
    
    public Light2D _light;
    private bool isPowered = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _light.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {   
        //Temp Glow using key toggle
        if (Input.GetKey(KeyCode.RightAlt))
        {
            if (isPowered)
            {
                _light.enabled = false;
                isPowered = false;
            }else
            {
                _light.enabled = true;
                isPowered = true;
            }
        }
    }
}
