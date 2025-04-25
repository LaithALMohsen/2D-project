using Unity.VisualScripting;
using UnityEngine;

public class Parallax : MonoBehaviour
{



    private Transform cam;

    private Vector3 camstartpos;
    float distance;

    GameObject[] backGround;
    Material[] mat;

    float[] backspeed;

    float farthestBack;

    [Range(0.1f, 0.05f)]
    public float parallaxSpeed;


    void Start()
    {
        cam = Camera.main.transform;
        camstartpos = cam.position;

        int backCont = transform.childCount;
        mat = new Material[backCont];
        backGround = new GameObject[backCont];

        backspeed = new float[backCont];

        for (int i = 0; i < backCont; i++)
        {

            backGround[i] = transform.GetChild(i).gameObject;
            mat[i] = backGround[i].GetComponent<Renderer>().material;
        }
        BackSpeedCalculate(backCont);
    }


    void BackSpeedCalculate(int backCont)
    {


        for (int i = 0; i < backCont; i++)
        {
            if ((backGround[i].transform.position.z - cam.position.z) > farthestBack)
            {

                farthestBack = backGround[i].transform.position.z - cam.position.z;
            }

        }


        for (int i = 0; i < backCont; i++)
        {


            backspeed[i] = 1 - (backGround[i].transform.position.z - cam.position.z) / farthestBack;
        }

    }
    void LateUpdate()
    {
        distance = cam.position.x - camstartpos.x;
        transform.position = new Vector3(cam.position.x, transform.position.y, 0);

        for (int i = 0; i < backGround.Length; i++)
        {
            float speed = backspeed[i] * parallaxSpeed;
            mat[i].SetTextureOffset("_MainTex", new Vector2(distance, 0) * speed);

        }
    }
}