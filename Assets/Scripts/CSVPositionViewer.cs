
using UnityEngine;
using System.Globalization;

public class CSVPositionViewer : MonoBehaviour
{
    public TextAsset csvFile;

    public float sphereRadius = 0.05f;
    public Color sphereColor = Color.red;

    void Start()
    {
        Debug.Log("Start Viewing Position");
        LoadPositions();
    }

    void LoadPositions()
    {
        if (csvFile == null)
        {
            Debug.LogError("Aucun fichier CSV assigné !");
            return;
        }

        string[] lines = csvFile.text.Split('\n');

        int count = 0;

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();

            if (string.IsNullOrEmpty(line))
                continue;

            string[] values = line.Split(';');

            if (values.Length < 4)
            {
                Debug.LogWarning("Format invalide : " + line);
                continue;
            }

            float x, y, z;

            bool validX = float.TryParse(values[1],
                NumberStyles.Float, CultureInfo.GetCultureInfo("fr-FR"), out x);

            bool validY = float.TryParse(values[2],
                NumberStyles.Float, CultureInfo.GetCultureInfo("fr-FR"), out y);

            bool validZ = float.TryParse(values[3],
                NumberStyles.Float, CultureInfo.GetCultureInfo("fr-FR"), out z);

            if (!validX || !validY || !validZ)
            {
                Debug.LogWarning("Ligne CSV invalide : " + line);
                continue;
            }

            Vector3 position = new Vector3(x, y, z);

            GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(sphere.GetComponent<SphereCollider>());

            sphere.transform.position = position;
            sphere.transform.localScale = Vector3.one * sphereRadius * 2;

            sphere.GetComponent<Renderer>().material.color = sphereColor;
            sphere.name = "Position_" + count;

            count++;
        }

        Debug.Log(count + " positions affichées !");
    }
}
