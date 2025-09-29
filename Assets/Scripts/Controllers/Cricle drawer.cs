using NUnit.Framework;
using Unity.Hierarchy;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Cricledrawer : MonoBehaviour
{
    public Vector3 circlecentre;
    public float Radius = 1f;
    public int numberofangles = 10;
    public List<float> angles = new List<float>();
    private int currentIndex = 0;
    private float elapsedTime = 0f;
    public float drawDuration = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < numberofangles; i++)
        {
            angles.Add(Random.value * 360);
        }
    }
    private void Update()
    {
 

        elapsedTime += Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.Space) || elapsedTime > drawDuration)
        {
            elapsedTime = 0f;
            currentIndex = (currentIndex +1) % angles.Count;
        }
        float angleinradians = angles[currentIndex] * Mathf.Deg2Rad;
        float x = Mathf.Cos(angleinradians);
        float y = Mathf.Sin(angleinradians);

        Vector3 endpoint = new Vector3(x, y, 0);

        Debug.DrawLine(circlecentre, circlecentre + endpoint, Color.green);

        
    }
}
