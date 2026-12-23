using UnityEngine;

public class PistolShoot : MonoBehaviour {

    public float range = 100f;
    private float noiseTimer = 0f;
    private System.Random rand = new System.Random();

    void Update () {
        if (noiseTimer > 0f) {
            noiseTimer -= Time.deltaTime;
        }

        if (Input.GetMouseButtonDown(0)) {
            noiseTimer = 0.12f;

            RaycastHit hit;
            if (Physics.Raycast(transform.position + transform.forward * 0.6f, transform.forward, out hit, range)) {
                Debug.Log("Shot hit: " + hit.collider.name);

                XboxFinale boss = hit.collider.GetComponentInParent<XboxFinale>();
                if (boss != null) {
                    boss.TakeDamage();
                } else {
                    Debug.Log("Hit object does NOT have XboxFinale on it or its parent!");
                }
            } else {
                Debug.Log("Shot missed everything!");
            }
        }
    }

    // Hooks straight into Main Camera's existing AudioListener!
        void OnAudioFilterRead (float[] data, int channels) {
        if (noiseTimer <= 0f) return;
        for (int i = 0; i < data.Length; i += channels) {
            float sample = ((float)rand.NextDouble() * 2f - 1f) * 0.015f;
            for (int c = 0; c < channels; c++) {
                data[i + c] += sample;
            }
        }
    }

    void OnGUI () {
        GUI.Label(new Rect(Screen.width / 2 - 4, Screen.height / 2 - 10, 20, 20), "+");
    }
}
