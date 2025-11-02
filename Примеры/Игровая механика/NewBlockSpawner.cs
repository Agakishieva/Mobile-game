using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class NewBlockSpawner : MonoBehaviour, IPunObservable
{
    [SerializeField] Settings settings;
    [SerializeField] NetworkCenter networkCenter;
    [SerializeField] CircleRotation circle;

    [SerializeField] GameObject[] _blocks1;
    [SerializeField] GameObject[] _blocks2;
    [SerializeField] GameObject[] _obs;

    private const float z = 12.6035f;
    private const float x_block1 = -0.65f;
    private const float x_block2 = 0.65f;
    private const float y_blocks = -3.1f;
    private const float y_buffs = -2.85f;

    private int[] syncBlock; // [prefabPos, prefabNumber]
    private int[] syncObs;

    private float blockTime;
    private float obsTime;
    private const float diff = 1f;

    private bool spawnLocked;

    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            stream.SendNext(syncBlock);
            stream.SendNext(syncObs);
        }
        else
        {
            syncBlock = (int[])stream.ReceiveNext();
            if (syncBlock[1] != -1)
            {
                CreateBlock(syncBlock[0], syncBlock[1]);
            }
            syncObs = (int[])stream.ReceiveNext();
            CreateLine(syncObs);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        syncBlock = new[] { -1, -1 };
        syncObs = new[] { -1, -1, -1 };

        if (networkCenter.firstPlayer)
        {
            StartCoroutine(SpawnBlocks());
        }
    }

    private void Update()
    {
        DestroyObjectsIfGameOver(); // TODO: use RoundEnd Event instead of Update
    }

    IEnumerator SpawnBlocks()
    {
        while (true)
        {
            float blockInterval = Random.Range(settings.minTime, settings.maxTime);

            if (NoNeedSpawn())
            {
                yield return new WaitForSeconds(blockInterval);
            }
            else
            {
                int i = Random.Range(0, Mathf.RoundToInt(Time.time / 8));
                int createLeft = Random.Range(0, 2);

                GameObject[] source = createLeft == 0 ? _blocks1 : _blocks2;
                int numblock = Random.Range(0, i > source.Length ? source.Length : i);

                CreateBlock(createLeft, numblock);

                // sync
                syncBlock = new int[] { createLeft, numblock };
                yield return new WaitForSeconds(0.2f);
                DropSync();

                if (settings.MoreLines)
                {
                    int count = Mathf.FloorToInt(blockInterval / 0.8f);
                    int lines = count - 1;
                    yield return new WaitForSeconds(blockInterval / count);

                    for (int j = 0; j < lines; j++)
                    {
                        SpawnBlockLine(blockInterval);

                        // Update block info for bot
                        if (Configs.IsSinglePlay || Configs.IsTutorialRun)
                        {
                            BlockHelper.ReloadBlocks();
                        }

                        yield return new WaitForSeconds(blockInterval / count);
                        DropSync();
                    }
                }
                else
                {
                    yield return new WaitForSeconds(blockInterval / 2);
                    SpawnBlockLine(blockInterval);

                    // Update block info for bot
                    if (Configs.IsSinglePlay || Configs.IsTutorialRun)
                    {
                        BlockHelper.ReloadBlocks();
                    }

                    yield return new WaitForSeconds(blockInterval / 2);
                    DropSync();
                }
            }
        }
    }

    public void CreateBlock(int pos, int numblock) // pos == 0 -> left, pos != 0 -> right
    {
        if (Time.time - blockTime < diff) // to prevent double spawn from net
        {
            return;
        }
        blockTime = Time.time;

        GameObject[] source = pos == 0 ? _blocks1 : _blocks2;

        GameObject block = Instantiate(source[numblock], transform);
        block.transform.position = new Vector3(pos == 0 ? x_block1 : x_block2, y_blocks, z);
        BlockControl control = block.GetComponent<BlockControl>();

        if (numblock >= 4)
        {
            control.SetBlockLines(new int[] { 0, 1, 2 });
        }
        else if (pos == 0)
        {
            control.SetBlockLines(new int[] { 0, 1 });
        }
        else
        {
            control.SetBlockLines(new int[] { 1, 2 });
        }

        block.transform.Rotate(Vector3.right, circle.angle);
    }

    public void CreateObs(int numObs, int line)
    {
        if (numObs != -1)
        {
            if (numObs >= 13 & numObs <= 15)
            {
                if (line == 0)
                {
                    numObs = 14;
                }
                else if (line == 1)
                {
                    numObs = 13;
                }
                else if (line == 2)
                {
                    numObs = 15;
                }
            }

            GameObject obs = Instantiate(_obs[numObs], transform);
            BlockControl control = obs.GetComponent<BlockControl>();
            BuffControl buffControl = obs.GetComponent<BuffControl>();
            float x = Configs.firstLinePos + (line * Configs.lineDistance);
            Vector3 vector = new Vector3(x, y_blocks, z);

            if (numObs < 10)
            {
                vector = new Vector3(x, y_buffs, z);
            }
            else if (numObs >= 10 & numObs < 13)
            {
                // do nothing 
            }

            obs.transform.position = vector;

            if (numObs < 10)
            {
                obs.transform.Rotate(Vector3.right, circle.angle);
            }
            else if (numObs != 0 & numObs >= 10 & numObs <= 12)
            {
                obs.transform.Rotate(Vector3.right, circle.angle);
            }
            else
            {
                obs.transform.Rotate(Vector3.right, -circle.angle);
            }

            if (numObs >= 10 & numObs < 13)
            {
                control.SetBlockType((BlockControl.BlockType.medium));
            }
            else if (numObs >= 13)
            {
                control.SetBlockType((BlockControl.BlockType.low));
            }

            if (control != null)
            {
                control.SetBlockLines(new int[] { line });
            }
            if (buffControl != null)
            {
                buffControl.SetBuffLine(line);
            }
        }
    }

    private void SpawnBlockLine(float blockInterval)
    {
        int[] obs = { -1, -1, -1 };

        int bus = 0;
        int buff = 0;
        for (int linePos = 0; linePos <= 2; linePos++)
        {
            int createObs = Random.Range(0, settings.total);
            if (blockInterval > 3)
            {
                if (createObs <= settings.buffChance)
                {
                    if (buff < 2)
                    {
                        int numObs = Random.Range(0, 10);
                        buff++;
                        if (numObs != 9)
                        {
                            CreateObs(numObs, linePos);
                            obs[linePos] = numObs;
                        }
                    }
                }
                else if (createObs > settings.buffChance & createObs <= settings.buffChance + settings.busChance)
                {
                    if (bus < 2)
                    {
                        int numObs = Random.Range(10, 13);
                        bus++;
                        CreateObs(numObs, linePos);
                        obs[linePos] = numObs;
                    }

                }
                else if (createObs > settings.buffChance + settings.busChance & createObs <= settings.total - settings.freeLineChance)
                {
                    int numObs = Random.Range(13, 16);
                    CreateObs(numObs, linePos);
                    obs[linePos] = numObs;
                }
                else
                {
                    // free line - do nothing
                }
            }

        }

        syncObs = obs;
    }

    private void CreateLine(int[] obs)
    {
        if (Time.time - obsTime < diff) // to prevent double spawn from net
        {
            return;
        }
        obsTime = Time.time;

        if (obs[0] != -1)
        {
            CreateObs(obs[0], 0);
        }
        if (obs[1] != -1)
        {
            CreateObs(obs[1], 1);
        }
        if (obs[2] != -1)
        {
            CreateObs(obs[2], 2);
        }
    }

    private void DropSync()
    {
        syncBlock = new[] { -1, -1 };
        syncObs = new[] { -1, -1, -1 };
    }

    private bool NoNeedSpawn()
    {
        if (spawnLocked)
        {
            return true;
        }
        if (!networkCenter.firstPlayer || !networkCenter.GetGameReady())
        {
            return true;
        }
        if (networkCenter.GetGameOver())
        {
            return true;
        }
        return false;
    }

    private void DestroyObjectsIfGameOver()
    {
        if (!networkCenter.GetGameOver())
        {
            return;
        }


        DestroyObjects();
    }

    public void DestroyObjects()
    {
        string[] tags =
        {
            "Block",
            "Buff1",
            "Buff2",
            "Buff3",
            "Buff4",
            "Buff5",
            "Buff6",
            "Buff7",
            "Buff8",
            "Buff9",
            "Buff10",
        };

        foreach (string tag in tags)
        {
            GameObject[] objects = GameObject.FindGameObjectsWithTag(tag);
            foreach (GameObject obj in objects)
            {
                Destroy(obj);
            }
        }
    }

    public void LockSpawn(bool value)
    {
        spawnLocked = value;
    }
}



