using System;
using UnityEngine;

public class Deck : MonoBehaviour
{
    private void OnTransformChildrenChanged()
    {
        int childrenCount = transform.childCount;
        if (childrenCount == 0) return;
        
        transform.GetChild(childrenCount - 1).position = transform.position;
        transform.GetChild(childrenCount - 1).gameObject.SetActive(true);
        if (childrenCount > 1)
            transform.GetChild(childrenCount - 2).gameObject.SetActive(false);
    }
}
