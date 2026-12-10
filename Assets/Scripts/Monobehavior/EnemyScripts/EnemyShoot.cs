using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using static HoppingController;

public class EnemyShoot : MonoBehaviour
{
    [SerializeField]
    private LayerMask shootMask;
    [SerializeField]
    private float shootDistance;
    [SerializeField]
    private Transform rayPos;
    [SerializeField]
    private GunShoot gunScript;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    { 
        if(gunScript == null)
        {
            return;
        }

        Debug.DrawRay(rayPos.position, transform.forward * shootDistance, Color.red);
        if (Physics.Raycast(rayPos.position, transform.forward, out RaycastHit hit, shootDistance, shootMask)){
            gunScript.Fire(hit.point);
        }

    }
}
