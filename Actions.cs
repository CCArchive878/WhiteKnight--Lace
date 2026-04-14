using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using Silksong.FsmUtil;
using System.Collections;
using UnityEngine;

namespace Lace2AnimeVer;
public class PullWebSlash : FsmStateAction
{
    private GameObject cutpref;
    private PlayMakerFSM control;

    public PullWebSlash(GameObject SlashPrefab, PlayMakerFSM lace)
    {
        cutpref = SlashPrefab;
        control = lace;
    }

    public override void OnEnter()
    {
        DoPullWebSlash();
        Finish();
    }

    private void DoPullWebSlash()
    {
        float intOffset = -8.64f;
        bool P3 = FsmUtil.GetBoolVariable(control, "Did P3 Shift").value == true;
        if (P3) { StartCoroutine(P3Webs()); return; }

        if (P3 == false) { intOffset = -12.945f; }
        float P3laceS = owner.gameObject.transform.localScale.x;

        for (int totalCuts = 8; totalCuts >= 0; totalCuts--)
        {
            var c = owner.gameObject.GetComponent<PersonalObjectPool>();
            cutpref = c.startupPool[3].prefab;
            var s = UnityEngine.Object.Instantiate(cutpref);
            s.transform.position = owner.gameObject.transform.position + new Vector3(intOffset, 0, 0);
            int tS = UnityEngine.Random.Range(0, 2);
            if (tS == 0)
            {
                s.transform.localScale = new Vector3(-1, 4); //Pooling system seemed to mess with the randomlyflipscale component so this is the next best thing
            }
            else
            {
                s.transform.localScale = new Vector3(1, 4);
            }
            s.GetComponent<AutoRecycleSelf>().enabled = true;
            s.GetComponent<Animator>().enabled = true;
            s.GetComponent<CameraControlAnimationEvents>().enabled = true;
            if (P3 == false)
            {
                s.GetComponent<RandomlyFlipScale>().enabled = true;
                intOffset += 4.45f;
            }
            else
            {
                s.GetComponent<RandomlyFlipScale>().enabled = false;
                s.transform.localScale = new Vector3(P3laceS, 4);
                intOffset += 2.75f;

            }
        }
    }

    private IEnumerator P3Webs()
    {
        float P3laceS = owner.gameObject.transform.localScale.x;
        float intOffset = 0;
        float[] xPositions = new float[19];
        for (int i = 0; i < xPositions.Length; i++)
        {
            if (P3laceS == -1)
            {
                xPositions[i] = 32.3673f + intOffset;
            }
            else
            {
                xPositions[i] = 77.7543f - intOffset;
            }
            intOffset += 3f;
        }

        for (int totalCuts = 18; totalCuts >= 0; totalCuts--)
        {
            var c = owner.gameObject.GetComponent<PersonalObjectPool>();
            cutpref = c.startupPool[3].prefab;
            var s = ObjectPool.Spawn(cutpref);
            s.transform.position = new Vector3(xPositions[totalCuts], 100.6244f);
            
            s.GetComponent<AutoRecycleSelf>().enabled = true;
            s.GetComponent<Animator>().speed = 0.7f;
            s.GetComponent<Animator>().enabled = true;
            s.GetComponent<CameraControlAnimationEvents>().enabled = true;
            s.GetComponent<RandomlyFlipScale>().enabled = false;

            s.transform.localScale = new Vector3(P3laceS, 4);

            yield return new WaitForSeconds(0.365f);
        }
    }
}


public class SprayCuts : FsmStateAction
{
    private PlayMakerFSM control;

    public SprayCuts(PlayMakerFSM lace)
    {
        control = lace;
    }

    public override void OnEnter()
    {
        DoSprayCuts();
    }

    private void DoSprayCuts()
    {
        bool P3 = FsmUtil.GetBoolVariable(control, "Did P3 Shift").value == true;
        bool P2 = FsmUtil.GetBoolVariable(control, "Did P2 Shift").value == true;

        int comboSlashCount = 3;
        if (P2 == true) { comboSlashCount = 7; }
        if (P3 == true) { comboSlashCount = 11; }

        float offset = UnityEngine.Random.Range(-20, 20);
        float s2 = UnityEngine.Random.Range(1, 3);
        float s3 = UnityEngine.Random.Range(1.45f, 1.85f);


        if (P3 == false) { offset = -12.945f; }
        for (int totalCuts = comboSlashCount; totalCuts >= 0; totalCuts--)
        {
            var c = control.gameObject.GetComponent<PersonalObjectPool>();
            var _cut = c.startupPool[3].prefab;
            var s = UnityEngine.Object.Instantiate(_cut);

            if (control.gameObject.transform.localScale.x < 0)
            {
                s.transform.rotation = Quaternion.Euler(0, 0, 342 + offset);
                s.transform.position = control.gameObject.transform.position + new Vector3(-1, 0, 0);
            }
            else
            {
                s.transform.rotation = Quaternion.Euler(0, 0, 90 + offset);
                s.transform.position = control.gameObject.transform.position + new Vector3(1, 0, 0);
            }
            s.transform.localScale = new Vector3(1, 1, 1);
            if (P2 == true) { s.transform.localScale = new Vector3(1 + s2, 1, 1); }
            if (P3 == true) { s.transform.localScale = new Vector3(1 + s3, 1, 1); }


            s.GetComponent<AutoRecycleSelf>().enabled = true;
            s.GetComponent<Animator>().enabled = true;
            s.GetComponent<CameraControlAnimationEvents>().enabled = true;
            if (P3 == false)
            {
                s.GetComponent<RandomlyFlipScale>().enabled = true;
                offset = UnityEngine.Random.Range(-20, 20);
            }
            else
            {
                s.GetComponent<RandomlyFlipScale>().enabled = false;
                offset = UnityEngine.Random.Range(-20, 20);
            }
        }
    }
}

public class FlurryAir : FsmStateAction
{
    private PlayMakerFSM control;
    private int numSlashes;
    public FlurryAir(PlayMakerFSM lace, int slashes)
    {
        control = lace;
        numSlashes = slashes;
    }

    public override void OnEnter()
    {
        StartCoroutine(DoFlurryAir());

    }

    public override void OnExit()
    {
        Finish();
    }

    private IEnumerator DoFlurryAir()
    {
        float laceScale = control.gameObject.transform.localScale.x;
        var spawnSpot = control.transform.GetChild(4).transform.position;
        float downshift = 4.6861f;
        for (int cutsRemaining = numSlashes; cutsRemaining > 0; cutsRemaining--)
        {
            var c = control.gameObject.GetComponent<PersonalObjectPool>();
            var cut = c.startupPool[3].prefab;
            var pref = UnityEngine.Object.Instantiate(cut);
            pref.transform.position = spawnSpot;
          

            pref.transform.SetScale2D(new Vector2(1.4f*laceScale, 1.25f));
            pref.transform.SetPositionY(pref.transform.position.y - 2);
            pref.transform.SetPositionZ(0.006f);
            pref.transform.transform.Translate(new Vector3(8.9562f * laceScale, -1 * downshift));

            pref.GetComponent<Animator>().speed = 1.35f;

            downshift += 0.65f;
            
            yield return new Wait { time = 0.065f };

        }
    }

}


public class FlurryGround : FsmStateAction
{
    private PlayMakerFSM control;
    private int numSlashes;
    public FlurryGround(PlayMakerFSM lace, int slashes)
    {
        control = lace;
        numSlashes = slashes;
    }

    public override void OnEnter()
    {
        StartCoroutine(DoFlurry());

    }

    public override void OnExit()
    {
        Finish();
    }

    private IEnumerator DoFlurry()
    {
        float laceScale = control.gameObject.transform.localScale.x;
        var spawnSpot = control.transform.GetChild(4).transform.position;
        float[] zAngs = [27f, 20f, 30f, 33f];
        float[] zAngPosScale = [56f, 49f, 54.75f, 60f];
        int ind = 0;
        for (int cutsRemaining = numSlashes; cutsRemaining > 0; cutsRemaining--)
        {
            var c = control.gameObject.GetComponent<PersonalObjectPool>();
            var cut = c.startupPool[3].prefab;
            var pref = UnityEngine.Object.Instantiate(cut);
            pref.transform.position = spawnSpot;

            pref.transform.SetScale2D(new Vector2(1.75f * laceScale, -2f));
            pref.transform.SetPositionZ(0.006f);
            pref.transform.SetPositionX(pref.transform.position.x + 10.2f * laceScale);
            pref.transform.SetPositionY(pref.transform.position.y + 2.4f);
            if (laceScale == 1)
            {
                pref.transform.SetScale2D(new Vector2(-1.75f, -2f));
                pref.transform.SetRotationZ(zAngPosScale[ind]);
            }
            else { pref.transform.SetRotationZ(zAngs[ind]); }
            ind++;
            pref.GetComponent<Animator>().speed = 1.45f;

            yield return new Wait { time = 0.35f };

        }
    }

}

public class CircleSpawn : FsmStateAction
{
    public GameObject prefab;
    public GameObject lace;
    public int choice;

    public CircleSpawn(GameObject circlePrefab, GameObject LaceBoss, int behaviourChoice)
    {
        prefab = circlePrefab;
        lace = LaceBoss;
        choice = behaviourChoice;
    }

    public override void OnEnter()
    {
        if (choice == 1)
        {
            DoDescending();
        }
        Finish();
    }

    private void DoDescending()
    {
        var pool = lace.GetComponent<PersonalObjectPool>().startupPool[8];
        float xOffset = 2f;
        float yPos = lace.transform.position.y - 1f;
        float laceScale = lace.transform.GetScaleX();
        for (int i = 0; i < 3; i++)
        {
            ObjectPool.Spawn(pool.prefab, null, new Vector3(lace.transform.GetPositionX() + xOffset * laceScale, yPos), Quaternion.identity);
            xOffset += 3;
            yPos -= 3;
        }
    }
}

public class WheelSlash : FsmStateAction
{
    private PlayMakerFSM pM;
    public WheelSlash(PlayMakerFSM control)
    {
        pM = control;
    }

    public override void OnEnter()
    {
        var v = GameObject.Find("Lace Boss2 New").LocateMyFSM("Control").GetBoolVariable("Did P2 Shift").value;
        var t = GameObject.Find("Lace Boss2 New").LocateMyFSM("Control").GetBoolVariable("Did P3 Shift").value;
        float[] a;
        float[] x;
        float[] y;
        float[] s;

        if (t) //if in P3
        {
            a = [90.7f, 225f, 270f, 145, 90f];
            x = [0.6f, -1.55f, 0f, 0f, 0f];
            y = [2.5f, 2f, 3f, 1.9f, -50f];
            s = [-2f, -2, 2f, -2f, 2f];
        }
        else if (v) //if in P2
        {
            a = [90.7f, 225f, 270f, 145, 90f];
            x = [0.6f, -1.55f, 0f, 0f, 0f];
            y = [2.5f, 2f, 3f, 1.9f, -50f];
            s = [-2f, -2, 2f, -2f, 2f];
        }
        else //if in P1
        {
            a = [90.7f, 225f, 270f, 145, 90f];
            x = [0f, 0f, 0f, 0f, 0f];
            y = [0f, 0f, 0f, 0f, 0f];
            s = [-1f, -1, 1f, -1f, 1f];
        }
        if (t) { StartCoroutine(ExtraWheels()); }

        DoWheelSlash(a, x, y, s);
        if (t) { StartCoroutine(ExtraWheels()); }
        Finish();
    }

    private void DoWheelSlash(float[] angles, float[] xOffsets, float[] yOffsets, float[] xScales)
    {
        var pref = GameObject.Find("Lace Boss2 New").GetComponent<PersonalObjectPool>().startupPool[3].prefab;
        

        var hornet = HeroController.instance.gameObject.transform;
        for (int i = 0; i < 5; i++)
        {
            var sp = ObjectPool.Spawn(pref, null, new Vector3(hornet.GetPositionX(), hornet.GetPositionY() + yOffsets[i]));
            sp.GetComponent<Animator>().speed = 0.9f;
            sp.transform.SetScaleX(xScales[i]);
            sp.transform.SetScaleY(Mathf.Abs(xScales[i]));
            sp.transform.SetScaleZ(Mathf.Abs(xScales[i]));
            sp.transform.SetRotationZ(angles[i]);
            sp.transform.SetPositionX(sp.transform.position.x + xOffsets[i]);
            sp.transform.SetPositionZ(-0.77f);
        }
    }

    private IEnumerator ExtraWheels()
    {
        yield return new WaitForSeconds(0.5f);
        var pref = GameObject.Find("Lace Boss2 New").GetComponent<PersonalObjectPool>().startupPool[3].prefab;
        float[] a = [90.7f, 225f, 270f, 145, 90f];
        float[] x = [0.6f, -1.55f, 0f, 0f, 0f];
        float[] y = [2.5f, 2f, 3f, 1.9f, -50f];
        float[] s = [-2f, -2, 2f, -2f, 2f];
        float[] mults = [-1, 1];
        float mult = mults[UnityEngine.Random.Range(0, 2)];
        var hornet = HeroController.instance.gameObject.transform;
        for (int n = 0; n < 2; n++)
        {
            float offEXY = UnityEngine.Random.Range(-0.653f, 5.675f);
            float offEX = UnityEngine.Random.Range(2f, 7f) * mult;
            for (int i = 0; i < 5; i++)
            {
                var sp = ObjectPool.Spawn(pref, null, new Vector3(hornet.GetPositionX(), hornet.GetPositionY() + y[i]));
                sp.GetComponent<Animator>().speed = 0.9f;
                sp.transform.SetScaleX(s[i]);
                sp.transform.SetScaleY(Mathf.Abs(s[i]));
                sp.transform.SetScaleZ(Mathf.Abs(s[i]));
                sp.transform.SetRotationZ(a[i]);
                sp.transform.SetPositionX(sp.transform.position.x + x[i]);
                sp.transform.SetPositionZ(-0.77f);
            }
            yield return new WaitForSeconds(0.5f);
            mult *= -1;
        }
    }
}

public class LatticeSlash : FsmStateAction
{
    private PlayMakerFSM pM;
    float scl;
    public LatticeSlash(PlayMakerFSM control, float absValScale)
    {
        pM = control;
        scl = absValScale;
    }
    public override void OnEnter()
    {       
        float[] a = [90.7f, 225f, 270f, 145, 90f];
        float[] s = [-scl, -scl, scl, -scl, scl];
        DoLattice(a, s);
        Finish();
    }

    private void DoLattice(float[] angles, float[] xScales)
    {
        var pref = GameObject.Find("Lace Boss2 New").GetComponent<PersonalObjectPool>().startupPool[3].prefab;
        var hornet = HeroController.instance.gameObject.transform;
        for (int i = 0; i < 5; i++)
        {
            var sp = ObjectPool.Spawn(pref, null, new Vector3(hornet.GetPositionX(), hornet.GetPositionY()));
            sp.GetComponent<Animator>().speed = 1f;
            sp.transform.SetScaleX(xScales[i]);
            sp.transform.SetScaleY(Mathf.Abs(xScales[i]));
            sp.transform.SetScaleZ(Mathf.Abs(xScales[i]));
            sp.transform.SetRotationZ(angles[i]);
            sp.transform.SetPositionZ(-0.77f);

            if(hornet.GetPositionY() < 105 && sp.transform.GetScaleX() > 1)
            {
                sp.transform.SetPositionY(sp.transform.position.y + 4.25f);
            }
        }
    }

}

public class DoModCompMethod : FsmStateAction
{
    private GameObject go;
    private int i;
    public DoModCompMethod(GameObject lace, int phase)
    {
        i = phase;
        go = lace;
    }
    public override void OnEnter()
    {
        if (i == 2)
        {
            go.GetComponent<LaceKnightBehaviour>().AddRKSlash();
        }
        if (i == 3)
        {
            go.GetComponent<LaceKnightBehaviour>().AddP3Thrust();
        }
        Finish();
    }
}

public class P3Cut : FsmStateAction
{

    public P3Cut() { }
    public override void OnEnter()
    {
        StartCoroutine(CutSequence());
        Finish();
    }

    private IEnumerator CutSequence()
    {
        StartCoroutine(LRFast());
        yield return new WaitForSeconds(1.06f);
        StartCoroutine(RLFast());
        yield return new WaitForSeconds(2.1234f);
        CrossCurved();
    }
    private IEnumerator LRFast()
    {
        var pref = GameObject.Find("Lace Boss2 New").GetComponent<PersonalObjectPool>().startupPool[3].prefab;
        float toNext = 0;
        for (int i = 0; i < 10; i++)
        {
            for (int e = 0; e < 3; e++)
            {
                var sp = ObjectPool.Spawn(pref);
                sp.GetComponent<AutoRecycleSelf>().enabled = true;
                sp.GetComponent<Animator>().speed = 1.225f;
                sp.GetComponent<Animator>().enabled = true;
                sp.GetComponent<CameraControlAnimationEvents>().enabled = true;
                sp.GetComponent<RandomlyFlipScale>().enabled = false;

                sp.transform.SetScaleY(4);
                sp.transform.SetScaleX(1);
                sp.transform.position = new Vector3(32.3673f + toNext, 100.6244f);
                toNext += 1.25f;
                yield return new WaitForSeconds(0.1f);
            }
            toNext += 4.785f;
            yield return new WaitForSeconds(0.3456f);
        }
    }
    private IEnumerator RLFast()
    {
        var pref = GameObject.Find("Lace Boss2 New").GetComponent<PersonalObjectPool>().startupPool[3].prefab;
        float toNext = 0;
        for (int i = 0; i < 13; i++)
        {
            for (int e = 0; e < 3; e++)
            {
                var sp = ObjectPool.Spawn(pref);
                sp.GetComponent<AutoRecycleSelf>().enabled = true;
                sp.GetComponent<Animator>().speed = 1.225f;
                sp.GetComponent<Animator>().enabled = true;
                sp.GetComponent<CameraControlAnimationEvents>().enabled = true;
                sp.GetComponent<RandomlyFlipScale>().enabled = false;

                sp.transform.SetScaleY(4);
                sp.transform.SetScaleX(-1);
                sp.transform.position = new Vector3(77.7543f - toNext, 100.6244f);
                toNext += 1.25f;
                yield return new WaitForSeconds(0.1f);
            }
            toNext += 3.785f;
            yield return new WaitForSeconds(0.1912f);
        }
    }

    private void CrossCurved()
    {
        var pref = GameObject.Find("Lace Boss2 New").GetComponent<PersonalObjectPool>().startupPool[3].prefab;
        var a = ObjectPool.Spawn(pref);
        a.transform.localScale = new Vector3(2.5f, 2.5f, 1f);
        a.transform.localPosition = new Vector3(47.7729f, 105.5232f);

        var b = ObjectPool.Spawn(pref);
        b.transform.localScale = new Vector3(-2.5f, 2.5f, 1f);
        b.transform.localPosition = new Vector3(71.3753f, 105.5232f);

        var c = ObjectPool.Spawn(pref);
        c.transform.localScale = new Vector3(-2.5f, 2.5f, 1f);
        c.transform.localPosition = new Vector3(52.7074f, 105.5232f);

        a.GetComponent<AutoRecycleSelf>().enabled = true;
        a.GetComponent<Animator>().speed = 0.7f;
        a.GetComponent<Animator>().enabled = true;
        a.GetComponent<CameraControlAnimationEvents>().enabled = true;
        a.GetComponent<RandomlyFlipScale>().enabled = false;

        b.GetComponent<AutoRecycleSelf>().enabled = true;
        b.GetComponent<Animator>().speed = 0.7f;
        b.GetComponent<Animator>().enabled = true;
        b.GetComponent<CameraControlAnimationEvents>().enabled = true;
        b.GetComponent<RandomlyFlipScale>().enabled = false;
        
        c.GetComponent<AutoRecycleSelf>().enabled = true;
        c.GetComponent<Animator>().speed = 0.7f;
        c.GetComponent<Animator>().enabled = true;
        c.GetComponent<CameraControlAnimationEvents>().enabled = true;
        c.GetComponent<RandomlyFlipScale>().enabled = false;
    }
}