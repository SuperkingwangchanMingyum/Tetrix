using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DisasterManager : MonoBehaviour
{
    public static DisasterManager instance;

    [Header("재난 설정")]
    public float disasterInterval = 15f;
    public float disasterSpeed = 5f;
    
    [Header("재난별 데미지")]
    public int tsunamiPushForce = 500;
    public int meteorExplosionDamage = 30;
    public int zombieDamagePerSecond = 5;
    
    [Header("좀비 프리팹")]
    public GameObject zombiePrefab;
    
    [Header("3D 카메라 설정")]
    public bool use3DView = true;
    public float cameraDistance = -15f;
    
    [Header("플레이어 체력")]
    public int maxHealth = 100;
    public int currentHealth;
    public Slider healthBar;
    public Text healthText;
    
    [Header("재난 경고")]
    public GameObject warningPanel;
    public Text warningText;
    
    private bool isGameOver = false;
    private Coroutine disasterSpawnRoutine;
    
    void Start()
    {
        instance = this;
        currentHealth = maxHealth;
        
        if (use3DView)
            Setup3DCamera();
        
        CreateUIElements();
        CreatePlayerArea();
        UpdateHealthUI();
        
        disasterSpawnRoutine = StartCoroutine(SpawnDisasterRoutine());
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SpawnDisaster(Disaster.DisasterType.Tsunami);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SpawnDisaster(Disaster.DisasterType.Meteor);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SpawnDisaster(Disaster.DisasterType.Zombie);
        }
    }
    
    void Setup3DCamera()
    {
        if (Camera.main != null)
        {
            Camera.main.transform.position = new Vector3(5, 15, -25);
            Camera.main.transform.rotation = Quaternion.Euler(20, 0, 0);
            Camera.main.fieldOfView = 70;
        }
    }
    
    void CreatePlayerArea()
    {
        GameObject playerArea = new GameObject("PlayerArea");
        
        try 
        {
            playerArea.tag = "PlayerArea";
        }
        catch
        {
            Debug.LogWarning("PlayerArea tag doesn't exist. Using Untagged.");
        }
        
        playerArea.transform.position = new Vector3(5, 10, 0);
        
        BoxCollider collider = playerArea.AddComponent<BoxCollider>();
        collider.size = new Vector3(12, 20, 5);
        collider.isTrigger = true;
    }
    
    void CreateUIElements()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("Canvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }
        
        if (healthBar == null)
        {
            GameObject healthBarObj = new GameObject("HealthBar");
            healthBarObj.transform.SetParent(canvas.transform, false);
            
            RectTransform rectTransform = healthBarObj.AddComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0.5f, 1f);
            rectTransform.anchorMax = new Vector2(0.5f, 1f);
            rectTransform.pivot = new Vector2(0.5f, 1f);
            rectTransform.anchoredPosition = new Vector2(0, -50);
            rectTransform.sizeDelta = new Vector2(400, 40);
            
            Image bgImage = healthBarObj.AddComponent<Image>();
            bgImage.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
            
            GameObject fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(healthBarObj.transform, false);
            RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
            fillAreaRect.anchorMin = Vector2.zero;
            fillAreaRect.anchorMax = Vector2.one;
            fillAreaRect.sizeDelta = new Vector2(-10, -10);
            fillAreaRect.anchoredPosition = Vector2.zero;
            
            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(fillArea.transform, false);
            RectTransform fillRect = fill.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = new Vector2(1, 1);
            fillRect.sizeDelta = Vector2.zero;
            fillRect.anchoredPosition = Vector2.zero;
            
            Image fillImage = fill.AddComponent<Image>();
            fillImage.color = new Color(0, 1, 0, 0.8f);
            
            healthBar = healthBarObj.AddComponent<Slider>();
            healthBar.fillRect = fillRect;
            healthBar.targetGraphic = fillImage;
            healthBar.minValue = 0;
            healthBar.maxValue = 1;
            healthBar.value = 1;
        }
        
        if (healthText == null)
        {
            GameObject healthTextObj = new GameObject("HealthText");
            healthTextObj.transform.SetParent(canvas.transform, false);
            
            RectTransform rectTransform = healthTextObj.AddComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0.5f, 1f);
            rectTransform.anchorMax = new Vector2(0.5f, 1f);
            rectTransform.pivot = new Vector2(0.5f, 1f);
            rectTransform.anchoredPosition = new Vector2(0, -100);
            rectTransform.sizeDelta = new Vector2(200, 30);
            
            healthText = healthTextObj.AddComponent<Text>();
            healthText.text = $"HP: {maxHealth}/{maxHealth}";
            healthText.font = Font.CreateDynamicFontFromOSFont("Arial", 24);
            healthText.fontSize = 24;
            healthText.alignment = TextAnchor.MiddleCenter;
            healthText.color = Color.white;
        }
        
        if (warningPanel == null)
        {
            warningPanel = new GameObject("WarningPanel");
            warningPanel.transform.SetParent(canvas.transform, false);
            
            RectTransform rectTransform = warningPanel.AddComponent<RectTransform>();
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.sizeDelta = Vector2.zero;
            rectTransform.anchoredPosition = Vector2.zero;
            
            Image panelImage = warningPanel.AddComponent<Image>();
            panelImage.color = new Color(1, 0, 0, 0.3f);
            
            GameObject warningTextObj = new GameObject("WarningText");
            warningTextObj.transform.SetParent(warningPanel.transform, false);
            
            RectTransform textRect = warningTextObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;
            textRect.anchoredPosition = Vector2.zero;
            
            warningText = warningTextObj.AddComponent<Text>();
            warningText.text = "";
            warningText.font = Font.CreateDynamicFontFromOSFont("Arial", 50);
            warningText.fontSize = 50;
            warningText.alignment = TextAnchor.MiddleCenter;
            warningText.color = Color.white;
            
            Shadow shadow = warningTextObj.AddComponent<Shadow>();
            shadow.effectDistance = new Vector2(3, -3);
            shadow.effectColor = Color.black;
            
            warningPanel.SetActive(false);
        }
    }
    
    IEnumerator SpawnDisasterRoutine()
    {
        yield return new WaitForSeconds(5f);
        
        while (!isGameOver)
        {
            yield return new WaitForSeconds(disasterInterval);
            
            Disaster.DisasterType randomDisaster = (Disaster.DisasterType)Random.Range(0, 3);
            StartCoroutine(ShowWarningAndSpawnDisaster(randomDisaster));
        }
    }
    
    IEnumerator ShowWarningAndSpawnDisaster(Disaster.DisasterType type)
    {
        if (warningPanel != null)
        {
            warningPanel.SetActive(true);
            
            switch (type)
            {
                case Disaster.DisasterType.Tsunami:
                    warningText.text = "거대한 쓰나미가 접근 중!";
                    break;
                case Disaster.DisasterType.Meteor:
                    warningText.text = "하늘에서 메테오가 떨어진다!";
                    break;
                case Disaster.DisasterType.Zombie:
                    warningText.text = "좀비 무리가 몰려온다!";
                    break;
            }
            
            for (int i = 0; i < 3; i++)
            {
                warningPanel.GetComponent<Image>().color = new Color(1, 0, 0, 0.6f);
                yield return new WaitForSeconds(0.3f);
                warningPanel.GetComponent<Image>().color = new Color(1, 0, 0, 0.2f);
                yield return new WaitForSeconds(0.3f);
            }
            
            warningPanel.SetActive(false);
        }
        
        SpawnDisaster(type);
    }
    
    void SpawnDisaster(Disaster.DisasterType type)
    {
        Vector3 spawnPosition = Vector3.zero;
        GameObject disaster = null;
        
        switch (type)
        {
            case Disaster.DisasterType.Tsunami:
                spawnPosition = new Vector3(5, 8, 50);
                disaster = Create3DTsunami(spawnPosition);
                break;
                
            case Disaster.DisasterType.Meteor:
                spawnPosition = new Vector3(Random.Range(0, 10), 60, 30);
                disaster = Create3DMeteor(spawnPosition);
                break;
                
            case Disaster.DisasterType.Zombie:
                float xPos = Random.Range(0, 10);
                spawnPosition = new Vector3(xPos, 0, 40);
                disaster = Create3DZombieHorde(spawnPosition);
                break;
        }
        
        if (disaster != null && type != Disaster.DisasterType.Zombie)
        {
            Disaster script = disaster.AddComponent<Disaster>();
            script.Initialize(type, disasterSpeed, 10);
        }
    }
    
    GameObject Create3DTsunami(Vector3 position)
    {
        GameObject tsunami = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tsunami.name = "Tsunami";
        tsunami.transform.position = position;
        tsunami.transform.localScale = new Vector3(20, 15, 3);
        
        Renderer renderer = tsunami.GetComponent<Renderer>();
        if (renderer != null)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0, 0.3f, 0.8f, 0.7f);
            mat.SetFloat("_Mode", 3);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
            renderer.material = mat;
        }
        
        for (int i = 0; i < 5; i++)
        {
            GameObject wave = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            wave.transform.SetParent(tsunami.transform);
            wave.transform.localPosition = new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(-0.3f, 0.3f), 0);
            wave.transform.localScale = new Vector3(Random.Range(0.3f, 0.6f), Random.Range(0.5f, 1f), 0.3f);
            wave.GetComponent<Renderer>().material = renderer.material;
            Destroy(wave.GetComponent<Collider>());
        }
        
        return tsunami;
    }
    
    GameObject Create3DMeteor(Vector3 position)
    {
        GameObject meteor = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        meteor.name = "Meteor";
        meteor.transform.position = position;
        meteor.transform.localScale = new Vector3(3, 3, 3);
        
        Renderer renderer = meteor.GetComponent<Renderer>();
        if (renderer != null)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.8f, 0.3f, 0, 1);
            mat.SetFloat("_Metallic", 0.5f);
            mat.SetFloat("_Glossiness", 0.8f);
            renderer.material = mat;
        }
        
        for (int i = 0; i < 8; i++)
        {
            GameObject flame = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            flame.transform.SetParent(meteor.transform);
            flame.transform.localPosition = Random.insideUnitSphere * 0.6f;
            flame.transform.localScale = Vector3.one * Random.Range(0.2f, 0.5f);
            
            Material flameMat = new Material(Shader.Find("Standard"));
            flameMat.color = new Color(1, Random.Range(0.3f, 0.7f), 0, 0.8f);
            flameMat.SetFloat("_Mode", 3);
            flameMat.renderQueue = 3000;
            flame.GetComponent<Renderer>().material = flameMat;
            Destroy(flame.GetComponent<Collider>());
        }
        
        Rigidbody rb = meteor.AddComponent<Rigidbody>();
        rb.mass = 10f;
        rb.linearDamping = 0.5f;
        
        return meteor;
    }
    
    GameObject Create3DZombieHorde(Vector3 position)
    {
        GameObject horde = new GameObject("ZombieHorde");
        horde.transform.position = position;
        
        int zombieCount = Random.Range(3, 8);
        
        for (int i = 0; i < zombieCount; i++)
        {
            GameObject zombie = null;
            
            if (zombiePrefab != null)
            {
                zombie = Instantiate(zombiePrefab);
                zombie.transform.position = position + new Vector3(Random.Range(-2f, 2f), 0, i * 1.5f);
                
                Animator animator = zombie.GetComponent<Animator>();
                if (animator != null)
                {
                    animator.SetBool("isWalking", true);
                }
            }
            else
            {
                zombie = CreateSingleZombie3D();
                zombie.transform.localPosition = new Vector3(Random.Range(-2f, 2f), 0, i * 1.5f);
            }
            
            zombie.transform.SetParent(horde.transform);
            
            ZombieFollower follower = zombie.AddComponent<ZombieFollower>();
            follower.moveSpeed = Random.Range(2f, 4f);
            follower.damageAmount = 5;
        }
        
        return horde;
    }
    
    GameObject CreateSingleZombie3D()
    {
        GameObject zombie = new GameObject("Zombie");
        
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.transform.SetParent(zombie.transform);
        body.transform.localPosition = Vector3.zero;
        body.transform.localScale = new Vector3(0.8f, 1.2f, 0.8f);
        body.GetComponent<Renderer>().material.color = new Color(0.3f, 0.4f, 0.2f);
        body.name = "Body";
        
        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.transform.SetParent(zombie.transform);
        head.transform.localPosition = new Vector3(0, 1.2f, 0);
        head.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
        head.GetComponent<Renderer>().material.color = new Color(0.4f, 0.5f, 0.3f);
        head.name = "Head";
        
        for (int i = 0; i < 2; i++)
        {
            GameObject arm = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            arm.transform.SetParent(zombie.transform);
            arm.transform.localPosition = new Vector3(i == 0 ? -0.6f : 0.6f, 0.5f, 0);
            arm.transform.localScale = new Vector3(0.2f, 0.8f, 0.2f);
            arm.transform.rotation = Quaternion.Euler(0, 0, i == 0 ? 15 : -15);
            arm.GetComponent<Renderer>().material.color = new Color(0.3f, 0.4f, 0.2f);
            arm.name = i == 0 ? "LeftArm" : "RightArm";
        }
        
        return zombie;
    }
    
    public void PushBlocks(Vector3 impactPoint, float force, float radius)
    {
        Debug.Log($"PushBlocks: Impact at {impactPoint}, Force: {force}, Radius: {radius}");
        
        // 테트리스 필드 중앙을 기준으로
        impactPoint = new Vector3(5, 5, 0);
        
        // 모든 분리된 블록 조각들 찾기
        GameObject[] allObjects = FindObjectsOfType<GameObject>();
        int blocksAffected = 0;
        
        foreach (GameObject obj in allObjects)
        {
            // 블록 조각인지 확인 (부모가 없고, 이름이 Cube 포함)
            if (obj.transform.parent == null && 
                (obj.name.Contains("Cube") || obj.name.Contains("Block") || 
                 obj.GetComponent<MeshRenderer>() != null))
            {
                // 테트리스 필드 범위 내의 블록만
                if (obj.transform.position.x >= -1 && obj.transform.position.x <= 11 &&
                    obj.transform.position.y >= 0 && obj.transform.position.y <= 20)
                {
                    float distance = Vector3.Distance(obj.transform.position, impactPoint);
                    
                    if (distance < radius)
                    {
                        // Field grid에서 제거
                        RemoveFromGrid(obj.transform);
                        
                        // Rigidbody 추가/가져오기
                        Rigidbody rb = obj.GetComponent<Rigidbody>();
                        if (rb == null)
                        {
                            rb = obj.AddComponent<Rigidbody>();
                            rb.mass = 0.5f;
                        }
                        
                        // 충격파 방향 계산
                        Vector3 pushDirection = (obj.transform.position - impactPoint).normalized;
                        pushDirection.y = Mathf.Abs(pushDirection.y) + 0.5f; // 위로 튀어오르게
                        pushDirection.z = 1f; // 뒤로 밀림
                        
                        // 거리에 반비례하는 힘
                        float distanceFactor = 1f - (distance / radius);
                        float actualForce = force * distanceFactor;
                        
                        // 힘 적용
                        rb.AddForce(pushDirection * actualForce, ForceMode.Impulse);
                        rb.AddTorque(Random.insideUnitSphere * actualForce * 0.5f);
                        
                        blocksAffected++;
                        
                        // 3초 후 제거
                        StartCoroutine(DestroyBlockAfterDelay(obj, 3f));
                    }
                }
            }
        }
        
        Debug.Log($"Tsunami pushed {blocksAffected} blocks");
        
        CreateShockwave(impactPoint, new Color(0, 0.5f, 1, 0.5f));
        TakeDamage(10);
    }
    
    public void ExplodeBlocks(Vector3 impactPoint, float force, float radius)
    {
        Debug.Log($"ExplodeBlocks: Impact at {impactPoint}, Force: {force}, Radius: {radius}");
        
        // 착륙 지점 보정
        impactPoint.y = 0;
        
        // 모든 분리된 블록 조각들 찾기
        GameObject[] allObjects = FindObjectsOfType<GameObject>();
        int blocksAffected = 0;
        
        foreach (GameObject obj in allObjects)
        {
            // 블록 조각인지 확인
            if (obj.transform.parent == null && 
                (obj.name.Contains("Cube") || obj.name.Contains("Block") || 
                 obj.GetComponent<MeshRenderer>() != null))
            {
                // 테트리스 필드 범위 내의 블록만
                if (obj.transform.position.x >= -1 && obj.transform.position.x <= 11 &&
                    obj.transform.position.y >= 0 && obj.transform.position.y <= 20)
                {
                    float distance = Vector3.Distance(obj.transform.position, impactPoint);
                    
                    if (distance < radius)
                    {
                        // Field grid에서 제거
                        RemoveFromGrid(obj.transform);
                        
                        // Rigidbody 추가/가져오기
                        Rigidbody rb = obj.GetComponent<Rigidbody>();
                        if (rb == null)
                        {
                            rb = obj.AddComponent<Rigidbody>();
                            rb.mass = 0.5f;
                        }
                        
                        // 폭발력 적용
                        rb.AddExplosionForce(force, impactPoint, radius, 3f);
                        
                        blocksAffected++;
                        
                        // 2초 후 제거
                        StartCoroutine(DestroyBlockAfterDelay(obj, 2f));
                    }
                }
            }
        }
        
        Debug.Log($"Meteor exploded {blocksAffected} blocks");
        
        TakeDamage(meteorExplosionDamage);
        CreateShockwave(impactPoint, new Color(1, 0.5f, 0, 0.8f));
    }
    
    void RemoveFromGrid(Transform block)
    {
        if (Field.instance == null || Field.instance.grid == null) return;
        
        // 모든 그리드 위치에서 이 블록 제거
        for (int y = 0; y < Field.instance.h; y++)
        {
            for (int x = 0; x < Field.instance.w; x++)
            {
                if (Field.instance.grid[x, y] == block)
                {
                    Field.instance.grid[x, y] = null;
                    Debug.Log($"Removed block from grid at ({x}, {y})");
                }
            }
        }
    }
    
    public void CreateZombieZone(Vector3 position, float radius)
    {
        // 사용하지 않음
    }
    
    void CreateShockwave(Vector3 center, Color color)
    {
        GameObject shockwave = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        shockwave.transform.position = center;
        shockwave.transform.localScale = Vector3.one * 0.1f;
        
        Renderer renderer = shockwave.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        mat.SetFloat("_Mode", 3);
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.DisableKeyword("_ALPHATEST_ON");
        mat.EnableKeyword("_ALPHABLEND_ON");
        mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        mat.renderQueue = 3000;
        renderer.material = mat;
        
        Destroy(shockwave.GetComponent<Collider>());
        StartCoroutine(ExpandShockwave(shockwave));
    }
    
    IEnumerator ExpandShockwave(GameObject shockwave)
    {
        float duration = 0.5f;
        float elapsed = 0f;
        Color originalColor = shockwave.GetComponent<Renderer>().material.color;
        
        while (elapsed < duration && shockwave != null)
        {
            elapsed += Time.deltaTime;
            float scale = Mathf.Lerp(0.1f, 15f, elapsed / duration);
            shockwave.transform.localScale = Vector3.one * scale;
            
            Color color = originalColor;
            color.a = Mathf.Lerp(originalColor.a, 0f, elapsed / duration);
            shockwave.GetComponent<Renderer>().material.color = color;
            
            yield return null;
        }
        
        if (shockwave != null)
            Destroy(shockwave);
    }
    
    IEnumerator DestroyBlockAfterDelay(GameObject block, float delay)
    {
        yield return new WaitForSeconds(delay);
        
        if (block == null) yield break;
        
        Renderer renderer = block.GetComponent<Renderer>();
        if (renderer != null)
        {
            float fadeTime = 1f;
            float elapsed = 0f;
            Color originalColor = renderer.material.color;
            
            while (elapsed < fadeTime && block != null)
            {
                elapsed += Time.deltaTime;
                Color color = originalColor;
                color.a = Mathf.Lerp(1f, 0f, elapsed / fadeTime);
                renderer.material.color = color;
                yield return null;
            }
        }
        
        if (block != null)
            Destroy(block);
    }
    
    public void TakeDamage(int damage)
    {
        if (isGameOver) return;
        
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthUI();
        
        if (currentHealth <= 0)
            GameOver();
        else
            StartCoroutine(CameraShake());
    }
    
    void UpdateHealthUI()
    {
        if (healthBar != null)
            healthBar.value = (float)currentHealth / maxHealth;
        
        if (healthText != null)
        {
            healthText.text = $"HP: {currentHealth}/{maxHealth}";
            
            if (currentHealth <= maxHealth * 0.3f)
                healthText.color = Color.red;
            else if (currentHealth <= maxHealth * 0.6f)
                healthText.color = Color.yellow;
            else
                healthText.color = Color.white;
        }
    }
    
    IEnumerator CameraShake()
    {
        if (Camera.main == null) yield break;
        
        Vector3 originalPos = Camera.main.transform.position;
        float duration = 0.5f;
        float elapsed = 0f;
        float magnitude = 0.5f;
        
        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;
            float z = Random.Range(-0.5f, 0.5f) * magnitude;
            
            Camera.main.transform.position = originalPos + new Vector3(x, y, z);
            
            elapsed += Time.deltaTime;
            magnitude = Mathf.Lerp(0.5f, 0f, elapsed / duration);
            yield return null;
        }
        
        Camera.main.transform.position = originalPos;
    }
    
    void GameOver()
    {
        isGameOver = true;
        
        if (disasterSpawnRoutine != null)
            StopCoroutine(disasterSpawnRoutine);
        
        if (warningPanel != null)
        {
            warningPanel.SetActive(true);
            warningText.text = "GAME OVER\n모든 방어선이 무너졌습니다!";
            warningPanel.GetComponent<Image>().color = new Color(0, 0, 0, 0.8f);
        }
        
        StartCoroutine(ReturnToMenu());
    }
    
    IEnumerator ReturnToMenu()
    {
        yield return new WaitForSeconds(3f);
        UnityEngine.SceneManagement.SceneManager.LoadScene("Menu");
    }
}