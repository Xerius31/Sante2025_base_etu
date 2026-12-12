
using UnityEngine;
using System.Globalization;

[ExecuteAlways]
public class CSVPositionViewer : MonoBehaviour
{
    public TextAsset csvFile;

    public float sphereRadius = 0.05f;
    public Color sphereColor = Color.red;

    private GameObject container;

    void OnEnable()
    {
        LoadPositions();
    }

    void OnValidate()
    {
        LoadPositions();
    }

    void Start()
    {
        LoadPositions();
    }

    void LoadPositions()
    {
        if (csvFile == null)
            return;

        // Supprimer les anciennes sphères
        Transform oldContainer = transform.Find("CSV_Positions");

        if (oldContainer != null)
        {
            if (Application.isPlaying)
                Destroy(oldContainer.gameObject);
            else
                DestroyImmediate(oldContainer.gameObject);
        }

        // Créer un conteneur
        container = new GameObject("CSV_Positions");
        container.transform.SetParent(transform);
        container.transform.localPosition = Vector3.zero;

        string[] lines = csvFile.text.Split('\n');

        int count = 0;

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();

            if (string.IsNullOrEmpty(line))
                continue;

            string[] values = line.Split(';');

            if (values.Length < 4)
                continue;

            float x, y, z;

            bool validX = float.TryParse(values[1],
                NumberStyles.Float,
                CultureInfo.GetCultureInfo("fr-FR"), out x);

            bool validY = float.TryParse(values[2],
                NumberStyles.Float,
                CultureInfo.GetCultureInfo("fr-FR"), out y);

            bool validZ = float.TryParse(values[3],
                NumberStyles.Float,
                CultureInfo.GetCultureInfo("fr-FR"), out z);

            if (!validX || !validY || !validZ)
                continue;

            GameObject sphere = GameObject.CreatePrimitive(
                PrimitiveType.Sphere);

            if (Application.isPlaying)
                Destroy(sphere.GetComponent<SphereCollider>());
            else
                DestroyImmediate(sphere.GetComponent<SphereCollider>());

            sphere.transform.position = new Vector3(x, y, z);
            sphere.transform.localScale =
                Vector3.one * sphereRadius * 2;

            sphere.GetComponent<Renderer>().sharedMaterial.color =
                sphereColor;

            sphere.name = "Position_" + count;

            sphere.transform.SetParent(container.transform);

            count++;
        }

        Debug.Log(count + " positions affichées !");
    }
}
