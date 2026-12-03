
using System.Collections;
using UnityEngine;

public class BattleEffects : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private float animationDuration = 0.25f;
    [SerializeField] private float attackDistance = 1.5f;

    [Header("Projectile")]
    [SerializeField] private AttackProjectile projectilePrefab;

    [Header("Audio")]
    [SerializeField] private BattleAudio battleAudio;

    public IEnumerator PlayAttack(
        Fighter attacker,
        Fighter target)
    {
        if (battleAudio != null)
            battleAudio.PlayAttack();

        Transform actor = attacker.transform;

        Vector3 start = actor.position;

        Vector3 direction =
            (target.transform.position - start).normalized;

        Vector3 destination =
            start + direction * attackDistance;

        yield return MoveObject(actor, start, destination);

        SpawnProjectile(attacker, target);

        yield return MoveObject(actor, destination, start);
    }

    private void SpawnProjectile(
        Fighter attacker,
        Fighter target)
    {
        if (projectilePrefab == null)
            return;

        Vector3 direction =
            (target.transform.position
            - attacker.transform.position).normalized;

        Vector3 spawnPosition =
            attacker.transform.position + direction * 0.8f;

        AttackProjectile projectile = Instantiate(
            projectilePrefab,
            spawnPosition,
            Quaternion.identity);

        projectile.Launch(attacker, target);
    }

    public IEnumerator PlayHit(Fighter target)
    {
        if (battleAudio != null)
            battleAudio.PlayHit();

        Renderer targetRenderer =
            target.GetComponentInChildren<Renderer>();

        if (targetRenderer == null)
            yield break;

        Material material = targetRenderer.material;

        Color originalColor = material.color;

        material.color = Color.white;

        yield return new WaitForSeconds(0.15f);

        material.color = originalColor;
    }

    public IEnumerator PlaySupport(Fighter fighter)
    {
        if (battleAudio != null)
            battleAudio.PlaySupport();

        Transform actor = fighter.transform;

        Vector3 originalScale = actor.localScale;

        actor.localScale = originalScale * 1.15f;

        yield return new WaitForSeconds(0.2f);

        actor.localScale = originalScale;
    }

    public void PlayUltimate()
    {
        if (battleAudio != null)
            battleAudio.PlayUltimate();
    }

    public void PlayVictory()
    {
        if (battleAudio != null)
            battleAudio.PlayVictory();
    }

    public void PlayDefeat(Fighter fighter)
    {
        fighter.transform.rotation =
            Quaternion.Euler(0, 0, 90);

        Renderer targetRenderer =
            fighter.GetComponentInChildren<Renderer>();

        if (targetRenderer != null)
        {
            targetRenderer.material.color = Color.gray;
        }
    }

    private IEnumerator MoveObject(
        Transform actor,
        Vector3 start,
        Vector3 end)
    {
        float elapsed = 0f;

        float duration =
            Mathf.Max(0.01f, animationDuration);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            actor.position = Vector3.Lerp(
                start,
                end,
                Mathf.Clamp01(elapsed / duration));

            yield return null;
        }

        actor.position = end;
    }
}