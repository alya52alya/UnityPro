using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PortalButterHandler : MonoBehaviour, IClickable
{
    [SerializeField] private GameObject _portal;

    public void OnClick()
    {
        _portal.SetActive(true);
    }


    private void Awake()
    {
       
    }



    void Update()
    {
        
    }
}
