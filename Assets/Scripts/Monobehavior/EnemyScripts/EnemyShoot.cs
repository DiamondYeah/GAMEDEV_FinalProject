using UnityEngine;

public class EnemyShoot : MonoBehaviour
{

    [SerializeField]
    private Transform rayPos;
    [SerializeField]
    private GunShoot gunScript;

    private EnemyController cotroller;
    private EnemyStats stats;


    // Awake is called when loading an instance of a script component. Mainly used for initializing and instantiating objects
    private void Awake()
    {
        cotroller = GetComponent<EnemyController>();
    }

    private void Start()
    {
        stats = cotroller.runtimeStats;
    }

    // Update is called once per frame
    void Update()
    { 
        if(gunScript == null)
        {
            return;
        }

        Debug.DrawRay(rayPos.position, transform.forward * stats.shootDistance, Color.red);
        if (Physics.Raycast(rayPos.position, transform.forward, out RaycastHit hit, stats.shootDistance, stats.shootMask)){
            gunScript.Fire(hit.point);
        }

    }
}
