using System.Collections; 
using System.Collections.Generic; 
using UnityEngine; 
public class meshtoggler : MonoBehaviour
{
    public GameObject CarObject; 
private bool isActive=true; 
public void Toggle()
    {
        if (isActive)
        {
            CarObject.SetActive(false); 
isActive=false;
        }
        else{ 
CarObject.SetActive(true); 
isActive=true; 
}
    }
}