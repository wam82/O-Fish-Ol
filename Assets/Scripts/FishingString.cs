using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class FishingString : MonoBehaviour
{
    [SerializeField] 
    private Transform m_rod, m_bait;

    [SerializeField]
    private Rigidbody m_rigidBait;

    private LineRenderer m_renderer;
    private int m_maxPoints = 24;
    private List<Vector3> m_points;
    private readonly float m_springConstant = 30f;
    private readonly float m_segmentLength = 0.2f;

    private bool m_isStiff = false;

    // Start is called before the first frame update
    void Start()
    {
        m_renderer = GetComponent<LineRenderer>();
        m_points = new List<Vector3>();
        for (int i = 0; i < m_maxPoints; i++) {
            m_points.Add(
                Vector3.Lerp(m_rod.position, m_bait.position, i / (float)(m_maxPoints - 1))
            );
        }
        m_renderer.positionCount = m_maxPoints;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) {
            m_isStiff = !m_isStiff;
            Debug.Log(m_isStiff ? "Stiff" : "Loose");
        }
        int times = 10;
        while (times-- != 0)
            for (int i = 0; i < m_points.Count - 1; i++) 
            {
                float damp = m_isStiff ? 1 : Mathf.Lerp(1.0f, 0.0f, i / (float)(m_maxPoints - 1));
                Vector3 diff = m_points[i+1] - m_points[i];
                float stretch = diff.magnitude - m_segmentLength;
                Vector3 force = diff.normalized * (stretch * m_springConstant);
                force -= damp * m_rigidBait.mass * Physics.gravity;
                m_points[i] += force * Time.deltaTime;
                m_points[i+1] -= force * Time.deltaTime;
            }
        m_points[0] = m_rod.position;
        m_points[^1] = m_bait.position;
        m_renderer.SetPositions(m_points.ToArray());
    }

}
