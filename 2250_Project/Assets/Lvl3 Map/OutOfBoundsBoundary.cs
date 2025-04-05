using UnityEngine;
using System.Collections.Generic;

public class OutOfBoundsBoundary : MonoBehaviour
{
    [Header("Boundary Settings")]
    [Tooltip("Height of the invisible walls")]
    public float wallHeight = 10f;
    
    [Tooltip("Thickness of the invisible walls")]
    public float wallThickness = 0.1f;
    
    [Tooltip("Material for the walls (can be left null for fully invisible walls)")]
    public Material wallMaterial;
    
    [Header("Debug Visualization")]
    [Tooltip("Show debug lines representing the boundary in the editor")]
    public bool showDebugLines = true;
    
    [Tooltip("Color of the debug lines")]
    public Color debugLineColor = Color.red;
    
    // Reference to all child corner objects
    private List<Transform> cornerPoints = new List<Transform>();
    
    private void Awake()
    {
        // Collect all corner points from children
        CollectCornerPoints();
        
        // Create the boundary walls
        CreateBoundaryWalls();
    }
    
    private void CollectCornerPoints()
    {
        cornerPoints.Clear();
        
        // Get all children and sort them by name
        List<Transform> unsortedPoints = new List<Transform>();
        
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if (child.name.StartsWith("Corners"))
            {
                unsortedPoints.Add(child);
            }
        }
        
        // Sort the corner points by their index in parentheses
        unsortedPoints.Sort((a, b) => {
            int indexA = ExtractIndexFromName(a.name);
            int indexB = ExtractIndexFromName(b.name);
            return indexA.CompareTo(indexB);
        });
        
        cornerPoints.AddRange(unsortedPoints);
        
        Debug.Log($"Collected {cornerPoints.Count} corner points for boundary creation");
    }
    
    private int ExtractIndexFromName(string name)
    {
        // Extract the number from "Corners (X)" format
        int startIndex = name.IndexOf('(');
        int endIndex = name.IndexOf(')');
        
        if (startIndex >= 0 && endIndex > startIndex)
        {
            string indexStr = name.Substring(startIndex + 1, endIndex - startIndex - 1);
            int result;
            if (int.TryParse(indexStr, out result))
            {
                return result;
            }
        }
        
        // If parsing fails, return a large number to put it at the end
        return int.MaxValue;
    }
    
    private void CreateBoundaryWalls()
    {
        if (cornerPoints.Count < 2)
        {
            Debug.LogError("Not enough corner points to create a boundary. Need at least 2 points.");
            return;
        }
        
        // Create wall parent object
        GameObject wallsParent = new GameObject("BoundaryWalls");
        wallsParent.transform.parent = transform;
        
        // Create a wall between each pair of consecutive points
        for (int i = 0; i < cornerPoints.Count; i++)
        {
            // Get the next point (loop back to the first point if this is the last one)
            int nextIndex = (i + 1) % cornerPoints.Count;
            
            CreateWallBetweenPoints(cornerPoints[i], cornerPoints[nextIndex], wallsParent.transform);
        }
        
        Debug.Log($"Created {cornerPoints.Count} boundary walls");
    }
    
    private void CreateWallBetweenPoints(Transform pointA, Transform pointB, Transform parent)
    {
        // Create a new wall GameObject
        GameObject wall = new GameObject($"Wall_{pointA.name}_to_{pointB.name}");
        wall.transform.parent = parent;
        
        // Calculate the midpoint between the two points
        Vector3 midPoint = (pointA.position + pointB.position) / 2f;
        wall.transform.position = midPoint;
        
        // Calculate distance and direction between points
        Vector3 direction = pointB.position - pointA.position;
        float distance = direction.magnitude;
        
        // Set the rotation to face the right direction
        wall.transform.rotation = Quaternion.LookRotation(direction);
        
        // Add BoxCollider sized to fit between the points
        BoxCollider collider = wall.AddComponent<BoxCollider>();
        collider.size = new Vector3(wallThickness, wallHeight, distance);
        collider.center = new Vector3(0, wallHeight / 2f, 0);
        
        // Optionally add a visual representation for debugging
        if (wallMaterial != null)
        {
            MeshFilter meshFilter = wall.AddComponent<MeshFilter>();
            MeshRenderer renderer = wall.AddComponent<MeshRenderer>();
            
            meshFilter.mesh = CreateWallMesh(distance, wallHeight);
            renderer.material = wallMaterial;
        }
    }
    
    private Mesh CreateWallMesh(float length, float height)
    {
        // Create a simple quad mesh for the wall
        Mesh mesh = new Mesh();
        
        Vector3[] vertices = new Vector3[4]
        {
            new Vector3(0, 0, 0),
            new Vector3(0, height, 0),
            new Vector3(0, 0, length),
            new Vector3(0, height, length)
        };
        
        int[] triangles = new int[6]
        {
            0, 1, 2,
            2, 1, 3
        };
        
        Vector2[] uv = new Vector2[4]
        {
            new Vector2(0, 0),
            new Vector2(0, 1),
            new Vector2(1, 0),
            new Vector2(1, 1)
        };
        
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uv;
        mesh.RecalculateNormals();
        
        return mesh;
    }
    
    private void OnDrawGizmos()
    {
        if (!showDebugLines)
            return;
            
        // Collect corner points if needed
        if (cornerPoints.Count == 0)
        {
            CollectCornerPoints();
        }
        
        if (cornerPoints.Count < 2)
            return;
            
        Gizmos.color = debugLineColor;
        
        // Draw lines between consecutive points
        for (int i = 0; i < cornerPoints.Count; i++)
        {
            if (cornerPoints[i] == null)
                continue;
                
            int nextIndex = (i + 1) % cornerPoints.Count;
            
            if (cornerPoints[nextIndex] != null)
            {
                // Draw ground level line
                Gizmos.DrawLine(cornerPoints[i].position, cornerPoints[nextIndex].position);
                
                // Draw height indicators
                Gizmos.DrawLine(cornerPoints[i].position, cornerPoints[i].position + Vector3.up * wallHeight);
                
                // Draw top line
                Gizmos.DrawLine(
                    cornerPoints[i].position + Vector3.up * wallHeight, 
                    cornerPoints[nextIndex].position + Vector3.up * wallHeight
                );
            }
        }
    }
} 