using UnityEngine;
using System.Linq;

public class Clona_reverse : MonoBehaviour
{

    private void Start()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        mesh.triangles = mesh.triangles.Reverse().ToArray();
    }
   
}
