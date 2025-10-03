using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/*
    This class is a decoration
    Attach it to the object you want to expand and shrink over time 
    It makes game to look more attractive
    
    [수정사항]
    - approachSpeed를 0.005f에서 0.002f로 줄여 더 느린 애니메이션
    - growthBound를 1.05f에서 1.03f로 줄여 더 미세한 확대
    - shrinkBound를 0.95f에서 0.97f로 늘려 더 미세한 축소
*/

public class Pulse : MonoBehaviour {

    // 속도를 더 느리게 조정 (기존 0.005f → 0.002f)
    public float approachSpeed = 0.002f;
    
    // 확대/축소 범위를 더 작게 조정하여 부드러운 효과
    public float growthBound = 1.03f;  // 기존 1.05f → 1.03f
    public float shrinkBound = 0.97f;  // 기존 0.95f → 0.97f
    
    private float currentRatio = 1;
    private Coroutine routine;

    private void OnEnable()
    {
        routine = StartCoroutine(PulseEffect());
    }

    IEnumerator PulseEffect()
    {
        // Run this indefinitely
        while (true)
        {
            // Get bigger for a few seconds
            while (currentRatio != growthBound)
            {
                // Determine the new ratio to use
                currentRatio = Mathf.MoveTowards(currentRatio, growthBound, approachSpeed);
 
                // Update our text element
                transform.localScale = Vector3.one * currentRatio;

                yield return new WaitForEndOfFrame();
            }
 
            // Shrink for a few seconds
            while (currentRatio != shrinkBound)
            {
                // Determine the new ratio to use
                currentRatio = Mathf.MoveTowards(currentRatio, shrinkBound, approachSpeed);
 
                // Update our text element
                transform.localScale = Vector3.one * currentRatio;
 
                yield return new WaitForEndOfFrame();
            }
        }
    }

    public void Stop()
    {
        StopCoroutine(routine);
    }
}