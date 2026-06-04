using UnityEngine; //유니티 엔진 기능 사용 가능하게 하기

public class Camera : MonoBehaviour //Camera 클래스 정의, 클래스에 MonoBehaviour 적용
{
    public Transform target; //카메라가 따라다닐 오브젝트의 Transfrom(위치, 회전, 크기 변환할 때 쓰는 클래스) 정보를 저장하는 변수
    public Vector3 offset; //따라다니는 오브젝트를 기준으로 어디에 있을지 저장하는 변수
    void Update()
    {
        transform.position = target.position + offset; //카메라의 위치를 (오브젝트의 위치)+(offset에 저장한 위치)로 설정
    }
}
