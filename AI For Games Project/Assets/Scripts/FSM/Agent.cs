using Unity.Jobs;
using UnityEngine;

public class Agent : MonoBehaviour
{
    StateManager sm = new StateManager();

    private IdleState idleState;
    private ChaseState chaseState;

    [SerializeField] float speed = 3.0f;
    [SerializeField] float rotationSpeed = 200.0f;
    [SerializeField] float stoppindDistance = 2.0f;


    public GameObject player;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        idleState = new IdleState(this);
        chaseState = new ChaseState(this);
        sm.ChangeState(idleState);
    }

    // Update is called once per frame
    void Update()
    {
        sm.Update();
    }

    public void FollowPlayer()
    {
        float angle_to_turn = CalculateAngle();
        Vector3 directionToPlayer = player.transform.position - transform.position;
        Vector3 cross = Cross(transform.forward, directionToPlayer);
        if (cross.y < 0)
        {
            angle_to_turn = -angle_to_turn;
        }
        this.transform.Rotate(0, angle_to_turn, 0);
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    public void PlayerSpotted()
    {
        sm.ChangeState(chaseState);
    }
    public void PlayerLost()
    {
        sm.ChangeState(idleState);
    }

    Vector3 Cross(Vector3 v, Vector3 w)
    {

        Vector3 crossProd = new Vector3(0, 0, 0);

        // TODO: Change the code below to do a cross product for v and w
        crossProd = new Vector3(v.y * w.z - v.z * w.y, v.z * w.x - v.x * w.z, v.x * w.y - v.y * w.x);


        // Use Unity method calculate cross product for comparison
        Vector3 UnityCrossProd = Vector3.Cross(v, w);

        //Debug.Log($"My cross product {crossProd} unity cross product {UnityCrossProd}");

        return crossProd;
    }

    // Calculate the vector to the seek object
    public float CalculateAngle()
    {

        // Chibi foward facing vector
        Vector3 tF = this.transform.forward;
        // Vector to the seek object
        Vector3 sD = player.transform.position - this.transform.position;

        float dot = 0.0f;   // store the dot product
        float angle = 0.0f; // angle var to return

        dot = tF.x * sD.x + tF.y * sD.y + tF.z * sD.z;

        float tfLength = Mathf.Sqrt(tF.x * tF.x + tF.y * tF.y + tF.z * tF.z);
        float sDLength = Mathf.Sqrt(sD.x * sD.x + sD.y * sD.y + sD.z * sD.z);
        if (tfLength * sDLength == 0) return 0f;
        float cosVal = Mathf.Clamp(dot / (tfLength * sDLength), -1.0f, 1.0f);
        angle = Mathf.Acos(cosVal) * Mathf.Rad2Deg;

        return angle;
    }

    // Calculate the distance from the chibi to whatever it is finding
    float CalculateDistance()
    {

        // Chibi position
        Vector3 tP = this.transform.position;
        // Seeking object position
        Vector3 sP = player.transform.position;

        float distance = 0.0f;

        // TODO: Calculate the distance between the objects tP and sP using pythagoras
        distance = Mathf.Sqrt((sP.x - tP.x) * (sP.x - tP.x) + (sP.y - tP.y) * (sP.y - tP.y) + (sP.z - tP.z) * (sP.z - tP.z));
        return distance;
        // Calculate and compare your calculation with the distance using Unitys vector distance function
        //float unityDistance = Vector3.Distance(tP, sP);

        // Print out the two results to the console - they should be the same
        //Debug.Log("Distance: " + distance);
    }
}
