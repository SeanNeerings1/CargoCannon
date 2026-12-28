using UnityEngine;

public class CannonControls : MonoBehaviour
{
    // the 6 diffrent packages must be here through the class gameobject
    // Add a spawner for at the end of the cannon

    //the cannon need to be 2 seprate parts
    void Start()
    {
        
    }

    void Update()
    {
        //controls for cannon: Q for camera switching between truck driving and cannon shooting
        // A and D for moving the cannon's rotation with  transform.Rotate(0f, rotationSpeedY * Time.deltaTime, 0f); rotates base part
        // W and S for moving the cannon's rotation with  transform.Rotate(rotationSpeedX * Time.deltaTime, 0f, 0f); rotates the barrel
        // change bullet type by pressing R
    }

    /* 
    Math bit needs some added bits for a better calculation with a raycast 


     GameObject projectile = Instantiate(
            projectilePrefab,
            firePoint.position,
            Quaternion.identity
        );

        Rigidbody rb = projectile.GetComponent<Rigidbody>();

        Vector3 direction = (target.position - firePoint.position).normalized;

        Vector3 launchDirection = direction * launchForce
                                + Vector3.up * upwardForce;

        rb.AddForce(launchDirection, ForceMode.Impulse);
     
     
     
     */


}


