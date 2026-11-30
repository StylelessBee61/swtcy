using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RunnerTrack : MonoBehaviour
{
    private const int Length = 60;
    private readonly Queue<Transform> sections = new Queue<Transform>();
    private Material asphalt, dark, guide, yellow, orange, ivory, building, shieldColor, magnetColor, slowColor;
    private Transform player, cameraRig, avatar, ponytail, leftLeg, rightLeg, leftKnee, rightKnee, leftArm, rightArm;
    private CharacterController controller;
    private Camera runnerCamera;
    private AudioSource audioSource;
    private AudioClip pickup, crash, powerUpSound, shieldHitSound;
    private float nextSection = -12f;
    private int sectionNumber;
    private int clearLane;
    private float stride;

    private void Start()
    {
        PlayerController runner = FindAnyObjectByType<PlayerController>();
        player = runner.transform;
        controller = runner.GetComponent<CharacterController>();
        runnerCamera = Camera.main;
        cameraRig = runnerCamera.transform;
        foreach (Renderer renderer in player.GetComponentsInChildren<Renderer>())
            renderer.enabled = false;
        foreach (Collider collider in player.GetComponents<Collider>())
            if (collider != controller)
                collider.enabled = false;

        runnerCamera.clearFlags = CameraClearFlags.SolidColor;
        runnerCamera.backgroundColor = new Color32(17, 14, 20, 255);
        runnerCamera.fieldOfView = 55f;
        RenderSettings.fog = true;
        RenderSettings.fogColor = runnerCamera.backgroundColor;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 36f;
        RenderSettings.fogEndDistance = 108f;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color32(132, 119, 125, 255);

        asphalt = Resources.Load<Material>("RutaNeon/Asfalto");
        dark = Resources.Load<Material>("RutaNeon/Grafito");
        guide = Resources.Load<Material>("RutaNeon/Rosa eléctrico");
        yellow = Resources.Load<Material>("RutaNeon/Oro");
        orange = Resources.Load<Material>("RutaNeon/Naranja");
        ivory = Resources.Load<Material>("RutaNeon/Marfil");
        building = Resources.Load<Material>("RutaNeon/Grafito fachada");
        shieldColor = Resources.Load<Material>("RutaNeon/Cian");
        magnetColor = Resources.Load<Material>("RutaNeon/Verde imán");
        slowColor = Resources.Load<Material>("RutaNeon/Violeta freno");
        BuildRunner();
        audioSource = gameObject.AddComponent<AudioSource>();
        pickup = Tone("Recoger ficha", 0.16f, 620f, 1280f);
        crash = Tone("Impacto", 0.32f, 158f, 38f);
        powerUpSound = Tone("Mejora recogida", .27f, 420f, 1650f);
        shieldHitSound = Tone("Escudo roto", .22f, 360f, 90f);

        for (int i = 0; i < 3; i++)
            AddSection();
    }

    private void LateUpdate()
    {
        if (player == null)
            return;

        Vector3 position = player.position;
        float portrait = Mathf.Clamp01((1.15f - runnerCamera.aspect) / .65f);
        float height = Mathf.Lerp(4.8f, 5.5f, portrait) + (position.y - 1f) * .24f;
        runnerCamera.fieldOfView = Mathf.Lerp(55f, 73f, portrait);
        cameraRig.position = new Vector3(position.x * Mathf.Lerp(.34f, .10f, portrait),
            height, position.z - Mathf.Lerp(8.4f, 11.5f, portrait));
        cameraRig.rotation = Quaternion.Euler(Mathf.Lerp(15f, 19f, portrait), 0f, 0f);

        if (GameManager.Instance.IsGameOver || GameManager.Instance.IsPaused)
            return;

        if (position.z >= nextSection - 105f)
            AddSection();
        if (sections.Peek().position.z + Length < position.z - 16f)
            Destroy(sections.Dequeue().gameObject);

        if (position.z > 3000f)
        {
            const float shift = 2400f;
            controller.enabled = false;
            player.position -= Vector3.forward * shift;
            controller.enabled = true;
            foreach (Transform section in sections)
                section.position -= Vector3.forward * shift;
            nextSection -= shift;
        }

        stride += Time.deltaTime * 13f;
        float swing = controller.isGrounded ? Mathf.Sin(stride) * 37f : 14f;
        leftLeg.localRotation = Quaternion.Euler(swing, 0f, 0f);
        rightLeg.localRotation = Quaternion.Euler(-swing, 0f, 0f);
        leftArm.localRotation = Quaternion.Euler(-swing * 0.8f, 0f, 0f);
        rightArm.localRotation = Quaternion.Euler(swing * 0.8f, 0f, 0f);
        leftKnee.localRotation = Quaternion.Euler(10f + Mathf.Max(0f, -swing) * 1.4f, 0f, 0f);
        rightKnee.localRotation = Quaternion.Euler(10f + Mathf.Max(0f, swing) * 1.4f, 0f, 0f);
        ponytail.localRotation = Quaternion.Euler(
            Mathf.Cos(stride * 2f) * 10f, Mathf.Sin(stride) * 15f, Mathf.Cos(stride) * 6f);
        avatar.localPosition = Vector3.up * (controller.isGrounded ? 0.035f * Mathf.Abs(Mathf.Sin(stride)) : 0f);
    }

    private void AddSection()
    {
        Transform section = new GameObject("Tramo " + sectionNumber).transform;
        section.SetParent(transform);
        section.position = Vector3.forward * nextSection;
        sections.Enqueue(section);
        nextSection += Length;

        Part(section, "Asfalto", 0, -0.5f, Length / 2f, 10, 1, Length, asphalt, solid: true);
        for (int side = -1; side <= 1; side += 2)
        {
            Part(section, "Borde", 5.1f * side, -0.15f, 30, 0.35f, 0.55f, Length, dark);
            Part(section, "Guía luminosa", 4.86f * side, 0.025f, 30, 0.11f, 0.05f, Length, guide);
            for (int z = 5; z < Length; z += 10)
            {
                float height = Random.Range(4f, 17f);
                float x = side * Random.Range(9f, 15f);
                Part(section, "Torre", x, height / 2f - 2f, z, 4.2f, height, 7, building);
                for (int floor = 1; floor < height - 2f; floor += 2)
                    Part(section, "Ventana", x - side * 2.12f, floor, z, 0.06f, 0.28f, 3.9f,
                        floor % 3 == 0 ? yellow : dark);
            }
        }

        for (int z = 3; z < Length; z += 6)
        {
            Part(section, "Separador", -1.5f, 0.02f, z, 0.08f, 0.04f, 2.4f, ivory);
            Part(section, "Separador", 1.5f, 0.02f, z, 0.08f, 0.04f, 2.4f, ivory);
        }

        int gap = sectionNumber < 2 ? 10 : sectionNumber < 5 ? 9 : 8;
        int rowIndex = 0;
        for (int row = sectionNumber == 0 ? 22 : 5; row < Length - 4; row += gap, rowIndex++)
        {
            // Keep the next clear lane within one lane change of the previous one.
            int left = Mathf.Max(-1, clearLane - 1);
            int right = Mathf.Min(1, clearLane + 1);
            clearLane = Random.Range(left, right + 1);

            int blocked = (clearLane + Random.Range(1, 3) + 1) % 3 - 1;
            bool doubleRow = sectionNumber > 0 && Random.value < Mathf.Min(0.8f, 0.34f + sectionNumber * 0.08f);
            Barrier(section, blocked * 3f, row, Random.value < 0.5f);
            if (doubleRow)
                Barrier(section, -(clearLane + blocked) * 3f, row, Random.value < 0.65f);

            if (rowIndex == 1 && (sectionNumber < 4 || sectionNumber % 2 == 1))
            {
                int rotationIndex = sectionNumber < 4 ? sectionNumber : (sectionNumber + 3) / 2;
                PowerUp(section, clearLane * 3f, row - .5f, (PowerUpKind)(rotationIndex % 4));
            }
            else
            {
                for (int i = 0; i < 3; i++)
                    Token(section, clearLane * 3f, row - 2 + i * 1.5f);
            }
        }

        sectionNumber++;
    }

    private void Barrier(Transform section, float x, float z, bool tall)
    {
        float height = tall ? 2.55f : 0.75f;
        Transform body = Part(section, tall ? "Carga alta" : "Valla baja", x, height / 2f, z,
            tall ? 1.7f : 2.1f, height, tall ? 1.5f : 0.45f, tall ? orange : dark, solid: true);
        body.tag = "Obstacle";
        Part(body, "Banda reflectante", 0, 0.22f, -0.51f, 0.96f, 0.12f, 0.03f, tall ? ivory : orange);
        Part(body, "Reflector izquierdo", -0.36f, -0.15f, -0.52f, 0.14f, 0.17f, 0.04f, yellow);
        Part(body, "Reflector derecho", 0.36f, -0.15f, -0.52f, 0.14f, 0.17f, 0.04f, yellow);
    }

    private void Token(Transform section, float x, float z)
    {
        Transform token = new GameObject("Ficha").transform;
        token.SetParent(section, false);
        token.localPosition = new Vector3(x, 1.05f, z);
        Transform disk = Part(token, "Disco", 0, 0, 0, 0.62f, 0.08f, 0.62f, yellow, PrimitiveType.Cylinder);
        disk.localRotation = Quaternion.Euler(90f, 0f, 0f);
        Part(token, "Sello", 0, 0, -0.095f, 0.14f, 0.24f, 0.035f, dark).localRotation =
            Quaternion.Euler(0, 0, 45f);
        var trigger = token.gameObject.AddComponent<SphereCollider>();
        trigger.radius = 0.46f;
        trigger.isTrigger = true;
        token.gameObject.AddComponent<Rigidbody>().isKinematic = true;
        token.gameObject.AddComponent<Coin>();
    }

    private void PowerUp(Transform section, float x, float z, PowerUpKind kind)
    {
        string name;
        Material color;
        switch (kind)
        {
            case PowerUpKind.Shield:
                name = "ESCUDO";
                color = shieldColor;
                break;
            case PowerUpKind.DoubleScore:
                name = "X2";
                color = guide;
                break;
            case PowerUpKind.Magnet:
                name = "IMÁN";
                color = magnetColor;
                break;
            default:
                name = "FRENO";
                color = slowColor;
                break;
        }

        Transform pickup = Joint(section, "Mejora · " + name, x, 1.16f, z);
        Transform model = Joint(pickup, "Símbolo", 0, 0, 0);
        switch (kind)
        {
            case PowerUpKind.Shield:
                Part(model, "Placa", 0, 0, 0, .73f, .74f, .16f, color)
                    .localRotation = Quaternion.Euler(0, 0, 45);
                Part(model, "Centro", 0, 0, -.085f, .43f, .43f, .036f, dark)
                    .localRotation = Quaternion.Euler(0, 0, 45);
                break;
            case PowerUpKind.DoubleScore:
                Part(model, "Núcleo", 0, 0, 0, .64f, .64f, .64f, color, PrimitiveType.Sphere);
                Part(model, "Aro", 0, 0, 0, .85f, .14f, .85f, yellow, PrimitiveType.Cylinder)
                    .localRotation = Quaternion.Euler(25f, 0, 18f);
                break;
            case PowerUpKind.Magnet:
                Part(model, "Puente", 0, -.28f, 0, .67f, .22f, .20f, color);
                for (int side = -1; side <= 1; side += 2)
                {
                    Part(model, "Brazo", side * .23f, -.01f, 0, .20f, .50f, .20f, color);
                    Part(model, "Polo", side * .23f, .26f, 0, .20f, .14f, .20f, ivory);
                }
                break;
            case PowerUpKind.Slow:
                Part(model, "Marco superior", 0, .32f, 0, .65f, .10f, .24f, color);
                Part(model, "Marco inferior", 0, -.32f, 0, .65f, .10f, .24f, color);
                for (int side = -1; side <= 1; side += 2)
                    Part(model, "Reloj", 0, 0, 0, .15f, .76f, .15f, color)
                        .localRotation = Quaternion.Euler(0, 0, side * 32f);
                break;
        }

        var caption = Joint(pickup, "Identificador", 0, .63f, -.13f).gameObject.AddComponent<TextMeshPro>();
        caption.text = name;
        caption.fontSize = 2.65f;
        caption.fontStyle = FontStyles.Bold;
        caption.alignment = TextAlignmentOptions.Center;
        caption.rectTransform.sizeDelta = new Vector2(1.65f, .36f);
        caption.color = color.color;

        var trigger = pickup.gameObject.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = .63f;
        pickup.gameObject.AddComponent<Rigidbody>().isKinematic = true;
        var powerUp = pickup.gameObject.AddComponent<RunnerPowerUp>();
        powerUp.Kind = kind;
        powerUp.Model = model;
    }

    private void BuildRunner()
    {
        Material skin = Resources.Load<Material>("RutaNeon/Piel");
        Material hair = Resources.Load<Material>("RutaNeon/Pelo rojo");
        Material hairLight = Resources.Load<Material>("RutaNeon/Pelo cobrizo");
        Material pink = Resources.Load<Material>("RutaNeon/Rosa eléctrico");

        avatar = Joint(player, "Corredora", 0, 0, 0);
        Oval(avatar, "Cintura", 0, -0.21f, 0, 0.37f, 0.29f, 0.26f, dark);
        Oval(avatar, "Chaqueta", 0, 0.025f, 0.015f, 0.51f, 0.58f, 0.32f, dark);
        Oval(avatar, "Cuello alto", 0, 0.25f, 0.02f, 0.27f, 0.16f, 0.25f, dark);
        Oval(avatar, "Cuello", 0, 0.32f, 0.045f, 0.16f, 0.2f, 0.15f, skin);
        Part(avatar, "Banda de cintura", 0, -0.17f, 0, 0.35f, 0.045f, 0.27f, pink);
        Part(avatar, "Rayas de chaqueta", 0, 0.13f, -0.153f, 0.18f, 0.032f, 0.022f, pink);

        Oval(avatar, "Cara", 0, 0.55f, 0.048f, 0.39f, 0.47f, 0.37f, skin);
        Oval(avatar, "Cabello", 0, 0.626f, -0.043f, 0.43f, 0.45f, 0.40f, hair);
        Oval(avatar, "Flequillo lateral", -0.126f, 0.66f, 0.114f, 0.17f, 0.24f, 0.21f, hairLight)
            .localRotation = Quaternion.Euler(-12f, 0f, -26f);
        Oval(avatar, "Mechón lateral", 0.159f, 0.57f, 0.068f, 0.12f, 0.34f, 0.15f, hair)
            .localRotation = Quaternion.Euler(0f, 0f, -15f);
        Oval(avatar, "Ojo izquierdo", -0.085f, 0.54f, 0.212f, 0.075f, 0.044f, 0.035f, dark);
        Oval(avatar, "Ojo derecho", 0.085f, 0.54f, 0.212f, 0.075f, 0.044f, 0.035f, dark);

        ponytail = Joint(avatar, "Coleta", 0.08f, 0.74f, -0.19f);
        Oval(ponytail, "Liga", 0, 0, -0.025f, 0.16f, 0.16f, 0.17f, pink);
        Oval(ponytail, "Coleta superior", 0.03f, -0.091f, -0.164f, 0.23f, 0.36f, 0.24f, hairLight)
            .localRotation = Quaternion.Euler(54f, 0f, 10f);
        Oval(ponytail, "Coleta inferior", -0.015f, -0.24f, -0.29f, 0.18f, 0.41f, 0.17f, hair)
            .localRotation = Quaternion.Euler(22f, 0f, -13f);
        Oval(ponytail, "Punta de la coleta", -0.07f, -0.42f, -0.37f, 0.105f, 0.26f, 0.10f, hairLight)
            .localRotation = Quaternion.Euler(26f, 0f, -18f);

        leftLeg = BuildLeg("Pierna izquierda", -0.12f, pink, out leftKnee);
        rightLeg = BuildLeg("Pierna derecha", 0.12f, pink, out rightKnee);
        leftArm = BuildArm("Brazo izquierdo", -0.26f, skin, pink);
        rightArm = BuildArm("Brazo derecho", 0.26f, skin, pink);
    }

    private Transform BuildLeg(string label, float x, Material pink, out Transform knee)
    {
        Transform hip = Joint(avatar, label, x, -0.27f, 0);
        Oval(hip, "Muslo", 0, -0.137f, 0, 0.205f, 0.37f, 0.21f, dark);
        knee = Joint(hip, "Rodilla", 0, -0.293f, 0);
        Oval(knee, "Bota alta", 0, -0.149f, 0, 0.156f, 0.35f, 0.178f, dark);
        Oval(knee, "Tira reflectante", 0, -0.11f, -0.076f, 0.084f, 0.139f, 0.04f, pink);
        Oval(knee, "Calzado", 0, -0.344f, 0.05f, 0.184f, 0.142f, 0.30f, dark);
        Oval(knee, "Suela", 0, -0.381f, 0.052f, 0.181f, 0.066f, 0.29f, pink);
        return hip;
    }

    private Transform BuildArm(string label, float x, Material skin, Material pink)
    {
        Transform shoulder = Joint(avatar, label, x, 0.19f, 0);
        Oval(shoulder, "Manga", 0, -0.083f, 0, 0.18f, 0.33f, 0.18f, dark);
        Transform elbow = Joint(shoulder, "Codo", 0, -0.23f, 0);
        elbow.localRotation = Quaternion.Euler(-63f, 0, 0);
        Oval(elbow, "Antebrazo", 0, -0.075f, 0, 0.13f, 0.23f, 0.14f, dark);
        Oval(elbow, "Puño", 0, -0.155f, 0, 0.132f, 0.057f, 0.136f, pink);
        Oval(elbow, "Mano", 0, -0.215f, 0, 0.125f, 0.138f, 0.13f, skin);
        return shoulder;
    }

    private static Transform Joint(Transform parent, string label, float x, float y, float z)
    {
        Transform joint = new GameObject(label).transform;
        joint.SetParent(parent, false);
        joint.localPosition = new Vector3(x, y, z);
        return joint;
    }

    private static Transform Oval(Transform parent, string label, float x, float y, float z,
        float width, float height, float depth, Material material)
    {
        return Part(parent, label, x, y, z, width, height, depth, material, PrimitiveType.Sphere);
    }


    private static Transform Part(Transform parent, string label, float x, float y, float z,
        float width, float height, float depth, Material material,
        PrimitiveType shape = PrimitiveType.Cube, bool solid = false)
    {
        GameObject part = GameObject.CreatePrimitive(shape);
        part.name = label;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = new Vector3(x, y, z);
        part.transform.localScale = new Vector3(width, height, depth);
        part.GetComponent<Renderer>().sharedMaterial = material;
        if (!solid)
        {
            Collider collider = part.GetComponent<Collider>();
            collider.enabled = false;
            Destroy(collider);
        }

        return part.transform;
    }

    public void PlayPickup() => audioSource.PlayOneShot(pickup, 0.36f);
    public void PlayCrash() => audioSource.PlayOneShot(crash, 0.65f);
    public void PlayPowerUp() => audioSource.PlayOneShot(powerUpSound, .55f);
    public void PlayShieldHit() => audioSource.PlayOneShot(shieldHitSound, .6f);

    private static AudioClip Tone(string title, float duration, float start, float end)
    {
        const int frequency = 22050;
        float[] samples = new float[Mathf.RoundToInt(duration * frequency)];
        float phase = 0;
        for (int i = 0; i < samples.Length; i++)
        {
            float t = (float)i / samples.Length;
            phase += 2f * Mathf.PI * Mathf.Lerp(start, end, t) / frequency;
            samples[i] = Mathf.Sin(phase) * Mathf.Min(1f, t * 32f) * (1f - t) * (1f - t);
        }

        AudioClip clip = AudioClip.Create(title, samples.Length, 1, frequency, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private void OnDestroy()
    {
        if (pickup != null)
            Destroy(pickup);
        if (crash != null)
            Destroy(crash);
        if (powerUpSound != null)
            Destroy(powerUpSound);
        if (shieldHitSound != null)
            Destroy(shieldHitSound);
    }
}
