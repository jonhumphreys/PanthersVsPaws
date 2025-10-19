using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoroutineTest : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        print("Starting couroutine!");
        StartCoroutine(WaitForFourSecondsCoroutine());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // i am ethan
    IEnumerator WaitForFourSecondsCoroutine()
    {
        // turn off the ability that's on cooldown
        yield return new WaitForSeconds(4);
        print("Done waiting 4 seconds");
        // turn it back on
    }
}
