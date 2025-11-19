using UnityEngine;
using UnityEngine.InputSystem;
 
public class Script : MonoBehaviour
{
    public GameObject bouletPrefab;
    public InputActionReference mousePos;
    public InputActionReference mouseClick;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float throwForce;
    public bool isDragging = false;
    public Vector3 startPosition;
    Rigidbody bouletRigid;
    void Update()
    {
        if(mouseClick.action.WasPerformedThisFrame() && isDragging == false)
        {
            isDragging = true;

            Vector3 mouse3D = mousePos.action.ReadValue<Vector2>();
            mouse3D = new Vector3(mouse3D.x, mouse3D.y, -Camera.main.transform.position.z);
            Vector3 spawnPos = Camera.main.ScreenToWorldPoint(mouse3D);
 
            startPosition = spawnPos;

            bouletRigid = Instantiate(bouletPrefab, spawnPos, Quaternion.identity).GetComponent<Rigidbody>();
            bouletRigid.isKinematic = true;

        }

        if(mouseClick.action.WasReleasedThisFrame() && isDragging == true)
        {
            isDragging = false; 

            Vector3 mouse3D = mousePos.action.ReadValue<Vector2>();
            mouse3D = new Vector3(mouse3D.x, mouse3D.y, -Camera.main.transform.position.z);
            Vector3 spawnPos = Camera.main.ScreenToWorldPoint(mouse3D);
            Vector3 throwVector = startPosition - spawnPos;
            
            bouletRigid.isKinematic = false;
            bouletRigid.AddForce(throwVector * throwForce);
        }
    }
}