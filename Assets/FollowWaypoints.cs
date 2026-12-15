using UnityEngine;

public class FollowWaypoints : MonoBehaviour
{
    private Transform goal;

    private float speed = 5f;

    private float accuracy = 1f;

    private float rotspeed = 2f;

    public GameObject wpManager;
    GameObject[] wps;

    private GameObject currentNode;

    private int currentWP = 0;

    Graph g;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        wps = wpManager.GetComponent<WPManager>().waypoints;
        g = wpManager.GetComponent<WPManager>().graph;
        currentNode = wps[0];
    }

    public void GoToHeli()
    {
        g.AStar(currentNode, wps[0]);
        currentWP = 0;
    }

    public void GoToRuin()
    {
        g.AStar(currentNode, wps[15]);
        currentWP = 0;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
