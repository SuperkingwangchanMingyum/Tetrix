using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieFollower : MonoBehaviour
{
    public Transform leader; // 사용 안 함 (호환성 유지)
    public float moveSpeed = 3f;
    public int damageAmount = 5;
    
    private float walkAnimOffset;
    private bool hasCreatedZone = false;
    private bool hasAttacked = false;
    
    void Start()
    {
        // 애니메이션 오프셋
        walkAnimOffset = Random.Range(0f, Mathf.PI * 2);
        
        // 콜라이더를 트리거로 설정
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            CapsuleCollider capsule = gameObject.AddComponent<CapsuleCollider>();
            capsule.height = 2f;
            capsule.radius = 0.5f;
            capsule.isTrigger = true;
            col = capsule;
        }
        else
        {
            col.isTrigger = true;
        }
        
        // 30초 후 자동 삭제
        Destroy(gameObject, 30f);
    }
    
    void Update()
    {
        // 일직선으로 전진 (Z축 음의 방향)
        transform.position += Vector3.forward * -moveSpeed * Time.deltaTime;
        
        // 걷기 애니메이션
        AnimateZombieWalk();
        
        // 플레이어 영역 도달 체크
        if (transform.position.z <= 0 && !hasAttacked)
        {
            AttackAndRemove();
        }
        
        // 맵 밖으로 나가면 삭제
        if (transform.position.z < -5f || Mathf.Abs(transform.position.x) > 30f)
        {
            Destroy(gameObject);
        }
    }
    
    void AnimateZombieWalk()
    {
        float walkSpeed = 3f;
        float currentTime = Time.time * walkSpeed + walkAnimOffset;
        
        // 몸체 흔들림
        transform.rotation = Quaternion.Euler(0, 0, Mathf.Sin(currentTime * 0.7f) * 8);
        
        foreach (Transform child in transform)
        {
            if (child.name == "LeftArm")
            {
                float leftArmSwing = Mathf.Sin(currentTime) * 25f;
                child.localRotation = Quaternion.Euler(leftArmSwing - 10, 0, 10);
            }
            else if (child.name == "RightArm")
            {
                float rightArmSwing = Mathf.Sin(currentTime + Mathf.PI) * 25f;
                child.localRotation = Quaternion.Euler(rightArmSwing - 10, 0, -10);
            }
            else if (child.name == "LeftLeg")
            {
                float leftLegSwing = Mathf.Sin(currentTime) * 20f;
                child.localRotation = Quaternion.Euler(leftLegSwing, 0, 0);
            }
            else if (child.name == "RightLeg")
            {
                float rightLegSwing = Mathf.Sin(currentTime + Mathf.PI) * 20f;
                child.localRotation = Quaternion.Euler(rightLegSwing, 0, 0);
            }
            else if (child.name == "Head")
            {
                float headBob = Mathf.Sin(currentTime * 1.5f) * 3f;
                float headTilt = Mathf.Sin(currentTime * 0.3f) * 8f;
                child.localRotation = Quaternion.Euler(headBob, headTilt, 0);
            }
        }
        
        // 위아래 움직임
        float bodyBob = Mathf.Abs(Mathf.Sin(currentTime * 2)) * 0.03f;
        transform.position = new Vector3(
            transform.position.x,
            transform.position.y + bodyBob,
            transform.position.z
        );
    }
    
    void CreateLocalZombieZone()
    {
        // 제거됨 - 좀비 존 생성하지 않음
    }
    
    IEnumerator AnimatePoisonEffect(GameObject effect)
    {
        float duration = 3f;
        float elapsed = 0f;
        Vector3 originalScale = effect.transform.localScale;
        
        while (elapsed < duration && effect != null)
        {
            elapsed += Time.deltaTime;
            
            float pulse = Mathf.Sin(elapsed * 3) * 0.2f + 1f;
            effect.transform.localScale = originalScale * pulse;
            
            Renderer renderer = effect.GetComponent<Renderer>();
            if (renderer != null)
            {
                Color color = renderer.material.color;
                color.a = Mathf.Lerp(0.4f, 0f, elapsed / duration);
                renderer.material.color = color;
            }
            
            yield return null;
        }
        
        if (effect != null)
            Destroy(effect);
    }
    
    void OnTriggerEnter(Collider other)
    {
        // 플레이어 영역에 도달
        if (other.CompareTag("Player") || other.CompareTag("PlayerArea"))
        {
            AttackAndRemove();
            return;
        }
        
        // 테트리스 블록과 충돌
        if (other.transform.parent != null)
        {
            Block block = other.transform.parent.GetComponent<Block>();
            if (block != null && !block.enabled)
            {
                // 고정된 블록과 충돌 시 데미지 입히고 제거
                AttackAndRemove();
            }
        }
    }
    
    void AttackAndRemove()
    {
        if (hasAttacked) return;
        hasAttacked = true;
        
        // 데미지 입히기
        DisasterManager manager = FindObjectOfType<DisasterManager>();
        if (manager != null)
        {
            manager.TakeDamage(damageAmount);
        }
        
        // 죽음 이펙트
        CreateDeathEffect();
        
        // 좀비 제거
        Destroy(gameObject, 0.1f);
    }
    
    void OnDestroy()
    {
        // 제거될 때 추가 이펙트 없음
    }
    
    void CreateDeathEffect()
    {
        for (int i = 0; i < 3; i++)
        {
            GameObject deathCloud = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            deathCloud.transform.position = transform.position + Random.insideUnitSphere * 0.5f;
            deathCloud.transform.localScale = Vector3.one * 0.5f;
            
            Renderer renderer = deathCloud.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.4f, 0.6f, 0.3f, 0.5f);
            mat.SetFloat("_Mode", 3);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
            renderer.material = mat;
            
            Destroy(deathCloud.GetComponent<Collider>());
            Destroy(deathCloud, 1.5f);
        }
    }
}