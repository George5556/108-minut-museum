using UnityEngine;

// Plays the legacy disassembly clip when the showcase scene starts.
[RequireComponent(typeof(Animation))]
public class RocketCutawayAutoPlay : MonoBehaviour
{
    public float delay = 0.5f;
    float timer;

    void Start()
    {
        timer = Mathf.Max(0f, delay);
        var anim = GetComponent<Animation>();
        if (anim != null)
        {
            anim.playAutomatically = false;
            anim.wrapMode = WrapMode.ClampForever;
            if (anim.clip != null) anim.clip.wrapMode = WrapMode.ClampForever;
        }
    }

    void Update()
    {
        if (timer < 0f) return;
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        var anim = GetComponent<Animation>();
        if (anim != null && anim.clip != null)
        {
            anim.Play();
            foreach (AnimationState state in anim)
                state.wrapMode = WrapMode.ClampForever;
        }
        enabled = false;
    }
}
