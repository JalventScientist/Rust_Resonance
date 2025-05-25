using System.Collections;
using UnityEngine;

public class GenerateSignal : MonoBehaviour
{
    [SerializeField] GameObject mainSingal;
    GameObject CollectionSource;

    WaitForSeconds WaitTime = new WaitForSeconds(120f);
    WaitForFixedUpdate WaitFix = new WaitForFixedUpdate();
    [SerializeField] int SignalCount = 20; // Number of signals to generate each time

    private void Start()
    {
        CollectionSource = GameObject.FindGameObjectWithTag("IndicatorList");
        StartCoroutine(GenerateLoop());
    }

    IEnumerator GenerateLoop()
    {
        while (true)
        {
            for (int i = 0; i < SignalCount; i++)
            {
                CreateSig();
                yield return WaitFix;
            }
            yield return WaitTime;
        }
    }

    void CreateSig()
    {
        GameObject cln = Instantiate(mainSingal, transform.position, Quaternion.identity);
        SignalAnim script = cln.transform.GetChild(0).GetComponent<SignalAnim>();
        script.AzElData = new Vector2(Random.Range(0, 360), Random.Range(-90, 90));
        cln.transform.parent = CollectionSource.transform;
        cln.transform.localPosition = Vector3.zero; // Reset local position to avoid offset
    }
}
