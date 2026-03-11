using Emgu.CV;
using Emgu.CV.Aruco;
using Emgu.CV.CvEnum; // Added for ColorConversion and FlipType
using Emgu.CV.Util;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[DisallowMultipleComponent]
public class MarkerTracker : MonoBehaviour
{
    private Dictionary arucoDict;
    private DetectorParameters arucoParameters;

    [SerializeField] private RenderTexture overrideTexture;
    private Texture2D target;

    private Mat frameRGBA8U;
    private Mat frameGray8U;

    private void Start()
    {
        arucoDict = new Dictionary(Dictionary.PredefinedDictionaryName.DictAprilTag16h5);
        arucoParameters = DetectorParameters.GetDefault();

        target = new Texture2D(overrideTexture.width, overrideTexture.height, TextureFormat.RGBA32, false);

        frameRGBA8U = new Mat(target.height, target.width, DepthType.Cv8U, 4);

        frameGray8U = new Mat(target.height, target.width, DepthType.Cv8U, 1);

        Frame();
    }

    private void Update()
    {
        Frame();
    }

    private void Frame()
    {
        RenderTexture.active = overrideTexture;
        target.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);

        byte[] data = target.GetRawTextureData();

        if (data != null && data.Length == (target.width * target.height * 4))
        {
            frameRGBA8U.SetTo(data);

            using (Mat gray = new Mat())
            {
                CvInvoke.CvtColor(frameRGBA8U, gray, ColorConversion.Rgba2Gray);
                CvInvoke.Flip(gray, frameGray8U, FlipType.Vertical);
            }

            using (VectorOfVectorOfPointF corners = new VectorOfVectorOfPointF())
            using (VectorOfInt ids = new VectorOfInt())
            {
                ArucoInvoke.DetectMarkers(frameGray8U, arucoDict, corners, ids, arucoParameters);

                if (ids.Size > 0)
                {
                    Debug.Log(ids.Size);

                    List<DetectedMarker> markers = new List<DetectedMarker>();
                    for (int i = 0; i < ids.Size; i++)
                    {
                        DetectedMarker detectedMarker = new DetectedMarker();
                        detectedMarker.Id = ids[i];

                        using (VectorOfPointF markerCorners = corners[i])
                        {
                            detectedMarker.Points = new Vector2[markerCorners.Size];
                            for (int j = 0; j < markerCorners.Size; j++)
                            {
                                var pt = markerCorners[j];
                                detectedMarker.Points[j] = new Vector2(pt.X, pt.Y);
                            }
                        }
                        markers.Add(detectedMarker);
                    }

                    Evaluate(markers);
                }
            }
        }
    }

    private void Evaluate(List<DetectedMarker> markers)
    {

        List<Vector3> worldPoints = new List<Vector3>();
        List<Vector2> screenPoints = new List<Vector2>();
        Marker[] markerObjects = FindObjectsByType<Marker>(FindObjectsSortMode.None);
        foreach (DetectedMarker marker in markers)
        {
            Marker markerObject = markerObjects.FirstOrDefault(e => e.id == marker.Id);

            if (markerObject == null)
            {
                Debug.LogWarning($"Scanned marker with id {marker.Id} but could not find a linked marker in the scene!");
                continue;
            }

            Debug.Log($"Found marker {marker.Id}!");

            Vector3[] point = markerObject.GetPoints();

            foreach (Vector3 point3 in point)
            {
                Debug.DrawLine(transform.position, point3, Color.cyan, 0.5f);
            }
            worldPoints.AddRange(markerObject.GetPoints());
            screenPoints.AddRange(marker.Points);
        }

        FindAnyObjectByType<CameraSolver>().Solve(screenPoints.ToArray(), worldPoints.ToArray(), overrideTexture.width, overrideTexture.height);
    }

    private void OnDestroy()
    {
        frameRGBA8U?.Dispose();
        frameGray8U?.Dispose();
        arucoDict?.Dispose();
    }
}

internal class DetectedMarker
{
    public Vector2[] Points;
    public int Id;
}
