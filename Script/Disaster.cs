using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Disaster : MonoBehaviour
{
    public enum DisasterType
    {
        Tsunami,
        Meteor,
        Zombie
    }
    
    private DisasterType disasterType;
    private float moveSpeed;
    private int damageValue;
    private bool hasHit = false;
    private float meteorGravity = 0;
    
    // 목표 위치 (테트리스 필드)
    private Vector3 targetPosition = new Vector3(5, 0, 0);
    
    public void Initialize(DisasterType type, float speed, int damage)
    {
        disasterType = type;
        moveSpeed = speed;
        damageValue = damage;
        
        // 재난별 초기 설정
        switch (disasterType)
        {
            case DisasterType.Tsunami:
                // 쓰나미는 멀리서 시작 (Z=50)
                transform.position = new Vector3(5, 8, 50);
                StartCoroutine(TsunamiWaveAnimation());
                break;
                
            case DisasterType.Meteor:
                // 메테오는 높고 멀리서 시작
                transform.position = new Vector3(Random.Range(0, 10), 60, 30);
                meteorGravity = 1f;
                StartCoroutine(MeteorTrailEffect());
                break;
                
            case DisasterType.Zombie:
                // 좀비는 DisasterManager가 개별 처리
                break;
        }
        
        // 60초 후 자동 삭제 (긴 거리 이동 대비)
        Destroy(gameObject, 60f);
    }
    
    void Update()
    {
        if (hasHit) return;
        
        switch (disasterType)
        {
            case DisasterType.Tsunami:
                MoveTsunami();
                break;
                
            case DisasterType.Meteor:
                MoveMeteor();
                break;
                
            case DisasterType.Zombie:
                // 좀비는 개별 ZombieFollower가 처리
                break;
        }
        
        CheckCollision();
    }
    
    void MoveTsunami()
    {
        // Z축을 따라 직진 (테트리스 필드를 향해)
        transform.position += Vector3.forward * -moveSpeed * Time.deltaTime;
        
        // 물결 효과
        float waveHeight = Mathf.Sin(Time.time * 2) * 0.5f;
        transform.position = new Vector3(
            transform.position.x, 
            8 + waveHeight, 
            transform.position.z
        );
        
        // 거리에 따라 크기 변화 (가까워질수록 커짐)
        float distance = Mathf.Abs(transform.position.z);
        float scale = Mathf.Lerp(2f, 1f, distance / 50f);
        transform.localScale = new Vector3(20 * scale, 15 * scale, 3);
    }
    
    void MoveMeteor()
    {
        // 중력 가속
        meteorGravity += 9.8f * Time.deltaTime;
        
        // 포물선 운동 (아래로 + 앞으로)
        Vector3 movement = new Vector3(0, -meteorGravity, -moveSpeed) * Time.deltaTime;
        transform.position += movement;
        
        // 회전 효과
        transform.Rotate(Vector3.forward * 300 * Time.deltaTime);
        transform.Rotate(Vector3.right * 200 * Time.deltaTime);
        
        // 크기 변화 (가까워질수록 커짐)
        float distance = Vector3.Distance(transform.position, targetPosition);
        float scale = Mathf.Lerp(1.5f, 1f, distance / 60f);
        transform.localScale = Vector3.one * 3 * scale;
    }
    
    void CheckCollision()
    {
        // 쓰나미가 테트리스 필드에 도달 (Z = 0)
        if (disasterType == DisasterType.Tsunami && transform.position.z <= 0)
        {
            OnHitWall();
        }
        
        // 메테오가 바닥에 도달
        if (disasterType == DisasterType.Meteor && transform.position.y <= 0)
        {
            OnHitWall();
        }
    }
    
    void OnHitWall()
    {
        if (hasHit) return;
        hasHit = true;
        
        Vector3 impactPoint = transform.position;
        DisasterManager manager = FindObjectOfType<DisasterManager>();
        
        switch (disasterType)
        {
            case DisasterType.Tsunami:
                CreateTsunamiImpact();
                if (manager != null)
                {
                    // 충격 지점은 테트리스 필드 중앙
                    impactPoint = new Vector3(5, 5, 0);
                    manager.PushBlocks(impactPoint, 1500f, 20f);
                }
                break;
                
            case DisasterType.Meteor:
                CreateMeteorExplosion();
                if (manager != null)
                {
                    // 메테오 착륙 지점
                    impactPoint.y = 0;
                    manager.ExplodeBlocks(impactPoint, 2500f, 15f);
                }
                break;
        }
        
        StartCoroutine(RemoveDisaster());
    }
    
    IEnumerator TsunamiWaveAnimation()
    {
        while (!hasHit)
        {
            foreach (Transform child in transform)
            {
                if (child.name.Contains("Sphere"))
                {
                    float wave = Mathf.Sin(Time.time * 3 + child.GetSiblingIndex()) * 0.2f;
                    child.localPosition = new Vector3(
                        child.localPosition.x, 
                        wave, 
                        child.localPosition.z
                    );
                }
            }
            yield return null;
        }
    }
    
    IEnumerator MeteorTrailEffect()
    {
        while (!hasHit)
        {
            GameObject trail = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            trail.transform.position = transform.position + Vector3.up * 1f;
            trail.transform.localScale = Vector3.one * Random.Range(0.5f, 1.2f);
            
            Renderer renderer = trail.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(1, Random.Range(0.3f, 0.8f), 0, 0.8f);
            mat.SetFloat("_Mode", 3);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
            renderer.material = mat;
            
            Destroy(trail.GetComponent<Collider>());
            StartCoroutine(FadeTrail(trail));
            
            yield return new WaitForSeconds(0.05f);
        }
    }
    
    void CreateTsunamiImpact()
    {
        // 물 폭발 효과
        for (int i = 0; i < 50; i++)
        {
            GameObject splash = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            splash.transform.position = transform.position + Random.insideUnitSphere * 5;
            splash.transform.localScale = Vector3.one * Random.Range(0.5f, 2f);
            
            Renderer renderer = splash.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0, 0.5f, 1, 0.8f);
            mat.SetFloat("_Mode", 3);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
            renderer.material = mat;
            
            Rigidbody rb = splash.AddComponent<Rigidbody>();
            rb.linearVelocity = Random.insideUnitSphere * 25;
            rb.linearDamping = 1.5f;
            
            Destroy(splash, 3f);
        }
        
        // 카메라 흔들림
        StartCoroutine(ShakeCamera(1f, 0.8f));
    }
    
    void CreateMeteorExplosion()
    {
        // 폭발 구체
        GameObject explosion = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        explosion.transform.position = transform.position;
        explosion.transform.localScale = Vector3.one * 0.1f;
        
        Renderer renderer = explosion.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(1, 0.5f, 0, 0.9f);
        mat.SetFloat("_Mode", 3);
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.DisableKeyword("_ALPHATEST_ON");
        mat.EnableKeyword("_ALPHABLEND_ON");
        mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        mat.renderQueue = 3000;
        renderer.material = mat;
        
        Destroy(explosion.GetComponent<Collider>());
        StartCoroutine(ExpandExplosion(explosion));
        
        // 파편들
        for (int i = 0; i < 30; i++)
        {
            GameObject fragment = GameObject.CreatePrimitive(PrimitiveType.Cube);
            fragment.transform.position = transform.position;
            fragment.transform.localScale = Vector3.one * Random.Range(0.3f, 1f);
            fragment.transform.rotation = Random.rotation;
            
            Material fragMat = new Material(Shader.Find("Standard"));
            fragMat.color = new Color(1, Random.Range(0.3f, 0.7f), 0);
            fragment.GetComponent<Renderer>().material = fragMat;
            
            Rigidbody rb = fragment.AddComponent<Rigidbody>();
            rb.linearVelocity = Random.insideUnitSphere * 20 + Vector3.up * 15;
            rb.angularVelocity = Random.insideUnitSphere * 10;
            
            Destroy(fragment, 4f);
        }
        
        // 카메라 흔들림
        StartCoroutine(ShakeCamera(1.5f, 1.2f));
    }
    
    IEnumerator ShakeCamera(float duration, float magnitude)
    {
        if (Camera.main == null) yield break;
        
        Vector3 originalPos = Camera.main.transform.position;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;
            
            Camera.main.transform.position = originalPos + new Vector3(x, y, 0);
            
            elapsed += Time.deltaTime;
            magnitude = Mathf.Lerp(magnitude, 0f, elapsed / duration);
            yield return null;
        }
        
        Camera.main.transform.position = originalPos;
    }
    
    IEnumerator ExpandExplosion(GameObject explosion)
    {
        float duration = 1.5f;
        float elapsed = 0f;
        
        while (elapsed < duration && explosion != null)
        {
            elapsed += Time.deltaTime;
            float scale = Mathf.Lerp(0.1f, 12f, elapsed / duration);
            explosion.transform.localScale = Vector3.one * scale;
            
            Color color = explosion.GetComponent<Renderer>().material.color;
            color.a = Mathf.Lerp(0.9f, 0f, elapsed / duration);
            explosion.GetComponent<Renderer>().material.color = color;
            
            yield return null;
        }
        
        if (explosion != null)
            Destroy(explosion);
    }
    
    IEnumerator FadeTrail(GameObject trail)
    {
        Renderer renderer = trail.GetComponent<Renderer>();
        Color color = renderer.material.color;
        float fadeTime = 2f;
        float elapsed = 0f;
        
        while (elapsed < fadeTime && trail != null)
        {
            elapsed += Time.deltaTime;
            color.a = Mathf.Lerp(0.8f, 0f, elapsed / fadeTime);
            trail.transform.localScale *= 0.95f;
            
            if (renderer != null)
                renderer.material.color = color;
            
            yield return null;
        }
        
        if (trail != null)
            Destroy(trail);
    }
    
    IEnumerator RemoveDisaster()
    {
        yield return new WaitForSeconds(0.5f);
        
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        float fadeTime = 1f;
        float elapsed = 0f;
        
        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeTime);
            
            foreach (Renderer r in renderers)
            {
                if (r != null)
                {
                    Color color = r.material.color;
                    color.a = alpha;
                    r.material.color = color;
                }
            }
            yield return null;
        }
        
        Destroy(gameObject);
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (hasHit) return;
        
        // 블록과 직접 충돌 시
        if (other.CompareTag("Block") || other.name.Contains("Cube"))
        {
            OnHitWall();
        }
    }
}