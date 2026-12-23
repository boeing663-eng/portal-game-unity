using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class XboxFinale : MonoBehaviour {

    [Header("GLaDOS Dangling Sway")]
    public Transform player;
    public float swaySpeed = 1.3f;
    public float swayAngle = 5f;
    public float bobHeight = 0.25f;

    [Header("Stage 1: Shoot to Weaken Port")]
    public int hitsRequired = 5;
    private int currentHits = 0;
    private bool portUnlocked = false;

    [Header("Stage 2: Bottom HDD Virus Upload")]
    public Transform hddSnapPoint;
    public AudioClip alarmClip;
    [Range(0f, 1f)]
    public float alarmVolume = 0.45f;
    public Light roomPointLight;

    [Header("Scene Transition")]
    public string mainMenuSceneName = "mainmenu";
    public static bool showThankYouUI = false;

    private Vector3 startPos;
    private Quaternion startRot;
    private bool isDying = false;
    private string statusText = "";

    private AudioSource alarmSource;
    private AudioSource beepSource;
    private float beepFreq = 800f;
    private float beepPhase = 0f;
    private bool playBeep = false;

    private ParticleSystem smokeParticles;
    private ParticleSystem fireParticles;

    void Start () {
        startPos = transform.position;
        startRot = transform.rotation;

        if (player == null) {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
        if (roomPointLight == null) {
            roomPointLight = FindObjectOfType<Light>();
        }

        alarmSource = gameObject.AddComponent<AudioSource>();
        alarmSource.clip = alarmClip;
        alarmSource.loop = true;
        alarmSource.spatialBlend = 0f;
        alarmSource.volume = alarmVolume;

        beepSource = gameObject.AddComponent<AudioSource>();
        beepSource.clip = AudioClip.Create("BeepTone", 48000, 1, 48000, false);
        beepSource.loop = true;
        beepSource.spatialBlend = 0f;
        beepSource.Play();

        CreateSmokeAndFire();
    }
    void Update () {
        float bob = Mathf.Sin(Time.time * swaySpeed) * bobHeight;
        float tiltX = Mathf.Sin(Time.time * (swaySpeed * 0.8f)) * swayAngle;
        float tiltZ = Mathf.Cos(Time.time * swaySpeed) * swayAngle;

        Vector3 shake = isDying ? Random.insideUnitSphere * 0.35f : Vector3.zero;
        transform.position = startPos + Vector3.up * bob + shake;

        if (player != null) {
            Vector3 lookDir = player.position - transform.position;
            lookDir.y = 0f;
            if (lookDir != Vector3.zero) {
                Quaternion facePlayer = Quaternion.LookRotation(lookDir) * Quaternion.Euler(tiltX, 0f, tiltZ);
                transform.rotation = Quaternion.Slerp(transform.rotation, facePlayer, Time.deltaTime * 2f);
            }
        } else {
            transform.rotation = startRot * Quaternion.Euler(tiltX, 0f, tiltZ);
        }

        if (isDying && roomPointLight != null) {
            float flash = Mathf.PingPong(Time.time * 6f, 1f);
            roomPointLight.color = Color.Lerp(new Color(0.25f, 0f, 0f), new Color(1f, 0.08f, 0.08f), flash);
            roomPointLight.intensity = Mathf.Lerp(1.2f, 3.5f, flash);
        }
    }

    public void TakeDamage () {
        if (isDying || portUnlocked) return;
        currentHits++;
        StartCoroutine(QuickBeep(450f, 0.08f));

        if (currentHits == 1 && !smokeParticles.isPlaying) {
            smokeParticles.Play();
        }
        if (currentHits >= hitsRequired) {
            portUnlocked = true;
            statusText = "BOTTOM HDD PORT EXPOSED! ATTACH VIRUS HDD!";
            StartCoroutine(ClearStatusAfter(4f));
        } else {
            statusText = "ARMOR DAMAGED (" + currentHits + "/" + hitsRequired + ")";
            StartCoroutine(ClearStatusAfter(1.5f));
        }
    }

    void OnCollisionEnter (Collision collision) {
        if (collision.collider.CompareTag("VirusHDD")) {
            TryAttachHDD(collision.gameObject);
        }
    }

    void OnTriggerEnter (Collider other) {
        if (other.CompareTag("VirusHDD")) {
            TryAttachHDD(other.gameObject);
        }
    }
    public void TryAttachHDD (GameObject hddObj) {
        if (isDying) return;
        if (!portUnlocked) {
            statusText = "HDD PORT LOCKED! SHOOT XBOX 360 FIRST (" + currentHits + "/" + hitsRequired + ")";
            StartCoroutine(QuickBeep(220f, 0.15f));
            StartCoroutine(ClearStatusAfter(2.5f));
            return;
        }

        Rigidbody rb = hddObj.GetComponent<Rigidbody>();
        if (rb != null) { rb.isKinematic = true; rb.velocity = Vector3.zero; }
        Collider col = hddObj.GetComponent<Collider>();
        if (col != null) col.enabled = false;

        hddObj.transform.parent = transform;
        hddObj.transform.localPosition = (hddSnapPoint != null) ? transform.InverseTransformPoint(hddSnapPoint.position) : new Vector3(0f, -1.2f, 0f);
        hddObj.transform.localRotation = Quaternion.identity;

        StartCoroutine(VirusAndMeltdownSequence());
    }

    IEnumerator VirusAndMeltdownSequence () {
        isDying = true;
        string[] messages = {
            "HDD CONNECTED... READING VIRUS.EXE",
            "DISABLING FIREWALL & SECURITY PROTOCOLS...",
            "SECURITY LOCKED OUT! INJECTING VIRUS...",
            "CRITICAL ERROR: SYSTEM OVERLOAD!"
        };

        for (int i = 0; i < messages.Length; i++) {
            statusText = messages[i];
            for (int b = 0; b < 3; b++) {
                beepFreq = Random.Range(550f, 1150f);
                playBeep = true;
                yield return new WaitForSeconds(0.12f);
                playBeep = false;
                yield return new WaitForSeconds(0.1f);
            }
        }

        fireParticles.Play();
        if (alarmClip != null) { alarmSource.volume = alarmVolume; alarmSource.Play(); }

        float timer = 0f, nextPop = 0f;
        while (timer < 5.0f) {
            timer += Time.deltaTime;
            if (timer >= nextPop) {
                SpawnSmallExplosion(transform.position + Random.insideUnitSphere * 1.5f);
                nextPop = timer + Random.Range(0.3f, 0.6f);
            }
            yield return null;
        }

        SpawnSmallExplosion(transform.position);
        foreach (Renderer r in GetComponentsInChildren<Renderer>()) r.enabled = false;
        alarmSource.Stop();
        statusText = "";

        yield return new WaitForSeconds(1.5f);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        showThankYouUI = true;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    IEnumerator QuickBeep (float freq, float duration) {
        beepFreq = freq; playBeep = true;
        yield return new WaitForSeconds(duration);
        playBeep = false;
    }

    IEnumerator ClearStatusAfter (float delay) {
        yield return new WaitForSeconds(delay);
        if (!isDying) statusText = "";
    }

    void OnAudioFilterRead (float[] data, int channels) {
        if (!playBeep) return;
        float increment = beepFreq * 2f * Mathf.PI / 48000f;
        for (int i = 0; i < data.Length; i += channels) {
            beepPhase += increment;
            float sample = Mathf.Sin(beepPhase) * 0.02f;
            for (int c = 0; c < channels; c++) data[i + c] = sample;
        }
    }

    void OnGUI () {
        if (!string.IsNullOrEmpty(statusText)) {
            GUIStyle style = new GUIStyle(GUI.skin.box);
            style.fontSize = 18;
            style.normal.textColor = Color.red;
            GUI.Box(new Rect(Screen.width / 2 - 240, 40, 480, 40), statusText, style);
        }
    }

    void SpawnSmallExplosion (Vector3 pos) {
        GameObject burst = new GameObject("MiniExplosion");
        burst.transform.position = pos;
        ParticleSystem ps = burst.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startColor = new Color(1f, 0.5f, 0f);
        main.startSize = 0.8f; main.startSpeed = 6f; main.startLifetime = 0.4f;
        main.duration = 0.2f; main.loop = false;
        burst.GetComponent<ParticleSystemRenderer>().material = new Material(Shader.Find("Particles/Standard Unlit"));
        ps.Play();
        Destroy(burst, 1f);
    }

    void CreateSmokeAndFire () {
        GameObject smokeObj = new GameObject("XboxSmoke");
        smokeObj.transform.parent = transform;
        smokeObj.transform.localPosition = Vector3.zero;
        smokeParticles = smokeObj.AddComponent<ParticleSystem>();
        var sMain = smokeParticles.main;
        sMain.startColor = new Color(0.2f, 0.2f, 0.2f, 0.8f);
        sMain.startSize = 1.5f; sMain.startSpeed = 2f; sMain.gravityModifier = -0.3f;
        smokeObj.GetComponent<ParticleSystemRenderer>().material = new Material(Shader.Find("Particles/Standard Unlit"));
        smokeParticles.Stop();

        GameObject fireObj = new GameObject("XboxFire");
        fireObj.transform.parent = transform;
        fireObj.transform.localPosition = Vector3.zero;
        fireParticles = fireObj.AddComponent<ParticleSystem>();
        var fMain = fireParticles.main;
        fMain.startColor = new Color(1f, 0.35f, 0f, 0.9f);
        fMain.startSize = 1.2f; fMain.startSpeed = 3f; fMain.gravityModifier = -0.5f;
        fireObj.GetComponent<ParticleSystemRenderer>().material = new Material(Shader.Find("Particles/Standard Unlit"));
        fireParticles.Stop();
    }
}
