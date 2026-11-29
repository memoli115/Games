using Photon.Pun;
using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class DieManager : MonoBehaviour
{
    private GameObject DIE1PREFAB;
    private GameObject DIE2PREFAB;
    private GameObject DIE1OBJ;
    private GameObject DIE2OBJ;
    private Rigidbody rbDIE1;
    private Rigidbody rbDIE2;
    public int DIE1;
    public int DIE2;
    public int CoupleDieCount;
    public static DieManager Instance;
    private Coroutine dieCoroutine;
    private PhotonView pv;
    public bool dieIsRolling;
    private float rollingTime;

    public TMP_InputField if_d1;
    public TMP_InputField if_d2;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        pv = GetComponent<PhotonView>();
        DIE1PREFAB = Resources.Load<GameObject>("Prefabs/Dices/DICE1");
        DIE2PREFAB = Resources.Load<GameObject>("Prefabs/Dices/DICE2");
        DIE1OBJ = Instantiate(DIE1PREFAB);
        DIE2OBJ = Instantiate(DIE2PREFAB);
        DIE1OBJ.SetActive(false);
        DIE2OBJ.SetActive(false);
        rbDIE1 = DIE1OBJ.GetComponent<Rigidbody>();
        rbDIE2 = DIE2OBJ.GetComponent<Rigidbody>();

    }

    public void DieAndAction(Action action)
    {
        UIManager.Instance.btnPlayDie.interactable = false;
        if (dieCoroutine != null) StopCoroutine(dieCoroutine);
        dieCoroutine = StartCoroutine(PlayDieRoutine(action));
    }
    public void YourTurnPlayDie()
    {
        UIManager.Instance.btnPlayDie.interactable = false;
        AccessUtility.TurnedOnPlayer.Position.PlacedPlane.TurnOnAction();
    }
    private IEnumerator PlayDieRoutine(Action action)
    {
        rollingTime = 0;
        dieIsRolling = true;
        DIE1 = 0;
        DIE1OBJ.transform.position = new Vector3(-6f, Random.Range(35, 50), 0);
        DIE1OBJ.transform.rotation = Random.rotation;
        DIE1OBJ.SetActive(true);


        DIE2 = 0;
        DIE2OBJ.transform.position = new Vector3(6f, Random.Range(35, 50), 0);
        DIE2OBJ.transform.rotation = Random.rotation;
        DIE2OBJ.SetActive(true);


        var e1 = DIE1OBJ.transform.rotation.eulerAngles;
        var e2 = DIE2OBJ.transform.rotation.eulerAngles;

        if (CheckAngle(e1.x) || CheckAngle(e1.y) || CheckAngle(e1.z) || CheckAngle(e2.x) || CheckAngle(e2.y) || CheckAngle(e2.z))
        {
            dieIsRolling = false;
            rollingTime = 0;
            DieAndAction(action);
            yield break;
        }

        pv.RPC(nameof(SendDieMovement), RpcTarget.Others, DIE1OBJ.transform.position, DIE1OBJ.transform.rotation,
            DIE2OBJ.transform.position, DIE2OBJ.transform.rotation);

        yield return StartCoroutine(SetDieValue1());
        yield return StartCoroutine(SetDieValue2());

        //DIE1 = int.Parse(if_d1.text);
        //DIE2 = int.Parse(if_d2.text);

        dieIsRolling = false;
        rollingTime = 0;
        action.Invoke();

        bool CheckAngle(float angle) => new[] { 45f, 135f, 225f, 315f }.Any(a => Mathf.Abs(Mathf.DeltaAngle(angle, a)) < 2f);
    }
    void Update()
    {
        // Artık Update içinde tehlikeli 10 saniye kontrolüne gerek kalmadı!
        if (dieIsRolling && UIManager.Instance != null && UIManager.Instance.btnPlayDie != null)
        {
            //UIManager.Instance.btnPlayDie.interactable = false;
        }
    }

    // 1. ZAR İÇİN SİGORTALI BEKLEME:
    private IEnumerator SetDieValue1()
    {
        float stableTimer = 0f;
        int lastValue = 0;

        while (true)
        {

            if (DIE1 == 0)
            {
                stableTimer = 0f;
                yield return null;
                continue;
            }

            if (DIE1 != lastValue)
            {
                lastValue = DIE1;
                stableTimer = 0f;
            }

            stableTimer += Time.deltaTime;

            // Zar yarım saniye boyunca sabit durduysa tamamdır
            if (stableTimer >= 0.5f)
                break;

            yield return null;
        }
    }

    // 2. ZAR İÇİN SİGORTALI BEKLEME:
    private IEnumerator SetDieValue2()
    {
        float stableTimer = 0f;
        int lastValue = 0;

        while (true)
        {
            if (DIE2 == 0)
            {
                stableTimer = 0f;
                yield return null;
                continue;
            }

            if (DIE2 != lastValue)
            {
                lastValue = DIE2;
                stableTimer = 0f;
            }

            stableTimer += Time.deltaTime;

            if (stableTimer >= 0.5f)
                break;

            yield return null;
        }
    }

    [PunRPC]
    public void SendDieMovement(Vector3 pos1, Quaternion rot1, Vector3 pos2, Quaternion rot2)
    {
        StartCoroutine(PlayDieRoutineRPC(pos1, rot1, pos2, rot2));
    }

    public IEnumerator PlayDieRoutineRPC(Vector3 pos1, Quaternion rot1, Vector3 pos2, Quaternion rot2)
    {
        rollingTime = 0;
        dieIsRolling = true;
        DIE1 = 0;
        DIE1OBJ.transform.position = pos1;
        DIE1OBJ.transform.rotation = rot1;
        DIE1OBJ.SetActive(true);

        DIE2 = 0;
        DIE2OBJ.transform.position = pos2;
        DIE2OBJ.transform.rotation = rot2;
        DIE2OBJ.SetActive(true);

        yield return StartCoroutine(SetDieValue1());
        yield return StartCoroutine(SetDieValue2());
        dieIsRolling = false;
        rollingTime = 0;
    }

}
