
using UnityEngine;
using System.Collections.Generic;

public class StarfieldController : MonoBehaviour
{
    [System.Serializable]
    public class StarLayer
    {
        public string layerName;
        public int count;
        public float speed;
        public float minSize;
        public float maxSize;
        public Color color;
        public int sortingOrder;
    }

    [SerializeField]
    private StarLayer[] layers = new StarLayer[]
    {
        new StarLayer
        {
            layerName = "FarStars",
            count = 150,
            speed = 0.3f,
            minSize = 0.015f,
            maxSize = 0.035f,
            color = new Color(0.6f, 0.7f, 0.9f, 0.5f),
            sortingOrder = -90
        },
        new StarLayer
        {
            layerName = "MediumStars",
            count = 80,
            speed = 0.8f,
            minSize = 0.035f,
            maxSize = 0.065f,
            color = new Color(0.8f, 0.9f, 1f, 0.8f),
            sortingOrder = -80
        },
        new StarLayer
        {
            layerName = "NearStars",
            count = 30,
            speed = 2f,
            minSize = 0.065f,
            maxSize = 0.1f,
            color = Color.white,
            sortingOrder = -70
        }
    };

    private class Star
    {
        public Transform transform;
        public float speed;
    }

    private readonly List<Star> stars = new List<Star>();

    private Camera mainCamera;
    private Sprite starSprite;
    private Texture2D starTexture;
    private Material starMaterial;

    private float left;
    private float right;
    private float top;
    private float bottom;

    void Start()
    {
        mainCamera = Camera.main;

        CalculateBounds();
        CreateStarSprite();

        foreach (StarLayer layer in layers)
        {
            CreateLayer(layer);
        }
    }

    void CalculateBounds()
    {
        float halfHeight = mainCamera.orthographicSize;
        float halfWidth = halfHeight * mainCamera.aspect;

        Vector3 center = mainCamera.transform.position;

        left = center.x - halfWidth;
        right = center.x + halfWidth;
        bottom = center.y - halfHeight;
        top = center.y + halfHeight;
    }

    void CreateStarSprite()
    {
        int resolution = 32;

        starTexture = new Texture2D(
            resolution, resolution, TextureFormat.RGBA32, false);

        starTexture.filterMode = FilterMode.Bilinear;
        starTexture.wrapMode = TextureWrapMode.Clamp;

        Vector2 center = new Vector2(15.5f, 15.5f);

        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                float distance = Vector2.Distance(
                    new Vector2(x, y), center) / 15.5f;

                float alpha = Mathf.Clamp01(1f - distance);

                alpha = Mathf.Pow(alpha, 0.6f);

                starTexture.SetPixel(
                    x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        starTexture.Apply();

        starSprite = Sprite.Create(
            starTexture,
            new Rect(0, 0, resolution, resolution),
            new Vector2(0.5f, 0.5f),
            resolution
        );

        Shader shader = Shader.Find(
            "Universal Render Pipeline/2D/Sprite-Unlit-Default");

        if (shader == null)
            shader = Shader.Find("Sprites/Default");

        if (shader != null)
            starMaterial = new Material(shader);
    }

    void CreateLayer(StarLayer layer)
    {
        GameObject layerObject = new GameObject(layer.layerName);

        layerObject.transform.SetParent(transform, false);

        for (int i = 0; i < layer.count; i++)
        {
            GameObject starObject = new GameObject("Star_" + i);

            starObject.transform.SetParent(
                layerObject.transform, false);

            starObject.transform.position = new Vector3(
                Random.Range(left, right),
                Random.Range(bottom, top),
                0f
            );

            float size = Random.Range(
                layer.minSize, layer.maxSize);

            starObject.transform.localScale =
                new Vector3(size, size, 1f);

            SpriteRenderer sr =
                starObject.AddComponent<SpriteRenderer>();

            sr.sprite = starSprite;
            sr.color = layer.color;
            sr.sortingOrder = layer.sortingOrder;

            if (starMaterial != null)
                sr.sharedMaterial = starMaterial;

            stars.Add(new Star
            {
                transform = starObject.transform,
                speed = layer.speed * Random.Range(0.85f, 1.15f)
            });
        }
    }

    void Update()
    {
        CalculateBounds();

        foreach (Star star in stars)
        {
            Vector3 position = star.transform.position;

            position.x -= star.speed * Time.deltaTime;

            if (position.x < left - 0.1f)
            {
                position.x = right + 0.1f;
                position.y = Random.Range(bottom, top);
            }

            star.transform.position = position;
        }
    }

    void OnDestroy()
    {
        if (starSprite != null)
            Destroy(starSprite);

        if (starTexture != null)
            Destroy(starTexture);

        if (starMaterial != null)
            Destroy(starMaterial);
    }
}

