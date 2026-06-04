using System.Data.SqlTypes;
using UnityEngine; //유니티 엔진 사용
using UnityEngine.InputSystem; //키보드 입력 처리 기능 사용
using UnityEngine.Rendering; //렌더링 관련 기능 사용

public class PlayerControl : MonoBehaviour
{
    public float speed; //속도 변수
    float hAxis; //x축 움직임 변수
    float vAxis; //z축 움직임 변수
    bool wDown; //걷기 입력 상태 결정 변수
    bool jDown; //점프 입력 여부 결정 변수
    bool dDown; //회피 입력 여부 결정 변수
    bool isJump; //점프 상태 여부 결정 변수
    bool isDodge; //회피 상태 여부 결정 변수

    Vector3 moveVec; //움직임 입력값 기반 이동 방향 벡터 변수
    Vector3 dodgeVec; //회피 입력값 기반 이동 방향 벡터 변수
    Rigidbody rigid; //Rigidbody 컴포넌트 코드 제어용 변수
    Animator anim; //Animator 컴포넌트 코드 제어용 변수

    void Awake() //오브젝트 생성될 때 한번 실행
    {
        anim = GetComponentInChildren<Animator>(); //Animator 컴포넌트 가져오기
        rigid = GetComponent<Rigidbody>(); //Rigidbody 컴포넌트 가져오기
    }

    void Update() //프레임마다 실행
    {
        //메소드 호출
        GetInput(); 
        Move();
        Turn();
        Jump();
        Dodge();
    }

    void GetInput()
    {
        Keyboard keyboard = Keyboard.current; //현재 연결된 키보드 장치 불러오기

        if (keyboard == null) //연결된 장치 없으면 중단
            return;

        hAxis = Input.GetAxisRaw("Horizontal"); //x축 이동키 입력 여부를 변수에 집어넣음
        vAxis = Input.GetAxisRaw("Vertical"); //z축 이동키 입력 여부를 변수에 집어넣음
        wDown = Input.GetButton("Walk"); //걷기 이동키 입력 여부를 변수에 집어넣음
        jDown = Input.GetButtonDown("Jump"); //점프 이동키 입력 여부를 변수에 집어넣음
        dDown = keyboard.leftCtrlKey.wasPressedThisFrame; //키보드 왼쪽 Ctrl키 입력 여부를 변수에 집어넣음
    }

    void Move()
    {
        moveVec = new Vector3(hAxis, 0, vAxis).normalized; //이동방향 벡터를 x,z축 이동방향키 입력 여부로 결정

        if (isDodge) //플레이어가 회피중 상태일 경우
            moveVec = dodgeVec; //이동 방향을 회피 이동키 입력 시점의 방향으로 설정 

        transform.position += moveVec * speed * (wDown ? 0.3f : 1f) * Time.deltaTime; 
        //이동방향 벡터, 이동 속도, 프레임 시간 반영하여 위치 설정 / 걷기 키 눌렀을 경우 (속도)x0.3, 아닐 경우 (속도)x1

        anim.SetBool("isRun", moveVec != Vector3.zero); //이동 방향 벡터가 0이 아니면 달리기 애니메이션 불러옴
        anim.SetBool("isWalk", wDown); //걷기키 입력중이면 걷기 애니메이션 불러옴
    }
    void Turn()
    {
        transform.LookAt(transform.position + moveVec); //플레이어가 바라보는 방향을 이동 방향 벡터와 오브젝트 위치로 결정
    }
    void Jump()
    {
        if (jDown && !isJump && !isDodge) //점프키가 입력중, 점프중 상태가 아님, 회피중이 아닐 경우
        {
            rigid.AddForce(Vector3.up * 15, ForceMode.Impulse); //위쪽 방향으로 힘을 가함
            anim.SetBool("isJump", true); //점프 애니메이션을 활성화
            anim.SetTrigger("doJump"); //점프 트리거 실행해서 점프 애니메이션 재생
            isJump = true; //점프상태 변수를 true 설정
        }
    }
    void Dodge()
    {
        if (dDown 
            && moveVec != Vector3.zero //이동 방향 벡터가 0이 아닌 경우
            && !isJump //점프 상태가 아닌 경우
            && !isDodge) //회피 상태가 아닌 경우
        {
            dodgeVec = moveVec; //회피키 입력 순간의 이동 방향 벡터를 이동 방향 벡터로 설정
            speed *= 2; //속도 변수 값 2배
            anim.SetTrigger("doDodge"); //회피 애니메이션 트리거 활성화해서 애니메이션 실행
            isDodge = true; //회피상태 변수 true 설정

            Invoke("DodgeOut", 0.4f); //0.4초후 회피 종료 메소드 호출
        }
    }

    void DodgeOut()
    {
        speed *= 0.5f; //속도 변수 값 0.5배
        isDodge = false; //회피 상태 변수 false 설정
    }
    void OnCollisionEnter(Collision collision) //Collider와 물리 충돌했을 때 실행
    {
        if (collision.gameObject.tag == "Floor") //충돌 오브젝트 태그가 Floor이면
        {
            anim.SetBool("isJump", false); //점프 애니메이션 비활성화
            isJump = false; //점프상태 변수 false 설정
        }
    }
}
