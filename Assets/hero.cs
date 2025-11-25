using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class hero : MonoBehaviour
{
    [SerializeField] Transform[] pointList;
    int checkPoint = 0;
    float heroSpeed = 3f;
    int nextPoint = 0;

    int prevPoint = 0;

    // Start is called before the first frame update
    void Start()
    {
        Vector3 posAwal = this.transform.position;
        Quaternion rotAwal = this.transform.rotation;
        posAwal.x = pointList[checkPoint].position.x;
        posAwal.z = pointList[checkPoint].position.z;
        rotAwal.y = pointList[checkPoint].rotation.y;
        this.transform.position = posAwal;
        this.transform.rotation = rotAwal;
 
    }

    // Update is called once per frame
    void Update()
    {
        float v = Input.GetAxis("Vertical");

        if(v > 0){
            nextPoint = checkPoint + 1;
            nextPoint = Mathf.Clamp(nextPoint, 0, pointList.Length-1);

            gerakHero(nextPoint,v);
        }else if(v<0){
            prevPoint = checkPoint;
            prevPoint = Mathf.Clamp(prevPoint, 0, pointList.Length);

            gerakHero(prevPoint,v);
        }
    }

    private void gerakHero(int targetPoint, float v){
        Vector3 posTarget = this.transform.position;
        Quaternion rotTarget = this.transform.rotation;
        posTarget.x = pointList[targetPoint].position.x;
        posTarget.z = pointList[targetPoint].position.z;
        rotTarget.y = pointList[targetPoint].rotation.y;
        this.transform.LookAt(posTarget);
        

        this.transform.position = Vector3.MoveTowards(this.transform.position, posTarget, Mathf.Abs(v) * heroSpeed * Time.deltaTime );
        
        Vector3 currentPosHero = new Vector3(this.transform.position.x, 0, this.transform.position.z);
        Vector3 pointPosTarget = new Vector3(pointList[targetPoint].position.x, 0, pointList[targetPoint].position.z);

        float jarakPoint = Vector3.Distance(currentPosHero, pointPosTarget);
        if(jarakPoint < 0.3f){
            if(v > 0 && checkPoint != nextPoint){
                checkPoint += 1;
            }else if(v < 0){
                checkPoint -= 1;
            }
        } 
    }
}
