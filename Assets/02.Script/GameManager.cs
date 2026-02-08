using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance; // 싱글톤 인스턴스(다른 스크립트에서 쉽게 접근 가능)

    public bool isGameOver = false; // 게임 오버 상태를 확인하는 변수
    public Text Score_txt; // 스코어를 표시할 UI 텍스트
    public GameObject GameOver_UI; // 게임 오버 시 표시할 UI 오브젝트
    public GameObject ReGame_txt; // 다시 시작 메시지를 표시할 UI 오브젝트

    private int score = 0; // 점수를 저장하는 변수

    private void Awake()
    {
        // 싱글톤 퍁턴 구현 : instance가 비어 있으면 현재 객체를 할당
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            // 이미 instance가 존재하면 현재 객체를 파괴
            Destroy(gameObject);
        }
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // 게임 오버 상태에서 마우스 왼쪽 버튼을 누르면 현재 씬 재로드
        if(isGameOver && Input.GetMouseButtonDown(0))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        /*
        if(!isGameOver)
        {
            score++; // 점수 증가
            Score_txt.text = "Score " + score; // 스코어 UI 업데이트
        }
        */
    }

    // 점수를 추가로 계산하는 함수
    public void Score_Cal(int new_Score) // 나중에 사용 예정
    {
        // 게임 오버 상태가 아닐 때만 점수 추가
        if(!isGameOver)
        {
            score += new_Score; // 새로운 점수를 더함
            Score_txt.text = "Score " + score; // 스코어 UI 업데이트
        }
    }

    // 플레이어가 사망했을 때 호출되는 함수
    public void Dead_Trigger()
    {
        isGameOver = true; // 게임 오버 상태로 설정
        GameOver_UI.SetActive(true); // 게임 오버 UI 활성화
        Score_txt.gameObject.SetActive(false); // 스코어 텍스트 비활성화
        Invoke("ShowReGameTxt", 2f); // 2초 후에 ShowReGameTxt 함수 호출
    }

    // "다시 시작" 메시지를 표시하는 함수
    private void ShowReGameTxt()
    {
        GameOver_UI.SetActive(false); // 게임 오버 UI 비활성화
        if(ReGame_txt != null)
        {
            ReGame_txt.SetActive(true); // "다시 시작" UI 활성화
        }
    }
}
