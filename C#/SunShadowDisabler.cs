using Godot;
using System;

public partial class SunShadowDisabler : Node, IActivatable
{

    [Export]
    GameSettingsSunShadowsLoader sunLight;
    [Export]
    float newLightEnergy = 0.4f;
    [Export]
    bool saveToWorldData = true;

    float oldLightEnergy = -1f;



    public override void _Ready()
    {
        if(saveToWorldData)
        {
            // get if disabler was already activated
            var wasActivated = WorldData.data.CheckActivatedObjects(this);

            if(wasActivated)
            {
                if(oldLightEnergy == -1f)
                {
                    oldLightEnergy = sunLight.LightEnergy;
                }

                sunLight.shadowOffForLevel = true;
                sunLight.ShadowEnabled = false;
                sunLight.LightEnergy = newLightEnergy;
            }
        }
    }



    public void Activate()
    {
        if(oldLightEnergy == -1f)
        {
            oldLightEnergy = sunLight.LightEnergy;
        }

        sunLight.shadowOffForLevel = true;
        sunLight.ShadowEnabled = false;
        sunLight.LightEnergy = newLightEnergy;

        if(saveToWorldData == true)
        {            
            // save to activated objects
            WorldData.data.ActivateObject(this);
        }
    }



    public void Deactivate()
    {
        sunLight.shadowOffForLevel = false;
        sunLight.ShadowEnabled = true;
        sunLight.LightEnergy = oldLightEnergy;

        if(saveToWorldData == true)
        {            
            // remove from to activated objects
            WorldData.data.DeactivateObject(this);
        }
    }
}