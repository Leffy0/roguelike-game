using UnityEngine;
using System.Collections;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int hp = 5;
    public float invincibleTime = 1f;
    public TextMeshProUGUI hpText;

    private bool isInvincible = false;
    private GameManager gameManager;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        UpdateHpUI();
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible) return;

        hp -= damage;
        UpdateHpUI();

        Debug.Log("플레이어 체력: " + hp);

        if (hp <= 0)
        {
            Debug.Log("플레이어 사망");

            if (gameManager != null)
            {
                gameManager.GameOver();
            }

            gameObject.SetActive(false);
        }
        else
        {
            StartCoroutine(InvincibleCoroutine());
        }
    }

    void UpdateHpUI()
    {
        if (hpText != null)
        {
            hpText.text = "HP: " + hp;
        }
    }

    IEnumerator InvincibleCoroutine()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibleTime);
        isInvincible = false;
    }
}