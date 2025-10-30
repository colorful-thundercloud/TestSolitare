using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class Card : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    private Transform lastPlace, newPlace, canvas;

    private void Start()
    {
        canvas = GameObject.Find("Canvas").transform;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
       if (transform.parent.TryGetComponent<CardStairs>(out _))
           if (transform.GetSiblingIndex() != transform.parent.childCount - 1)
           {
               for (int i = transform.parent.childCount - 1; i > transform.GetSiblingIndex(); i--)
               {
                   var child = transform.parent.GetChild(i);
                   child.SetParent(transform);
                   child.SetAsFirstSibling();
               }
           }
       
       lastPlace = transform.parent;
       transform.SetParent(canvas);
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (newPlace != lastPlace && newPlace != null && (transform.childCount == 0 || transform.childCount > 0 && newPlace.TryGetComponent<CardStairs>(out _)))
        {
            transform.SetParent(newPlace.transform);
            lastPlace = newPlace;
        }
        transform.SetParent(lastPlace.transform);

        if (transform.childCount <= 0) return;
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            var child = transform.GetChild(i);
            child.SetParent(lastPlace);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<Card>(out _))
            if (other.transform.parent.TryGetComponent<CardStairs>(out _))
            {
                newPlace = other.transform.parent;
                return;
            }
            else return;
        newPlace = other.transform;
    }
    
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.TryGetComponent<Card>(out _))
            if (other.transform.parent.TryGetComponent<CardStairs>(out _))
            {
                newPlace = other.transform.parent;
                return;
            }
            else return;
        newPlace = other.transform;
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent<Card>(out _)) return;
        if (other.transform == newPlace) newPlace = null;
    }

    
}
