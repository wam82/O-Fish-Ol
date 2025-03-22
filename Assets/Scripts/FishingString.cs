using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class FishingString : MonoBehaviour
{
    [SerializeField] 
    private Transform m_rod, m_bait;

    private LineRenderer m_renderer;
    private int m_segments = 20;
    private List<Vector3> m_points;

    private bool m_isStiff = false;

    // Start is called before the first frame update
    void Start()
    {
        m_renderer = GetComponent<LineRenderer>();
    }

    void RenderStiff() {
        m_renderer.positionCount = 2;
        m_renderer.SetPosition(0, m_rod.transform.position);
        m_renderer.SetPosition(1, m_bait.transform.position);
    }    
    
    void RenderLoose() {
        m_renderer.positionCount = m_segments;
        Vector3 start = m_rod.position;
        Vector3 end = m_bait.position;
        Vector3 diff = end - start;

        for (int i = 0; i < m_segments; i++) {
            float t = i / (float)(m_segments - 1);

            float x = Mathf.Lerp(start.x, end.x, t);
            float z = Mathf.Lerp(start.z, end.z, t);

            float y = start.y + Mathf.Log10(1 + 9 * t) * diff.y;

            m_renderer.SetPosition(i, new Vector3(x, y, z));
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) {
            m_isStiff = !m_isStiff;
            Debug.Log(m_isStiff ? "Stiff" : "Loose");
        }

        if (m_isStiff) {
            RenderStiff();
        } else {
            RenderLoose();
        }
    }

}
