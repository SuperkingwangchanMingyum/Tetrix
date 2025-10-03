using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
    테트리스 블록 움직임 제어 클래스
    - Z축 회전으로 3D 회전 구현
    - 스폰 위치 검증 개선
    - 벽 킥 시스템 포함
    - 즉시 낙하 기능 포함
*/

public class Block : MonoBehaviour
{
    private float lastFall = 0;
    private float fallSpeed = 1f; // 자동 낙하 속도 (초 단위)
    
    // 회전 애니메이션 설정 (선택사항)
    private bool isRotating = false;
    private Quaternion targetRotation;
    private float rotationSpeed = 10f;

    void Start()
    {
        targetRotation = transform.rotation;
        
        // Field가 초기화되었는지 확인
        if (Field.instance == null)
        {
            Debug.LogError("Field instance is not initialized!");
            return;
        }
        
        // 스폰 위치 로그
        Debug.Log($"Block spawned at position: {transform.position}");
        
        // Y 위치가 필드 높이보다 높으면 정상 (위에서 떨어지는 중)
        if (transform.position.y >= Field.instance.h - 1)
        {
            Debug.Log($"Block spawned above field (y={transform.position.y}) - Normal spawn");
            // 아직 필드 밖이므로 그리드 업데이트하지 않음
            return;
        }
        
        // 시작 위치가 유효한지 확인
        if (!IsValidGridPos())
        {
            Debug.LogError($"Block spawned in invalid position at {transform.position}");
            // 게임 오버 처리
            if (Game.instance != null)
            {
                StartCoroutine(Game.instance.EndLevel(0.3f));
            }
            return;
        }
        
        // 유효한 위치라면 그리드 업데이트
        UpdateGrid();
    }

    void Update()
    {
        // 블록이 비활성화되면 업데이트 중지
        if (!enabled) return;
        
        // 자동 낙하 처리
        HandleAutomaticFall();
        
        // 부드러운 회전 애니메이션 (선택사항)
        HandleRotationAnimation();
    }

    // 자동 낙하 처리
    private void HandleAutomaticFall()
    {
        lastFall += Time.deltaTime;
        
        if (lastFall >= fallSpeed)
        {
            Down();
            lastFall = 0;
        }
    }

    // 회전 애니메이션 처리 (선택사항)
    private void HandleRotationAnimation()
    {
        if (isRotating)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            
            if (Quaternion.Angle(transform.rotation, targetRotation) < 0.1f)
            {
                transform.rotation = targetRotation;
                isRotating = false;
            }
        }
    }

    // 왼쪽 이동
    public void Left()
    {
        if (!enabled) return;
        
        Vector3 originalPosition = transform.position;
        transform.position += new Vector3(-1, 0, 0);

        if (IsValidGridPos())
        {
            UpdateGrid();
        }
        else
        {
            // 이동 불가능하면 원위치
            transform.position = originalPosition;
        }
    }

    // 오른쪽 이동
    public void Right()
    {
        if (!enabled) return;
        
        Vector3 originalPosition = transform.position;
        transform.position += new Vector3(1, 0, 0);

        if (IsValidGridPos())
        {
            UpdateGrid();
        }
        else
        {
            // 이동 불가능하면 원위치
            transform.position = originalPosition;
        }
    }

    // 회전 (Z축 기준 시계방향 90도)
    public void Rotate()
    {
        if (!enabled) return;
        
        Quaternion originalRotation = transform.rotation;
        Vector3 currentEuler = transform.eulerAngles;
        
        // Z축 기준으로 90도 회전 (시계방향)
        transform.eulerAngles = new Vector3(currentEuler.x, currentEuler.y, currentEuler.z - 90);
        
        // 회전이 유효한지 확인
        if (IsValidGridPos())
        {
            UpdateGrid();
            
            // 부드러운 회전 애니메이션을 원한다면 아래 주석 해제
            // targetRotation = transform.rotation;
            // transform.rotation = originalRotation;
            // isRotating = true;
        }
        else
        {
            // 벽 킥 시도
            if (!TryWallKicks())
            {
                // 벽 킥도 실패하면 원래 회전으로 복구
                transform.rotation = originalRotation;
            }
        }
    }

    // 벽 킥 시스템 - 회전 후 유효한 위치 찾기
    private bool TryWallKicks()
    {
        // 테트리스 표준 벽 킥 오프셋
        Vector3[] kickOffsets = new Vector3[]
        {
            new Vector3(1, 0, 0),    // 오른쪽으로 1칸
            new Vector3(-1, 0, 0),   // 왼쪽으로 1칸
            new Vector3(0, 1, 0),    // 위로 1칸
            new Vector3(2, 0, 0),    // 오른쪽으로 2칸
            new Vector3(-2, 0, 0),   // 왼쪽으로 2칸
            new Vector3(1, 1, 0),    // 오른쪽 위
            new Vector3(-1, 1, 0),   // 왼쪽 위
            new Vector3(0, -1, 0),   // 아래로 1칸
        };
        
        Vector3 originalPosition = transform.position;
        
        foreach (Vector3 offset in kickOffsets)
        {
            transform.position = originalPosition + offset;
            
            if (IsValidGridPos())
            {
                // 유효한 위치를 찾음
                UpdateGrid();
                return true;
            }
        }
        
        // 모든 오프셋 실패, 원위치로 복구
        transform.position = originalPosition;
        return false;
    }

    // 아래로 한 칸 이동
    public void Down()
    {
        if (!enabled) return;
        
        Vector3 originalPosition = transform.position;
        transform.position += new Vector3(0, -1, 0);

        if (IsValidGridPos())
        {
            // 아래로 이동 성공
            UpdateGrid();
        }
        else
        {
            // 이동 불가능 - 블록 고정
            transform.position = originalPosition;
            LockPiece();
        }
    }

    // 즉시 낙하 (하드 드롭)
    public void InstantDrop()
    {
        if (!enabled) return;
        
        int dropDistance = 0;
        
        // 더 이상 내려갈 수 없을 때까지 반복
        while (true)
        {
            transform.position += new Vector3(0, -1, 0);
            
            if (!IsValidGridPos())
            {
                // 한 칸 위로 (마지막 유효 위치)
                transform.position += new Vector3(0, 1, 0);
                break;
            }
            
            dropDistance++;
        }
        
        // 최종 위치 업데이트 후 고정
        UpdateGrid();
        LockPiece();
    }

    // 블록 고정 처리
    private void LockPiece()
    {
        // 마지막으로 그리드 업데이트
        UpdateGrid();
        
        // 블록을 개별 조각으로 분리
        SeparateBlockPieces();
        
        // 완성된 줄 확인 및 삭제
        if (Field.instance != null)
        {
            Field.instance.DeleteFullRows();
        }

        // 다음 블록 생성
        if (Game.instance != null)
        {
            Game.instance.SpawnBlock();
        }

        // 사운드 재생
        PlayLockSound();

        // 이 스크립트 비활성화
        enabled = false;
        
        // 부모 오브젝트 제거 (약간의 딜레이 후)
        Destroy(gameObject, 0.1f);
    }

    // 블록을 개별 조각으로 분리
    private void SeparateBlockPieces()
    {
        // 모든 자식을 배열에 저장
        Transform[] children = new Transform[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            children[i] = transform.GetChild(i);
        }
        
        // 각 자식을 부모로부터 분리
        foreach (Transform child in children)
        {
            child.SetParent(null);
            // 각 조각이 독립적인 게임 오브젝트가 됨
            // Field의 grid에서 개별적으로 관리됨
        }
    }

    // 블록 고정 사운드 재생
    private void PlayLockSound()
    {
        GameObject soundManager = GameObject.FindGameObjectWithTag("SoundManager");
        if (soundManager != null)
        {
            Sound sound = soundManager.GetComponent<Sound>();
            if (sound != null)
            {
                sound.PlayBlock();
            }
        }
    }

    // 현재 위치가 유효한지 확인
    bool IsValidGridPos()
    {
        // Field가 없으면 유효하지 않음
        if (Field.instance == null || Field.instance.grid == null)
        {
            return false;
        }
        
        foreach (Transform child in transform)
        {
            // 자식의 위치를 정수로 반올림
            Vector2 v = Field.instance.RoundVector2(child.position);
            
            // Y가 필드 위쪽이면 아직 떨어지는 중이므로 체크 건너뛰기
            if (v.y >= Field.instance.h)
            {
                continue;
            }
            
            // 게임 필드 경계 확인
            if (!Field.instance.InsideBorder(v))
            {
                return false;
            }

            int gridX = Mathf.RoundToInt(v.x);
            int gridY = Mathf.RoundToInt(v.y);
            
            // 배열 인덱스 범위 확인
            if (gridX < 0 || gridX >= Field.instance.w || 
                gridY < 0 || gridY >= Field.instance.h)
            {
                return false;
            }

            // 해당 위치에 다른 블록이 있는지 확인
            // (자기 자신의 다른 부분은 제외)
            Transform cellContent = Field.instance.grid[gridX, gridY];
            if (cellContent != null && cellContent.parent != transform)
            {
                return false;
            }
        }
        
        return true;
    }

    // 그리드 업데이트
    void UpdateGrid()
    {
        // Field가 없으면 리턴
        if (Field.instance == null || Field.instance.grid == null)
        {
            return;
        }
        
        // 1단계: 이 블록의 모든 자식을 그리드에서 제거
        for (int y = 0; y < Field.instance.h; y++)
        {
            for (int x = 0; x < Field.instance.w; x++)
            {
                if (Field.instance.grid[x, y] != null &&
                    Field.instance.grid[x, y].parent == transform)
                {
                    Field.instance.grid[x, y] = null;
                }
            }
        }

        // 2단계: 새 위치에 자식들을 그리드에 추가
        foreach (Transform child in transform)
        {
            Vector2 v = Field.instance.RoundVector2(child.position);
            int gridX = Mathf.RoundToInt(v.x);
            int gridY = Mathf.RoundToInt(v.y);
            
            // 범위 확인 후 추가
            if (gridX >= 0 && gridX < Field.instance.w && 
                gridY >= 0 && gridY < Field.instance.h)
            {
                Field.instance.grid[gridX, gridY] = child;
            }
        }
    }

    // 디버그용: 블록 정보 출력
    public void DebugBlockInfo()
    {
        Debug.Log($"Block at {transform.position}, Children: {transform.childCount}");
        foreach (Transform child in transform)
        {
            Debug.Log($"  - Child at {child.position}");
        }
    }
}