/*
 * Author: Tygo de Vries
 * Contributors: See version control history
 *
 * Copyright (c) Tygo de Vries.
 * All rights reserved unless otherwise specified.
 *
 * Licensing and usage of this file are governed by the LICENSE
 * file in the root of the project, if present.
 */

using UnityEngine;

/// <Summary>
/// TODO: Add a description
/// </Summary>
[DisallowMultipleComponent]
public class Marker : MonoBehaviour
{
    [SerializeField] public int id;
    [SerializeField] private Vector2 size;
    [SerializeField] private Vector2 offset;
    private void OnDrawGizmos()
    {

        Vector3[] points = GetPoints();
        for (int i = 0; i < points.Length; i++)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(points[i], points[(i + 1) % points.Length]);
        }
    }

    public Vector3[] GetPoints()
    {
        return new Vector3[]
        {
            transform.position + (transform.rotation * ((Vector3) offset + new Vector3(-size.x * 0.5f, 0, size.y * 0.5f))),
            transform.position + (transform.rotation * ((Vector3) offset + new Vector3(size.x * 0.5f, 0, size.y * 0.5f))),
            transform.position + (transform.rotation * ((Vector3) offset + new Vector3(size.x * 0.5f, 0, -size.y * 0.5f))),
            transform.position + (transform.rotation * ((Vector3) offset + new Vector3(-size.x * 0.5f, 0, -size.y * 0.5f)))
        };
    }

}
