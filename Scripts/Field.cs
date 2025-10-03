using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
    This class contains game field logic
    Fixed border checking to prevent blocks from stopping in mid-air
*/

public class Field : MonoBehaviour
{
    public static Field instance;

    public int w = 10;  // 게임 필드 너비
    public int h = 20;  // 게임 필드 높이

    public Transform[,] grid;

    void Start()
    {
        instance = this;
        
        // 그리드 초기화 - 모든 셀을 null로
        grid = new Transform[w, h];
        
        // 디버그: 그리드 크기 확인
        Debug.Log($"Grid initialized: {w} x {h}");
    }

    // 위치를 정수로 반올림
    public Vector2 RoundVector2(Vector2 v)
    {
        return new Vector2(Mathf.Round(v.x), Mathf.Round(v.y));
    }

    // 블록이 게임 필드 내에 있는지 체크
    public bool InsideBorder(Vector2 pos)
    {
        // X축: 0 ~ (w-1) 범위
        // Y축: 0 이상 (위쪽 제한 없음, 블록이 위에서 스폰되므로)
        return ((int)pos.x >= 0 && 
                (int)pos.x < w && 
                (int)pos.y >= 0);
    }

    // 특정 줄 삭제
    public void DeleteRow(int y)
    {
        for (int x = 0; x < w; ++x)
        {
            if (grid[x, y] != null)
            {
                Destroy(grid[x, y].gameObject);
                grid[x, y] = null;
            }
        }
    }

    // 특정 줄을 한 칸 아래로 이동
    public void DecreaseRow(int y)
    {
        for (int x = 0; x < w; ++x)
        {
            if (grid[x, y] != null)
            {
                // 한 칸 아래로 이동
                grid[x, y - 1] = grid[x, y];
                grid[x, y] = null;

                // 블록의 실제 위치도 업데이트
                if (grid[x, y - 1] != null)
                {
                    grid[x, y - 1].position += new Vector3(0, -1, 0);
                }
            }
        }
    }

    // y줄 위의 모든 줄을 한 칸씩 아래로
    public void DecreaseRowsAbove(int y)
    {
        for (int i = y; i < h; ++i)
        {
            DecreaseRow(i);
        }
    }

    // 줄이 꽉 찼는지 확인
    public bool IsRowFull(int y)
    {
        for (int x = 0; x < w; ++x)
        {
            if (grid[x, y] == null)
                return false;
        }
        return true;
    }

    // 꽉 찬 줄 삭제
    public void DeleteFullRows()
    {
        for (int y = 0; y < h; ++y)
        {
            if (IsRowFull(y))
            {
                DeleteRow(y);
                DecreaseRowsAbove(y + 1);
                --y;  // 같은 줄을 다시 체크

                // 점수 추가
                Game.instance.AddPoints();
            }
        }
    }

    // 디버그용: 현재 그리드 상태 출력
    public void DebugGrid()
    {
        string gridState = "Grid State:\n";
        for (int y = h - 1; y >= 0; y--)
        {
            gridState += $"Row {y}: ";
            for (int x = 0; x < w; x++)
            {
                if (grid[x, y] != null)
                    gridState += "■ ";
                else
                    gridState += "□ ";
            }
            gridState += "\n";
        }
        Debug.Log(gridState);
    }
}