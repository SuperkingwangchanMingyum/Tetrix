using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/*
    This class is used to spawn blocks inside game and as a background at other screens
    Game blocks use Materials, UI preview uses Sprites
    Menu blocks have physics for collision
*/

public class Spawner : MonoBehaviour
{
    private List<GameObject> blocks;
    private List<GameObject> blocksImages;  // UI preview blocks
    private List<Material> colorMaterials;  // For game blocks
    private List<Sprite> previewSprites;    // For UI preview

    private int next = -1;
    private int nextColorIndex = -1;

    private float screenLeftBound;
    private float screenRightBound;

    static Spawner instance;

    void Start()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Get screen left and right bounds
        screenLeftBound = Camera.main.ScreenToWorldPoint(new Vector3(0, 0, 0)).x;
        screenRightBound = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, 0, 0)).x;
    }

    public void LoadBlocks()
    {
        blocks = new List<GameObject>();
        blocksImages = new List<GameObject>();
        colorMaterials = new List<Material>();
        previewSprites = new List<Sprite>();

        // Load block prefabs for gameplay
        var _blocks = Resources.LoadAll("Prefabs/Blocks");
        foreach (var b in _blocks)
            blocks.Add((GameObject)b);

        // Load UI preview block prefabs
        var _blocksUI = Resources.LoadAll("Prefabs/Next UI");
        foreach (var b in _blocksUI)
            blocksImages.Add((GameObject)b);

        // Load Materials for game blocks
        var _materials = Resources.LoadAll("Materials/Colors", typeof(Material));
        foreach (Material mat in _materials)
            colorMaterials.Add(mat);
        
        // Load Sprites for UI preview
        var _sprites = Resources.LoadAll("Graphics/Colors", typeof(Sprite));
        foreach (Sprite sprite in _sprites)
            previewSprites.Add(sprite);
        
        // Fallback if no materials found
        if (colorMaterials.Count == 0)
        {
            Debug.LogWarning("No materials found in Resources/Materials/Colors, creating default materials");
            CreateDefaultMaterials();
        }
        
        // Fallback if no preview sprites found
        if (previewSprites.Count == 0)
        {
            Debug.LogWarning("No sprites found in Resources/Graphics/Colors, creating default sprite");
            Texture2D tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            previewSprites.Add(Sprite.Create(tex, new Rect(0, 0, 1, 1), Vector2.one * 0.5f));
        }
    }
    
    private void CreateDefaultMaterials()
    {
        Color[] defaultColors = new Color[] 
        {
            Color.red,
            Color.blue,
            Color.green,
            Color.yellow,
            Color.cyan,
            Color.magenta,
            new Color(1f, 0.5f, 0f) // Orange
        };
        
        foreach (Color color in defaultColors)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = color;
            colorMaterials.Add(mat);
        }
    }

    // Spawn blocks during game
    public void Spawn()
    {
        if (blocks == null || blocks.Count == 0)
        {
            LoadBlocks();
        }
        
        GameObject block;

        // First spawn is random, then use the predetermined next block
        if (next == -1)
        {
            int i = Random.Range(0, blocks.Count);
            block = Instantiate(blocks[i], transform.position, Quaternion.identity);
            next = Random.Range(0, blocks.Count);
            nextColorIndex = Random.Range(0, colorMaterials.Count);
        }
        else
        {
            block = Instantiate(blocks[next], transform.position, Quaternion.identity);
        }

        // Apply material to the spawned block
        if (colorMaterials.Count > 0)
        {
            Material selectedMaterial = colorMaterials[nextColorIndex];
            ApplyMaterialToBlock(block, selectedMaterial);
        }
        
        // Prepare next block and color
        next = Random.Range(0, blocks.Count);
        nextColorIndex = Random.Range(0, Mathf.Max(1, colorMaterials.Count));
    }
    
    private void ApplyMaterialToBlock(GameObject block, Material material)
    {
        // For 3D objects with MeshRenderer
        MeshRenderer[] meshRenderers = block.GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer meshRenderer in meshRenderers)
        {
            meshRenderer.material = material;
        }
        
        // For 2D objects with SpriteRenderer (if any)
        SpriteRenderer[] spriteRenderers = block.GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer sr in spriteRenderers)
        {
            if (material != null)
            {
                sr.material = material;
                if (material.HasProperty("_Color"))
                {
                    sr.color = material.GetColor("_Color");
                }
            }
        }
    }

    // Return next block preview for UI (uses Sprites)
    public GameObject WhichIsNext()
    {
        if (blocksImages == null || blocksImages.Count == 0 || next == -1)
            return null;
            
        GameObject blockPreview = Instantiate(blocksImages[next]);
        
        // Apply sprite to UI preview
        if (previewSprites.Count > 0 && nextColorIndex >= 0 && nextColorIndex < previewSprites.Count)
        {
            Sprite selectedSprite = previewSprites[nextColorIndex];
            
            // Apply sprite to all Image components in the preview
            Image[] images = blockPreview.GetComponentsInChildren<Image>();
            foreach (Image img in images)
            {
                // Skip if this is a background or container image
                if (img.gameObject.name.Contains("Background") || img.gameObject.name.Contains("Container"))
                    continue;
                    
                img.sprite = selectedSprite;
                
                // Optional: If the sprite is white, we can tint it with the material color
                if (colorMaterials.Count > nextColorIndex && colorMaterials[nextColorIndex].HasProperty("_Color"))
                {
                    img.color = colorMaterials[nextColorIndex].GetColor("_Color");
                }
            }
        }

        return blockPreview;
    }

    // Spawn blocks inside menu (background decoration without physics)
    public void SpawnMenu()
    {
        if (blocks == null || blocks.Count == 0)
            return;
            
        int i = Random.Range(0, blocks.Count);

        // Check for overlap before spawning
        Vector3 pos = GetNonOverlappingPosition();
        
        GameObject block = Instantiate(blocks[i], pos, Quaternion.identity);

        // Disable the Block script for menu blocks
        Block blockScript = block.GetComponent<Block>();
        if (blockScript != null)
        {
            blockScript.enabled = false;
        }

        // Apply random material
        if (colorMaterials.Count > 0)
        {
            int rnd = Random.Range(0, colorMaterials.Count);
            Material selectedMaterial = colorMaterials[rnd];
            ApplyMaterialToBlock(block, selectedMaterial);
        }

        // Add simple falling animation without physics
        MenuBlockFall menuFall = block.AddComponent<MenuBlockFall>();
        menuFall.fallSpeed = 2f;
        menuFall.lifetime = 5f;
        menuFall.rotationSpeed = Random.Range(-30f, 30f); // Gentle rotation
        
        // Add to tracking list
        if (!menuBlocks.Contains(block))
            menuBlocks.Add(block);
    }
    
    // Find a position that doesn't overlap with existing blocks
    private Vector3 GetNonOverlappingPosition()
    {
        Vector3 basePos = new Vector3(
            Random.Range(screenLeftBound, screenRightBound),
            transform.position.y,
            transform.position.z
        );
        
        // Clean up null references
        menuBlocks.RemoveAll(item => item == null);
        
        // Check for overlaps with existing blocks
        float minDistance = 2f; // Minimum distance between blocks
        int maxAttempts = 10;
        
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            bool hasOverlap = false;
            
            foreach (GameObject existingBlock in menuBlocks)
            {
                if (existingBlock != null)
                {
                    float distance = Mathf.Abs(existingBlock.transform.position.x - basePos.x);
                    if (distance < minDistance && 
                        Mathf.Abs(existingBlock.transform.position.y - basePos.y) < 5f)
                    {
                        hasOverlap = true;
                        break;
                    }
                }
            }
            
            if (!hasOverlap)
                return basePos;
            
            // Try a new random position
            basePos.x = Random.Range(screenLeftBound, screenRightBound);
        }
        
        return basePos; // Return even if overlapping after max attempts
    }
    
    // Track menu blocks to prevent overlap
    private List<GameObject> menuBlocks = new List<GameObject>();

    IEnumerator DeleteMenuBlock(GameObject block)
    {
        yield return new WaitForSeconds(5f);
        
        // Remove from tracking list
        if (menuBlocks.Contains(block))
            menuBlocks.Remove(block);
        
        // Destroy the block
        if (block != null)
            Destroy(block);
    }
}

// Simple component for menu block falling animation (no physics)
public class MenuBlockFall : MonoBehaviour
{
    public float fallSpeed = 2f;
    public float lifetime = 5f;
    public float rotationSpeed = 0f;
    private float timer = 0f;
    
    void Update()
    {
        // Simple falling movement
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;
        
        // Simple rotation on Z-axis
        if (rotationSpeed != 0)
        {
            transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
        }
        
        // Destroy after lifetime
        timer += Time.deltaTime;
        if (timer >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}
