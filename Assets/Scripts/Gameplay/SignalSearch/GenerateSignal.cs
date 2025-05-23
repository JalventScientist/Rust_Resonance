using System.Collections;
using UnityEngine;

public class GenerateSignal : MonoBehaviour
{
    float Ticks = 0;
    public bool PausedGeneration = false;

    [SerializeField] GameObject mainSingal;


    private void FixedUpdate()
    {
        if(!PausedGeneration)
        {
            Ticks += Time.fixedDeltaTime;
            if (Ticks >= 1.0f)
            {
                Ticks = 0;
                CreateSig();
            }
        }
    }

    void CreateSig()
    {
        GameObject cln = Instantiate(mainSingal, transform.position, Quaternion.identity);

    }
}
