using UnityEngine;

public class Tracking : MonoBehaviour
{
    public Transform target; //비행체가 따라다닐 오브젝트의 Transfrom(위치, 회전, 크기 변환할 때 쓰는 클래스) 정보를 저장하는 변수

    public float followSpeed = 5f; //따라가는 속도 변수 = 5
    public float rotateSpeed = 8f; //회전 속도 변수 = 8

    public float followDistance = 3f; //추적 간격 변수 = 3
    public float height = 2f; //높이 변수 = 2
    public float sideOffset = 1.5f; //측면 방향 오프셋 변수 = 1.5

    public float hoverPower = 0.3f; //상하 움직임 진폭 변수 = 0.3
    public float hoverSpeed = 3f; //상하 움직임 속도 변수 = 3

    Vector3 velocity; //이동 속도 저장 변수

    void Start()
    {
        if (target == null) //추적 대상 없는 경우
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player"); //Player태그 가진 오브젝트 검색

            if (player != null) //플레이어 태그 가진 오브젝트 있는 경우
                target = player.transform; //플레이어 Transform을 추적 대상으로 설정
        }
    }

    void Update()
    {
        if (target == null) //추적 대상 없는 경우
            return; //중단

        FollowTarget();
        LookAtTarget();
    }

    void FollowTarget()
    {
        Vector3 targetPosition =
            target.position
            - target.forward * followDistance
            + target.right * sideOffset
            + Vector3.up * height; //타깃 위치 기준 뒤쪽 거리, 측면(오른쪽) 오프셋, 높이로 위치 설정

        targetPosition.y += Mathf.Sin(Time.time * hoverSpeed) * hoverPower; //시간에 따라 Sin함수로 상하 운동 부유 효과

        transform.position = Vector3.SmoothDamp( //부드럽게 이동시킴
            transform.position, //현재 위치에서
            targetPosition, //추적 위치까지
            ref velocity,  //속도 방향으로
            1f / followSpeed //1초동안, followSpeed 속력으로
        );
    }

    void LookAtTarget()
    {
        Vector3 direction = target.position - transform.position; //현재위치->타깃 벡터 계산
        direction.y = 0f; //수직 회전 못하게 함

        if (direction == Vector3.zero) //방향 벡터 0이면
            return; //종료

        Quaternion targetRotation = Quaternion.LookRotation(direction); //바라보는 방향으로 회전값 생성

        transform.rotation = Quaternion.Slerp( //부르럽게 회전시킴
            transform.rotation, //현재 회전 방향에서
            targetRotation, //목표 회전 방향까지
            rotateSpeed * Time.deltaTime //rotateSpeed 변수값 속도로 
        );
    }
}