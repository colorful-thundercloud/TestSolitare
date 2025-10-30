using System;
using UnityEngine;

public class CardStairs : MonoBehaviour
{
    private int lastChildrenCount;

    private void Start()
    {
        lastChildrenCount = 0;
    }

    private void OnTransformChildrenChanged()
    {
        int childrenCount = transform.childCount;
        
        if (lastChildrenCount < childrenCount)
            transform.GetChild(childrenCount - 1).position = transform.position - new Vector3(0, (childrenCount-1) * 10, 0);
        
        lastChildrenCount = childrenCount;
    }
}
