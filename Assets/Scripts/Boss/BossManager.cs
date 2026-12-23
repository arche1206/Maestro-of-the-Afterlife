using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BossManager : MonoBehaviour
{
    [Header("Patterns")]
    public float patternInterval = 5f;

    [Header("Tiles")]
    public GameObject attackTilePrefab;
    public Transform[] attackPoints;
    public int minAttackTiles = 1;
    public int maxAttackTiles = 3;
    public float tileWarning = 1.5f;

    [Header("Strings")]
    public float stringWarning = 1.2f;
    public float stringBeat = 0.8f;

    [Header("Spotlight")]
    public float spotlightWarning = 2.5f;

    [Header("Arpeggio")]
    public float arpeggioWarning = 1.5f;
    public float arpeggioBeat = 0.3f;

    [Header("Flames")]
    public int flameCount = 3;
    public float flameWarning = 0.6f;

    [Header("Summon")]
    public GameObject[] enemyPrefabs;
    public Transform[] enemySpawnPoints;

    public float minSummonInterval = 15f;
    public float maxSummonInterval = 25f;

    public int minSummonAmount = 2;
    public int maxSummonAmount = 4;

    private Transform player;
    private EnemyRangedAttack rangedAttack;
    private BossAttackTile stringPrefab;
    private GameObject spotlightPrefab;
    private GameObject flameLinePrefab;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;

        // 불꽃은 저절로 쏘지 않고, 패턴 차례가 왔을 때만 쏜다.
        rangedAttack = GetComponent<EnemyRangedAttack>();
        rangedAttack.attackInterval = Mathf.Infinity;

        stringPrefab = Resources.Load<BossAttackTile>("BossString");
        spotlightPrefab = Resources.Load<GameObject>("BossSpotlight");
        flameLinePrefab = Resources.Load<GameObject>("BossFlameLine");

        StartCoroutine(PatternLoop());
        StartCoroutine(SummonPatternLoop());
    }

    // patternInterval마다 다섯 가지 패턴 중 하나를 쓴다.
    IEnumerator PatternLoop()
    {
        int pattern = Random.Range(0, 5);

        while (true)
        {
            yield return new WaitForSeconds(patternInterval);

            // 방금 쓴 패턴을 뺀 나머지 넷 중에서 고른다.
            pattern = (pattern + Random.Range(1, 5)) % 5;

            switch (pattern)
            {
                case 0:
                    TilePattern();
                    break;

                case 1:
                    StartCoroutine(StringPattern());
                    break;

                case 2:
                    SpotlightPattern();
                    break;

                case 3:
                    StartCoroutine(ArpeggioPattern());
                    break;

                case 4:
                    StartCoroutine(FlamePattern());
                    break;
            }
        }
    }

    // 여러 칸이 한꺼번에 터진다.
    void TilePattern()
    {
        List<int> tiles = new List<int>();

        for (int i = 0; i < attackPoints.Length; i++)
            tiles.Add(i);

        // 플레이어가 선 칸이나 바로 옆 칸 하나는 남겨서, 언제나 제시간에 피할 수 있게 한다.
        tiles.Remove(PickTileNearPlayer(0f, 6f));

        int attackCount = Random.Range(minAttackTiles, maxAttackTiles + 1);

        for (int i = 0; i < attackCount && tiles.Count > 0; i++)
        {
            int index = Random.Range(0, tiles.Count);

            SpawnTile(tiles[index], tileWarning);
            tiles.RemoveAt(index);
        }
    }

    // 현 튕기기: 세로줄 여덟 개가 하나 건너 하나씩, 두 번에 나눠 울린다.
    IEnumerator StringPattern()
    {
        int first = Random.Range(0, 2);

        PluckStrings(first, stringWarning);

        yield return new WaitForSeconds(stringWarning);

        PluckStrings(1 - first, stringBeat);
    }

    void PluckStrings(int start, float warningTime)
    {
        Vector3 center = attackPoints[4].position;
        float width = stringPrefab.transform.localScale.x;

        for (int i = start; i < 8; i += 2)
        {
            Vector3 position = center + Vector3.right * (i - 3.5f) * width;

            BossAttackTile bossString = Instantiate(stringPrefab, position, Quaternion.identity);
            bossString.warningTime = warningTime;
        }
    }

    // 조명 아래로: 무대가 어두워지고, 조명이 켜진 한 칸만 안전하다.
    void SpotlightPattern()
    {
        int safe = PickTileNearPlayer(1f, 8f);

        GameObject spotlight = Instantiate(spotlightPrefab, attackPoints[safe].position, Quaternion.identity);
        Destroy(spotlight, spotlightWarning + 0.4f);

        for (int i = 0; i < attackPoints.Length; i++)
        {
            if (i != safe)
                SpawnTile(i, spotlightWarning);
        }
    }

    // 아르페지오: 아홉 칸이 지그재그로 하나씩 이어서 터진다.
    IEnumerator ArpeggioPattern()
    {
        int[] order = { 0, 1, 2, 5, 4, 3, 6, 7, 8 };

        // 왼쪽 위에서 시작하거나, 반대로 오른쪽 아래에서 시작한다.
        bool reverse = Random.Range(0, 2) == 0;

        for (int i = 0; i < order.Length; i++)
        {
            SpawnTile(reverse ? 8 - order[i] : order[i], arpeggioWarning);

            yield return new WaitForSeconds(arpeggioBeat);
        }
    }

    // 부채꼴 불꽃: 날아올 길 세 갈래를 선으로 먼저 보여 준 다음, 그 길로 불꽃을 쏜다.
    IEnumerator FlamePattern()
    {
        for (int i = 0; i < flameCount; i++)
        {
            Vector2 direction = (player.position - transform.position).normalized;

            ShowFlameLine(direction, 0f);
            ShowFlameLine(direction, 15f);
            ShowFlameLine(direction, -15f);

            yield return new WaitForSeconds(flameWarning);

            rangedAttack.Shoot(direction);
        }
    }

    void ShowFlameLine(Vector2 direction, float angle)
    {
        angle += Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        GameObject line = Instantiate(flameLinePrefab, transform.position, Quaternion.Euler(0f, 0f, angle));
        Destroy(line, flameWarning);
    }

    void SpawnTile(int index, float warningTime)
    {
        GameObject tile = Instantiate(attackTilePrefab, attackPoints[index].position, Quaternion.identity);

        tile.GetComponent<BossAttackTile>().warningTime = warningTime;
    }

    // 플레이어가 선 칸에서 거리가 min 이상 max 이하인 칸 중 하나를 고른다. 자기 칸은 거리가 0이다.
    // 멀리 있는 칸은 제시간에 못 가고 화면 밖이라 안 보일 수도 있어서, 안전한 칸은 늘 가까운 데서 고른다.
    int PickTileNearPlayer(float min, float max)
    {
        int current = 0;

        for (int i = 1; i < attackPoints.Length; i++)
        {
            float distance = Vector2.Distance(attackPoints[i].position, player.position);

            if (distance < Vector2.Distance(attackPoints[current].position, player.position))
                current = i;
        }

        List<int> near = new List<int>();

        for (int i = 0; i < attackPoints.Length; i++)
        {
            float distance = Vector2.Distance(attackPoints[i].position, attackPoints[current].position);

            if (distance >= min && distance <= max)
                near.Add(i);
        }

        return near[Random.Range(0, near.Count)];
    }

    IEnumerator SummonPatternLoop()
    {
        while (true)
        {
            float waitTime = Random.Range(minSummonInterval, maxSummonInterval);
            yield return new WaitForSeconds(waitTime);

            SummonEnemies();
        }
    }

    void SummonEnemies()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
            return;

        if (enemySpawnPoints == null || enemySpawnPoints.Length == 0)
            return;

        int summonAmount = Random.Range(
            minSummonAmount,
            maxSummonAmount + 1
        );

        for (int i = 0; i < summonAmount; i++)
        {
            int enemyIndex = Random.Range(0, enemyPrefabs.Length);
            int spawnIndex = Random.Range(0, enemySpawnPoints.Length);

            if (enemyPrefabs[enemyIndex] == null)
                continue;

            Instantiate(
                enemyPrefabs[enemyIndex],
                enemySpawnPoints[spawnIndex].position,
                Quaternion.identity
            );
        }
    }
}
