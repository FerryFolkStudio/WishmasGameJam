using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class TrapScript : MonoBehaviour
{
    public bool isTrapActive = false;

    [SerializeField] private GameObject deathCone;
    [SerializeField] private GameObject trapLight;

    [SerializeField] private float coneGrowthRate = 1.0f;
    [SerializeField] private float lightGrowthRate = 1.0f;

    void Update()
    {
        if (isTrapActive)
        {
            deathCone.SetActive(true);
            trapLight.SetActive(true);
            deathCone.transform.localScale += new Vector3(0, 0, coneGrowthRate) * Time.deltaTime;
            //increase trapLight emission range over time
            Light light = trapLight.GetComponent<Light>();
            light.range += lightGrowthRate * Time.deltaTime;
        }

        else
        {
            deathCone.SetActive(false);
            trapLight.SetActive(false);
            //reset trapLight emission range
            Light light = trapLight.GetComponent<Light>();
            light.range = 0;
            //reset deathCone scale
            deathCone.transform.localScale = new Vector3(100, 100, 0);
        }
    }
}
