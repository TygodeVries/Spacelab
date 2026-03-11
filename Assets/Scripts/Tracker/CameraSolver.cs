using System;
using UnityEngine;

internal class CameraSolver : MonoBehaviour
{
    private double[,] h = new double[3, 3];

    private Camera camera;

    private void Start()
    {
        camera = GetComponent<Camera>();
    }

    // Return the rotation and position of the camera
    public void Solve(Vector2[] cameraPoints, Vector3[] worldPoints, int textureWidth, int textureHeight)
    {
        double[,] gg = new double[8, 8];
        double[] gq = new double[8];
        double[,] xu = new double[2, 8];
        double[] q = new double[2];

        for (int i = 0; i < cameraPoints.Length; i++)
        {
            double u = (cameraPoints[i].x - (textureWidth / 2)) / textureWidth;
            double v = (cameraPoints[i].y - (textureHeight / 2)) / textureWidth;

            double x = worldPoints[i].x;
            double y = worldPoints[i].y;

            q[0] = u;
            q[1] = v;

            xu[0, 0] = x;
            xu[0, 1] = y;
            xu[0, 2] = 1;
            xu[0, 6] = -x * u;
            xu[0, 7] = -y * u;

            xu[1, 3] = x;
            xu[1, 4] = y;
            xu[1, 5] = 1;
            xu[1, 6] = -x * v;
            xu[1, 7] = -y * v;

            for (int j = 0; j < 8; j++)
                for (int k = 0; k < 8; k++)
                {
                    gg[j, k] += xu[0, j] * xu[0, k];
                    gg[j, k] += xu[1, j] * xu[1, k];
                }

            for (int j = 0; j < 8; j++)
            {
                gq[j] += xu[0, j] * q[0];
                gq[j] += xu[1, j] * q[1];
            }
        }

        for (int i = 0; i < 8; i++)
            for (int j = 0; j < 8; j++)
            {
                if (i == j)
                {
                    double a = gg[i, j];
                    for (int k = 0; k < 8; k++)
                    {
                        gg[i, k] /= a;
                    }

                    gq[i] /= a;
                }
                else
                {
                    double a = gg[j, i] / gg[i, i];
                    for (int k = 0; k < 8; k++)
                    {
                        gg[j, k] -= a * gg[i, k];
                    }

                    gq[j] -= a * gq[i];
                }
            }


        h[0, 0] = gq[0];
        h[0, 1] = gq[1];
        h[0, 2] = gq[2];

        h[1, 0] = gq[3];
        h[1, 1] = gq[4];
        h[1, 2] = gq[5];

        h[2, 0] = gq[6];
        h[2, 1] = gq[7];
        h[2, 2] = 1;

        double f = Math.Abs(((gq[0] * gq[1]) + (gq[1] * gq[4])) / (gq[2] * gq[7]));
        double[,] rt = new double[3, 3];

        rt[0, 0] = gq[0] / f;
        rt[0, 1] = gq[1] / f;
        rt[0, 2] = gq[2] / f;

        rt[1, 0] = gq[3] / f;
        rt[1, 1] = gq[4] / f;
        rt[1, 2] = gq[5] / f;

        rt[2, 0] = gq[6];
        rt[2, 1] = gq[7];
        rt[2, 2] = 1;

        double l1 = Math.Sqrt((rt[0, 0] * rt[0, 0]) + (rt[1, 0] * rt[1, 0]) + (rt[2, 0] * rt[2, 0]));
        double l2 = Math.Sqrt((rt[0, 1] * rt[0, 1]) + (rt[1, 1] * rt[1, 1]) + (rt[2, 1] * rt[2, 1]));

        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
            {
                rt[i, j] /= (l1 + l2) / 2;
            }

        double[] r3 = new double[3];

        r3[0] = -((rt[1, 0] * rt[2, 1]) - (rt[2, 0] * rt[1, 1]));
        r3[1] = -((rt[2, 0] * rt[0, 1]) - (rt[0, 0] * rt[2, 1]));
        r3[2] = -((rt[0, 0] * rt[1, 1]) - (rt[1, 0] * rt[0, 1]));

        camera.focalLength = (float)f;

        Vector3 translation = new Vector3((float)rt[0, 2], (float)rt[1, 2], (float)rt[2, 2]);
        transform.position = translation;

        Matrix4x4 mat = new Matrix4x4();
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
            {
                mat[i, j] = j != 2 ? (float)rt[i, j] : (float)r3[i];
            }

        mat[3, 3] = 1;

        transform.rotation = mat.rotation;

        for (int i = 0; i < worldPoints.Length; i++)
        {
            Vector3 real = new Vector3();
            real.x = (cameraPoints[i].x - (textureWidth / 2)) / textureWidth;
            real.y = (cameraPoints[i].y - (textureHeight / 2)) / textureWidth;
            real.z = 1;

            Vector3 a = worldPoints[i];
            a.z = 1;

            Vector3 fake = Multiply(h, a);
            fake /= fake.z;
            real /= real.z;

            float error = Vector3.Distance(real, fake);
            Debug.Log(error);
        }
    }


    private Vector3 Multiply(double[,] matrix, Vector3 vector)
    {
        Vector3 r = Vector3.zero;
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
            {
                r[i] += (float)matrix[i, j] * vector[j];
            }

        return r;
    }
}
