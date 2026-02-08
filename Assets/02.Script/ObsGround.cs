using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObsGround : MonoBehaviour
{
    public GameObject[] obs;
    private bool is_touched = false;
    // Start is called before the first frame update

    private void OnEnable() // 컴포넌트 활성화때 마다 매번 실행
    {
        is_touched = false;

        // 장애물 수 반복
        for (int i = 0; i < obs.Length; i++)
        {
            if(Random.Range(0, 1) == 0)
            {
                obs[i].SetActive(true);
            }
            else
            {
                obs[i].SetActive(false);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("터치");
        if(collision.gameObject.tag == "Player" && !is_touched)
        {
            Debug.Log("점수를 얻어라");
            is_touched = true;
            GameManager.instance.Score_Cal(1);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        is_touched = false;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
