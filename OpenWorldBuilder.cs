using UnityEngine;

public class OpenWorldBuilder : MonoBehaviour
{
    public int ringCount = 24;
    public float worldSize = 100f;

    [ContextMenu("Build Placeholder World")]
    public void Build()
    {
        CreateGround("Green Island", new Vector3(0, -0.5f, 0), new Vector3(worldSize, 1, worldSize), new Color(0.25f, 0.65f, 0.25f));
        CreateGround("Mega City", new Vector3(120, -0.5f, 0), new Vector3(worldSize, 1, worldSize), new Color(0.35f, 0.4f, 0.55f));
        CreateGround("Desert", new Vector3(0, -0.5f, 120), new Vector3(worldSize, 1, worldSize), new Color(0.75f, 0.62f, 0.35f));
        CreateGround("Tropical Island", new Vector3(120, -0.5f, 120), new Vector3(worldSize, 1, worldSize), new Color(0.2f, 0.6f, 0.55f));

        for (int i = 0; i < ringCount; i++)
        {
            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.name = "Ring";
            ring.transform.position = new Vector3(Random.Range(-35, 35), 1.2f, Random.Range(-35, 35));
            ring.transform.localScale = new Vector3(0.65f, 0.08f, 0.65f);
            ring.GetComponent<Collider>().isTrigger = true;
            ring.AddComponent<RingPickup>();
            Renderer r = ring.GetComponent<Renderer>();
            r.material.color = new Color(1f, 0.8f, 0.05f);
        }
    }

    void CreateGround(string objectName, Vector3 pos, Vector3 scale, Color color)
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = objectName;
        ground.transform.position = pos;
        ground.transform.localScale = scale;
        ground.GetComponent<Renderer>().material.color = color;
    }
}
