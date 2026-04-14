using BepInEx.Logging;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using HutongGames.PlayMaker.Ecosystem.Utils;
using Silksong.AssetHelper.ManagedAssets;
using Silksong.FsmUtil;
using System.Collections;
using System.Linq;
using UnityEngine;

namespace Lace2AnimeVer;
internal class LaceKnightBehaviour : MonoBehaviour
{
    ManualLogSource l = BepInEx.Logging.Logger.CreateLogSource("ComponentLogger");
    private PlayMakerFSM _control = null!;
    private GameObject? _cut = null!;
    private ManagedAsset<GameObject> _slashBlade;


    private void Awake()
    {
        _slashBlade = ManagedAsset<GameObject>.FromNonSceneAsset(
        assetName: "Assets/Prefabs/Hornet Bosses/lace_wild_slash_blade.prefab",
        bundleName: "localpoolprefabs_assets_areasong");

        StartCoroutine(SaveControl());
    }
    public IEnumerator SavedSlashPrefab()
    {
        yield return _slashBlade.Load();
        GameObject go = _slashBlade.InstantiateAsset();
        go.SetActive(false);
        var i = Instantiate(go);
        i.name = "lace_wild_slash_V";
        i.transform.position = new Vector3(60, 60, 0);
        i.SetActive(true);

    }

    /// <summary>
    /// Store the Lace 2 Control FSM for later use.
    /// </summary>
    private IEnumerator SaveControl()
    {
        _control = gameObject.LocateMyFSM("Control");
        yield return StartCoroutine(SavedSlashPrefab());
        
        ModifyPhase1();
    }

    private void ModifyPhase1()
    {
        gameObject.GetComponent<HealthManager>().initHp = 1000;
        gameObject.GetComponent<HealthManager>().hp = 1000;
        _control.GetIntVariable("P2 HP").Value = 770;
        _control.GetIntVariable("P3 HP").Value = 430;



        PoolSetup();
        AddPoses();
        ClipManager();
        AddBombSlash();
        AirRapidFlurry();
        AddCircleSlam();
        AddFollowupToDive();
        AddP3Intro();
        AddMethodsToFsm();       
    }

    private void PoolSetup()
    {
        var c = gameObject.GetComponent<PersonalObjectPool>();
        var prefab = c.startupPool[0].prefab;
        StartupPool circlePool = new StartupPool
        {
            size = 3,
            prefab = prefab
        };
        c.startupPool.Add(circlePool);
    }


    private void AddPoses()
    {
        FsmState Lean = new FsmState(_control.fsm);
        Lean.name = "Pose Lean New";
        Lean.Actions = new FsmStateAction[]
        {
            _control.GetStateAction("Pose Lean", 1),
            new SetVelocityByScale
            {
            gameObject = new FsmOwnerDefault { ownerOption = OwnerDefaultOption.UseOwner },
            speed = 0,
            ySpeed = 0,
            everyFrame = true
            },
            new Tk2dPlayAnimationWithEvents
            {
                gameObject = new FsmOwnerDefault{ownerOption = OwnerDefaultOption.UseOwner},
                clipName = "Pose Lean",
                animationCompleteEvent = FsmEvent.GetFsmEvent("FINISHED")
            },
            new Wait{time = 0.22f, finishEvent = FsmEvent.GetFsmEvent("FINISHED")}
        };
        _control.AddState(Lean);
        Lean.AddTransition("FINISHED", "Idle");
    }


    private void AddBombSlash()
    {
        FsmUtil.ChangeTransition(_control, "Charge Recover", "FINISHED", "B Slash HopAntic");
    }



    
    private void AirRapidFlurry()
    {
        var telInState = FsmUtil.GetState(_control, "Counter TeleIn");
        FloatMultiply telAppearX = (FloatMultiply)telInState.Actions[2];
        SetPosition telAppearY = (SetPosition)telInState.Actions[5];
        telAppearY.y = 108.65f;
        telAppearX.multiplyBy = 13f;

        var CounterAng = new FsmFloat { name = "Angle At Counter", value = 0 };
        _control.FsmVariables.floatVariables = _control.FsmVariables.floatVariables.Append(CounterAng).ToArray();
        var ChaseAng = new FsmFloat { name = "Chase Angle", value = 0 };
        _control.FsmVariables.floatVariables = _control.FsmVariables.floatVariables.Append(ChaseAng).ToArray();

        if (FsmUtil.GetBoolVariable(_control, "P2 Shift").value == true)
        {
            telAppearX.multiplyBy = 1.75f;

            FsmUtil.AddAction(FsmUtil.GetState(_control, "RapidSlash Air"), new GetAngleToTarget2D
            {
                gameObject = new FsmOwnerDefault { ownerOption = OwnerDefaultOption.UseOwner },
                target = HeroController.instance.gameObject,
                offsetX = 0,
                offsetY = 0,
                storeAngle = CounterAng,
                everyFrame = false
            });
            FsmUtil.AddAction(FsmUtil.GetState(_control, "RapidSlash Air"), new GetAngleToTarget2D
            {
                gameObject = new FsmOwnerDefault { ownerOption = OwnerDefaultOption.UseOwner },
                target = HeroController.instance.gameObject,
                offsetX = 0,
                offsetY = 0,
                storeAngle = ChaseAng,
                everyFrame = true
            });
            FsmUtil.AddAction(FsmUtil.GetState(_control, "RapidSlash Air"), new RotateTo
            {
                gameObject = new FsmOwnerDefault { ownerOption = OwnerDefaultOption.UseOwner },
                targetAngle = ChaseAng,
                speed = 10,
            });

        }

    }
   

    private void ClipManager()
    {
        tk2dSpriteAnimator animator = gameObject.GetComponent<tk2dSpriteAnimator>();

        var bombClip = animator.library.GetClipByName("Bomb Slash");
        var anticClip = animator.library.GetClipByName("Bomb Slash Antic");
            //indexes 2-6 of Bomb Slash are wrong by default (bizarre mix of sleeping sprites, pose swish sprites, and dash effects).
            bombClip.frames[2] = bombClip.frames[0];
            bombClip.frames[3] = anticClip.frames[6];
            bombClip.frames[4] = anticClip.frames[5];
            bombClip.frames[5] = anticClip.frames[6];
            bombClip.frames[6] = bombClip.frames[1];

            //Create new Fall state for smoother animation post Bomb Slash
            FsmState BombFall = new FsmState(_control.fsm);
            BombFall.Name = "B Slash Fall";
            _control.AddState(BombFall);

            var normFActions = _control.GetState("Fall").Actions;
            BombFall.Actions = new FsmStateAction[]
            {
            normFActions[1], normFActions[2], normFActions[3], normFActions[4],
            new Tk2dPlayAnimation {
                gameObject = new FsmOwnerDefault{ ownerOption = OwnerDefaultOption.UseOwner },
                animLibName = "",
                clipName = "Multihit AirEnd"
            }
            };

            _control.ChangeTransition("B Slash End", "FINISHED", "B Slash Fall");
            _control.AddTransition("B Slash Fall", "LAND", "Land");

            //Fix for freezing during bomb slash. (Or at least, it might be):
            Wait wait = new Wait
            {
                time = 0.015f,
                finishEvent = FsmEvent.GetFsmEvent("FINISHED")
            };
            _control.AddAction("B Slash 1", wait);
            _control.AddAction("B Slash 2", wait);
            _control.AddAction("B Slash 2 Wall", wait);
            _control.AddAction("B Slash 3", wait);

            return;
    }

    /// <summary>
    /// Also contains much of the vertical slash/web pull code due to organizational error.
    /// </summary>
    private void AddMethodsToFsm()
    {
        var FIN = FsmEvent.GetFsmEvent("FINISHED");

        //Vertical Cut Start:

        FsmState VCut = new FsmState(_control.fsm);
        VCut.Name = "Vertical Cut";
        FsmUtil.AddState(_control, VCut);
        Tk2dWatchAnimationEvents Flourish = new Tk2dWatchAnimationEvents
        {
            gameObject = new FsmOwnerDefault { ownerOption = OwnerDefaultOption.UseOwner },
            animationCompleteEvent = FIN
        };
        VCut.Actions = new FsmStateAction[] 
        {
            new PullWebSlash(_cut, _control),
            FsmUtil.GetState(_control, "ComboSlash 6").Actions[9],
            Flourish
        };



        FsmState VPull = new FsmState(_control.fsm);
        VPull.Name = "Vertical Cut Antic";
        FsmUtil.AddState(_control, VPull);
        Tk2dPlayAnimationWithEvents Pull = new Tk2dPlayAnimationWithEvents
        {
            gameObject = new FsmOwnerDefault { ownerOption = OwnerDefaultOption.UseOwner },
            clipName = "Engarde",
            animationCompleteEvent = FIN,
        };
        VPull.Actions = new FsmStateAction[] { Pull, new Wait { time = 0.465f, finishEvent = FIN } };

        FsmUtil.AddTransition(VPull, "FINISHED", "Vertical Cut");
        FsmUtil.AddTransition(VCut, "FINISHED", "Distance Check");
        
        var VCutTracker = new FsmInt { name = "Vertical Cut Tracker", value = 0 };
        _control.FsmVariables.IntVariables = _control.FsmVariables.IntVariables.Append(VCutTracker).ToArray();

        var VCutMissed = new FsmInt { name = "Vertical Cut Missed", value = 0 };
        _control.FsmVariables.IntVariables = _control.FsmVariables.IntVariables.Append(VCutMissed).ToArray();

        SendRandomEventV3 RandomSend = (SendRandomEventV3)FsmUtil.GetState(_control, "Far").Actions[7];
        RandomSend.events = RandomSend.events.Append<FsmEvent>(FIN).ToArray();
        RandomSend.weights = RandomSend.weights.Append<FsmFloat>(0.6f).ToArray();
        RandomSend.trackingInts = RandomSend.trackingInts.Append<FsmInt>(VCutTracker).ToArray();
        RandomSend.eventMax = RandomSend.eventMax.Append<FsmInt>(1).ToArray();
        RandomSend.trackingIntsMissed = RandomSend.trackingIntsMissed.Append<FsmInt>(VCutMissed).ToArray();
        RandomSend.missedMax = RandomSend.missedMax.Append<FsmInt>(5).ToArray();

        FsmUtil.AddTransition(FsmUtil.GetState(_control, "Far"), "FINISHED", "Vertical Cut Antic");
        //VERTICAL CUT END
        

        //Spray on combo:
        FsmUtil.AddAction(_control, "ComboSlash 6", new SprayCuts(_control));

        //Cuts on air counter
        FsmUtil.AddAction(_control, "RapidSlash Air", new FlurryAir(_control, 4));

        //Cuts on ground counter
        FsmUtil.AddAction(_control, "RapidSlash Loop", new FlurryGround(_control, 4));

        //P2/P3 RK Wheel Slash attack:
        _control.AddAction("P2 Shift 1", new DoModCompMethod(gameObject, 2));

        //Lattice attack:
        _control.AddAction("Quick Slash 1", new LatticeSlash(_control, 1));

        //Fix CS & Roar momentum:
        _control.AddAction("CrossSlash Antic", new SetVelocityByScale
        {
            gameObject = new FsmOwnerDefault { ownerOption = OwnerDefaultOption.UseOwner },
            speed = 0,
            ySpeed = 0,
            everyFrame = false
        });
        _control.AddAction("Slash Slam", new SetVelocityByScale
        {
            gameObject = new FsmOwnerDefault { ownerOption = OwnerDefaultOption.UseOwner },
            speed = 0,
            ySpeed = 0,
            everyFrame = false
        });
        _control.AddAction("P2 Shift 1", new SetVelocityByScale
        {
            gameObject = new FsmOwnerDefault { ownerOption = OwnerDefaultOption.UseOwner },
            speed = 0,
            ySpeed = 0,
            everyFrame = false
        }); 
        _control.AddAction("P3 RoarAntic", new SetVelocityByScale
        {
            gameObject = new FsmOwnerDefault { ownerOption = OwnerDefaultOption.UseOwner },
            speed = 0,
            ySpeed = 0,
            everyFrame = false
        });

    }



    private void AddCircleSlam()
    {
        FsmOwnerDefault owner = new FsmOwnerDefault { ownerOption = OwnerDefaultOption.UseOwner };
        FsmEvent fin = FsmEvent.GetFsmEvent("FINISHED");
        GameObject circlePrefab = gameObject.GetComponent<PersonalObjectPool>().startupPool[0].prefab;
        FsmFloat Dist = _control.AddFloatVariable("Hero Distance X");


        FsmState SlamCheck = new FsmState(_control.fsm);
        SlamCheck.Name = "Jump Slam Check";
        _control.AddState(SlamCheck);
        SlamCheck.Actions = new FsmStateAction[]
        {
            new BoolTest
            {
                boolVariable = _control.GetBoolVariable("Did P2 Shift"),
                isFalse = fin,

            },
            new GetXDistance
            {
                gameObject = owner,
                target = HeroController.instance.gameObject,
                storeResult = Dist,
                everyFrame = false,

            },
            new FloatCompare
            {
                float1 = Dist,
                float2 = 3.5f,
                tolerance = 0,
                equal = FsmEvent.GetFsmEvent("J SLASH"),
                lessThan = FsmEvent.GetFsmEvent("J SLASH"),
                greaterThan = fin,
                everyFrame = false
            }
        };


        FsmState SlamSwish = new FsmState(_control.fsm);
        SlamSwish.Name = "Jump Slam Swish";
        _control.AddState(SlamSwish);
        SlamSwish.Actions = new FsmStateAction[] {
            
            
            new SetVelocityByScale
            {
                gameObject = owner,
                speed = -1.4f,
                ySpeed = 4,
                everyFrame = false
            },
            _control.GetStateAction("Downstab Antic", 0),
            _control.GetStateAction("Downstab Antic", 3),
            _control.GetStateAction("ComboSlash 1", 4),
            new Tk2dPlayAnimationWithEvents
            {
                gameObject = owner,
                clipName = "Downstab Followup",
                animationCompleteEvent = fin
            },
            new CircleSpawn(circlePrefab, gameObject, 1),
        };

        FsmState SlamDownAntic = new FsmState(_control.fsm);
        SlamDownAntic.Name = "Jump Slam Down Antic";
        _control.AddState(SlamDownAntic);
        SlamDownAntic.Actions = new FsmStateAction[] {
            
            new SetVelocityByScale
            {
                gameObject = owner,
                speed = 0,
                ySpeed = 0,
                everyFrame = false
            },
            new Tk2dPlayAnimationWithEvents
            {
                gameObject = owner,
                clipName = "Downstab End",
                animationCompleteEvent = fin
            }
        };

        SendEventByName a = (SendEventByName)_control.GetStateAction("Slash Slam", 15);
        var t = a.eventTarget;
        FsmState SlamPrep = new FsmState(_control.fsm);
        SlamPrep.Name = "Jump Slam Prep";
        _control.AddState(SlamPrep);
        SlamPrep.Actions = new FsmStateAction[] {
            new SetRecoilSpeed
            {
                target = owner,
                newRecoilSpeed = 0f
            },
            new SendEventByName
            {
                eventTarget = t,
                sendEvent = "STUN CONTROL STOP",
                delay = 0,
                everyFrame = false
            },
            new Wait {time = 0.075f, finishEvent = fin}
        };


        FsmFloat YSelf = _control.AddFloatVariable("Self Y");
        FsmState SlamDown = new FsmState(_control.fsm);
        SlamDown.Name = "Jump Slam Down";
        _control.AddState(SlamDown);
        SlamDown.Actions = new FsmStateAction[]
        {
            _control.GetStateAction("CrossSlash", 7),
            new SetVelocity2d
            {
                gameObject = owner,
                vector = new Vector2(0,-85),
                x = 0,
                y = -85,
                everyFrame = false
            },
            new GetPosition2D
            {
                gameObject = owner,
                y = YSelf,
                space = Space.World,
                everyFrame = true,
                vector = new Vector2(0,0),
                x = 0
            },
            new FloatCompare
            {
                float1 = YSelf,
                float2 = 100.5775f,
                tolerance = 0,
                lessThan = fin,
                equal = fin,
                everyFrame = true
            }
        };
        
        FsmState SlamLand = new FsmState(_control.fsm);
        SlamLand.Name = "Jump Slam Land";
        _control.AddState(SlamLand); //Land effects and reset recoil
        SlamLand.Actions = new FsmStateAction[]
        {
            new SetRecoilSpeed
            {
                target = owner,
                newRecoilSpeed = 15f
            },
            _control.GetStateAction("Slash Slam", 3),
            _control.GetStateAction("Slash Slam", 4),
            _control.GetStateAction("Slash Slam", 9),
            _control.GetStateAction("Slash Slam", 14),
            _control.GetStateAction("Slash Slam", 15),
            _control.GetStateAction("Bounce Back", 1)
        };


        _control.ChangeTransition("Force L?", "FINISHED", "Jump Slam Check");
        _control.AddTransition("Jump Slam Check", "FINISHED", "Downstab Antic");
        _control.AddTransition("Jump Slam Check", "J SLASH", "Jump Slam Swish");

        _control.AddTransition("Jump Slam Swish", "FINISHED", "Jump Slam Down Antic");
        _control.AddTransition("Jump Slam Down Antic", "FINISHED", "Jump Slam Prep");
        _control.AddTransition("Jump Slam Prep", "FINISHED", "Jump Slam Down");
        _control.AddTransition("Jump Slam Down", "FINISHED", "Jump Slam Land");
        _control.AddTransition("Jump Slam Land", "FINISHED", "Pose");

    }



    private void AddFollowupToDive()
    {
        FsmOwnerDefault owner = new FsmOwnerDefault { ownerOption = OwnerDefaultOption.UseOwner };
        
        FsmState FollowCheck = new FsmState(_control.fsm);
        FollowCheck.Name = "Dive Follow?";
        _control.AddState(FollowCheck);
        FollowCheck.Actions = new FsmStateAction[]
        {
            new CheckFacingTarget
            {
                facingObject = owner,
                target = HeroController.instance.gameObject,
                spriteFacesRight = true,
                everyFrame = false,
                facingEvent = FsmEvent.GetFsmEvent("COMBO"),
                notFacingEvent = FsmEvent.GetFsmEvent("NEXT"),
                facingBool = false,
                notFacingBool = false
            },
            
        };

        FsmState ShortSwing = new FsmState(_control.fsm);
        ShortSwing.Name = "Dive Follow Short";
        _control.AddState(ShortSwing);
        ShortSwing.Actions = new FsmStateAction[]
        {
            new DecelerateXY
            {
                gameObject = owner,
                decelerationX = 0.875f,
                decelerationY = 0.94f,
                brakeOnExit = false
            },
            new Tk2dPlayAnimationWithEvents
            {
                gameObject = owner,
                clipName = "Quick Slash",
                animationCompleteEvent = FsmEvent.GetFsmEvent("FINISHED")
            },
            _control.GetStateAction("ComboSlash 2", 0), _control.GetStateAction("ComboSlash 2", 4)

        };

        FsmState Main = new FsmState(_control.fsm);
        Main.Name = "Dive Follow Long";
        _control.AddState(Main);
        Main.Actions = new FsmStateAction[]
        {
            new Tk2dPlayAnimationWithEvents
            {
                gameObject = owner,
                clipName = "Combo Strike 1",
                animationCompleteEvent = FsmEvent.GetFsmEvent("FINISHED")
            },
            new SetVelocityByScale
            {
                gameObject = owner,
                speed = 34.25f,
                ySpeed = 0,
                everyFrame = false
            },
            new DecelerateXY
            {
                gameObject = owner,
                decelerationX = 0.925f,
                decelerationY = 0f,
                brakeOnExit = true
            },
            _control.GetStateAction("ComboSlash 2", 0),
            _control.GetStateAction("ComboSlash 2", 1),
            _control.GetStateAction("ComboSlash 2", 4),
            _control.GetStateAction("ComboSlash 2", 6),
            _control.GetStateAction("J Slash Antic", 4),
            _control.GetStateAction("Charge", 8)
        };
        

        _control.InsertAction("Downstab Land",
            new BoolTest
            {
                boolVariable = _control.GetBoolVariable("Did P2 Shift"),
                isTrue = FsmEvent.GetFsmEvent("COMBO"),
                everyFrame = false
            }, 5);


        //State to play landing anim if follow up is not chosen. This is necessary for phases 2 & 3.
        FsmState Cancel = new FsmState(_control.fsm);
        Cancel.Name = "Dive Follow Cancel";
        _control.AddState(Cancel);
        Cancel.Actions = new FsmStateAction[]
        {
            new Tk2dPlayAnimationWithEvents
            {
                gameObject = owner,
                clipName = "Downstab End",
                animationCompleteEvent = FsmEvent.GetFsmEvent("FINISHED")
            },
            new SetVelocityByScale
            {
                gameObject = new FsmOwnerDefault { ownerOption = OwnerDefaultOption.UseOwner },
                speed = 0,
                ySpeed = 0,
                everyFrame = false
            },
        };

        _control.AddTransition("Downstab Land", "COMBO", "Dive Follow?");
        _control.AddTransition("Dive Follow?", "NEXT", "Dive Follow Cancel");
        _control.AddTransition("Dive Follow Cancel", "FINISHED", "Will Counter?");
        _control.AddTransition("Dive Follow?", "COMBO", "Dive Follow Short");
        _control.AddTransition("Dive Follow Short", "FINISHED", "Dive Follow Long");
        _control.AddTransition("Dive Follow Long", "FINISHED", "Pose Lean New");
    }

    public void AddRKSlash()
    {
        AddP3Thrust();

        FsmState RKAntic = new FsmState(_control.fsm);
        RKAntic.name = "RK Slash Antic";
        RKAntic.Actions = new FsmStateAction[]
        {
            new Tk2dPlayAnimationWithEvents
            {
                gameObject = new FsmOwnerDefault{ ownerOption = OwnerDefaultOption.UseOwner },
                clipName = "Jump Antic",
                animationCompleteEvent = FsmEvent.GetFsmEvent("NEXT")

            },
            _control.GetStateAction("Pose Lean", 2),
            _control.GetStateAction("J Slash Antic", 4),

        };

        FsmState RK2 = new FsmState(_control.fsm);
        RK2.name = "RK Slash Lines";
        RK2.Actions = new FsmStateAction[]
        {
            _control.GetStateAction("B Slash Hop 2", 2),
            new WheelSlash(_control),
            new Wait {time = 0.65f, finishEvent = FsmEvent.GetFsmEvent("NEXT")}
        };

        FsmState RKGo = new FsmState(_control.fsm);
        RKGo.name = "RK Slash Attack";
        RKGo.Actions = new FsmStateAction[]
        {
            new Tk2dPlayAnimationWithEvents
            {
                gameObject = new FsmOwnerDefault{ownerOption = OwnerDefaultOption.UseOwner },
                clipName = "Combo Slash Q",
                animationCompleteEvent = FsmEvent.GetFsmEvent("NEXT")
            },
            _control.GetStateAction("ComboSlash 2", 4),
            _control.GetStateAction("ComboSlash 2", 6),

        };


        _control.AddState(RKAntic);
        _control.AddState(RK2);
        _control.AddState(RKGo);
        RKAntic.AddTransition("NEXT", "RK Slash Lines");
        RK2.AddTransition("NEXT", "RK Slash Attack");
        RKGo.AddTransition("NEXT", "Distance Check");


        //Add to fsm long range attacks
        SendRandomEventV3 RandomSend = (SendRandomEventV3)FsmUtil.GetState(_control, "Far").Actions[7];

        var WSlashTracker = new FsmInt { name = "Wheel Slash Tracker", value = 0 };
        _control.FsmVariables.IntVariables = _control.FsmVariables.IntVariables.Append(WSlashTracker).ToArray();
        var WSlashMissed = new FsmInt { name = "Wheel Slash Missed", value = 0 };
        _control.FsmVariables.IntVariables = _control.FsmVariables.IntVariables.Append(WSlashMissed).ToArray();
        RandomSend.events = RandomSend.events.Append<FsmEvent>(FsmEvent.GetFsmEvent("FAR")).ToArray();
        RandomSend.weights = RandomSend.weights.Append<FsmFloat>(0.5f).ToArray();
        RandomSend.trackingInts = RandomSend.trackingInts.Append<FsmInt>(WSlashTracker).ToArray();
        RandomSend.eventMax = RandomSend.eventMax.Append<FsmInt>(1).ToArray();
        RandomSend.trackingIntsMissed = RandomSend.trackingIntsMissed.Append<FsmInt>(WSlashMissed).ToArray();
        RandomSend.missedMax = RandomSend.missedMax.Append<FsmInt>(4).ToArray();

        FsmUtil.AddTransition(FsmUtil.GetState(_control, "Far"), "FAR", "RK Slash Antic");
    }

    public void AddP3Thrust()
    {
        FsmFloat angle = _control.AddFloatVariable("Angle To Hero");
        FsmFloat dist = _control.AddFloatVariable("Thrust Distance Hero");

        FsmState turn = new FsmState(_control.fsm);
        turn.name = "Thrust Turn";
        turn.Actions = new FsmStateAction[]
        {
            new Tk2dPlayAnimationWithEvents
            {
                gameObject= new FsmOwnerDefault{ ownerOption = OwnerDefaultOption.UseOwner },
                clipName = "Charge Crossup",
                animationCompleteEvent = FsmEvent.GetFsmEvent("FINISHED")
            }, _control.GetStateAction("B Slash Hop 2", 2),
        };

        FsmState fly = new FsmState(_control.fsm);
        fly.name = "Thrust Fly";
        fly.Actions = new FsmStateAction[]
        {
            new Tk2dPlayAnimation
            {
                gameObject= new FsmOwnerDefault{ ownerOption = OwnerDefaultOption.UseOwner },
                animLibName = "",
                clipName = "Tele Out",
            }, _control.GetStateAction("B Slash Hop 2", 2), _control.GetStateAction("Pose Lean", 2),
          _control.GetStateAction("Counter TeleOut", 6), _control.GetStateAction("Crossup Antic", 4),
          new SetVelocityByScale
          {
              gameObject = new FsmOwnerDefault{ownerOption = OwnerDefaultOption.UseOwner},
              speed = 6.2554f,
              ySpeed = 0.7654f,
              everyFrame = true
          },
          new Wait
          {
              time = 0.45f,
              finishEvent = FsmEvent.GetFsmEvent("FINISHED")
          }
        };

        FsmState telIn = new FsmState(_control.fsm);
        telIn.name = "Thrust Fly End";
        telIn.Actions = new FsmStateAction[]{ new LatticeSlash(_control, 3), };

        _control.AddState(telIn);
        _control.AddState(fly);
        _control.AddState(turn);
        _control.ChangeTransition("Charge Recover", "FINISHED", "Thrust Turn");
        turn.AddTransition("FINISHED", "Thrust Fly");
        fly.AddTransition("FINISHED", "Thrust Fly End");
        telIn.AddTransition("FINISHED", "Tele In");

    }

    private void AddP3Intro()
    {
        _control.AddAction("P3 RoarAntic", _control.GetStateAction("CrossSlash Antic", 5));

        FsmState antic = _control.AddState("P3 Focus Antic");
        antic.Actions = new FsmStateAction[]
        {
            new Tk2dPlayAnimationWithEvents
            {
                gameObject = new FsmOwnerDefault{ ownerOption = OwnerDefaultOption.UseOwner },
                clipName = "P2 Shift",
                animationCompleteEvent = FsmEvent.GetFsmEvent("FINISHED")
            },
            _control.GetStateAction("B Slash Hop 2", 2), _control.GetStateAction("Pose Lean", 2),
        };

        FsmState focus = _control.AddState("P3 Focus");
        focus.Actions = new FsmStateAction[]
        {
            new P3Cut(),
            _control.GetStateAction("Death Pose", 4),
            new SetInvincible
            {
                target = new FsmOwnerDefault{ ownerOption = OwnerDefaultOption.UseOwner },
                Invincible = true,
                InvincibleFromDirection = 0,
                resetOnStateExit = true
            },
            new Tk2dPlayAnimation
            {
                gameObject = new FsmOwnerDefault{ ownerOption = OwnerDefaultOption.UseOwner },
                animLibName = "",
                clipName = "Laugh"
            },
            new Wait{time = 4.457f, finishEvent = FsmEvent.GetFsmEvent("FINISHED")}
        };

        _control.ChangeTransition("P3 Roar", "FINISHED", "P3 Focus Antic");
        _control.AddTransition("P3 Focus Antic", "FINISHED", "P3 Focus");
        _control.AddTransition("P3 Focus", "FINISHED", "P3 Restore Recoil");
    }
}