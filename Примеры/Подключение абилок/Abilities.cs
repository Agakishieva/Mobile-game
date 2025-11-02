using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Abilities : MonoBehaviour
{
    // imports
    [SerializeField] NetworkCenter networkCenter;
    [SerializeField] EffectsManager effectsManager;
    [SerializeField] ScoreManager scoreManager;
    [SerializeField] AudioManagerGameplay audioManager;
    [SerializeField] Settings settings;

    // heroes
    private int _choosenHero;

    public int choosenHero => _choosenHero;

    private PlayerControl myAvatar;
    private PlayerControl enemyAvatar;

    // ultimates info
    public bool ultimateAvailable { get; private set; }
    private bool _ultimateLocked;

    public bool ultimateLocked => _ultimateLocked;

    // abilities info
    private bool _abilitiesLocked = false;
    public bool abilitiesLocked => _abilitiesLocked;

    public int ultCounter { get; private set; }

    [HideInInspector] public UnityEvent myUltimateActivation = new UnityEvent();
    [HideInInspector] public UnityEvent enemyUltimateActivation = new UnityEvent();
    [HideInInspector] public UnityEvent veneraUltActivation = new UnityEvent();
    [HideInInspector] public UnityEvent stickyBombTimerActivation = new UnityEvent();
    [HideInInspector] public UnityEvent myChargingStrikeActivation = new UnityEvent();
    [HideInInspector] public UnityEvent enemyChargingStrikeActivation = new UnityEvent();
    [HideInInspector] public UnityEvent ultimateOnCooldown = new UnityEvent();
    [HideInInspector] public UnityEvent onEnemyAlanUlt = new UnityEvent();
    [HideInInspector] public UnityEvent<bool> onBLinking = new UnityEvent<bool>();
    [HideInInspector] public UnityEvent<bool> onRabidUlt = new UnityEvent<bool>();

    [HideInInspector] public static UnityEvent<PlayerControl> onLizzahUlt = new UnityEvent<PlayerControl>();
    [HideInInspector] public static UnityEvent onCooneyUlt = new UnityEvent();


    // abilities list
    public enum AttackSkills
    {
        none,
        blinking,
        lineAttack,
        chargingStrike,
        stickyBomb,
        harpoon,
        push,
    }

    public enum DefenceSkills
    {
        none,
        bigJump,
        heal,
        shield,
        rocket,
        x2,
        medal,
    }
    public enum Types
    {
        attack,
        support 
    };

    public AttackSkills attack { get; private set; }
    public DefenceSkills defence { get; private set; }

    [HideInInspector] public UnityEvent<Types> skillsUpdated = new UnityEvent<Types>();
    [HideInInspector] public UnityEvent buffPickedUp = new UnityEvent();
    [HideInInspector] public UnityEvent healGetted = new UnityEvent();
    [HideInInspector] public UnityEvent ultLoaded = new UnityEvent();

    private float blinkingTik;
    public bool blinkingActive { get; private set; }

    private bool myLineAttack;
    private bool enemyLineAttack;

    private bool myCharging;
    private bool enemyCharging;

    private bool myStickyBomb;
    private bool enemyStickyBomb;

    private bool myHeal;
    private bool enemyHeal;

    private bool myBigJump;

    private bool myShield;

    private bool myRocket;
    private bool enemyRocket;

    private bool enemyKuzovUlt;
    private int kuzovLine;
    private int kuzovPush;

    private bool enemyVeneraUlt;

    private bool myAlanUlt;
    private bool enemyAlanUlt;

    private bool mySushiUlt;
    private bool enemySushiUlt;

    private bool myRabidUlt;
    private bool enemyRabidUlt;

    private bool myHildaUlt;
    private bool enemyHildaUlt;

    private bool myLizzahUlt;
    private bool enemyLizzahUlt;

    private bool myCooneyUlt;
    private bool enemyCooneyUlt;

    private void Start()
    {
        _choosenHero = CharacterManager.SelectedCharacter();

        networkCenter.roundReadyEvent.AddListener(RoundReadyProcess);
        networkCenter.roundStartedEvent.AddListener(RoundStartProcess);
        networkCenter.roundFinishedEvent.AddListener(LockAbilities);
    }

    private void OnDestroy()
    {
        networkCenter.roundReadyEvent.RemoveAllListeners();
        networkCenter.roundStartedEvent.RemoveAllListeners();
        networkCenter.roundFinishedEvent.RemoveListener(LockAbilities);
    }

    private void Update()
    {
        LookNetworkInfo();

        // TEST RUNS
        if (Input.GetKey("1")) UseLineAttack();
        if (Input.GetKey("2")) UseBlinking();
        if (Input.GetKey("3")) UseChargingStrike();
        if (Input.GetKey("4")) UseStickyBomb();
        if (Input.GetKey("5")) UseHeal();
        if (Input.GetKey("6")) UseBigJump();
        if (Input.GetKey("7")) UseShield();
        if (Input.GetKey("8")) UseX2();
        if (Input.GetKey("9")) UseRocket();
        if (Input.GetKeyDown("0")) UseHarpoon();

        if (Input.GetKey("z")) UseKuzovUlt(false);
        if (Input.GetKey("x")) UseVeneraUlt();
        if (Input.GetKey("c")) UseAlanUlt();
        if (Input.GetKey("v")) UseSushiUlt();
        if (Input.GetKey("b")) UseRabidUlt();
        if (Input.GetKey("n")) UseHildaUlt();
        if (Input.GetKey("m")) UseLizzahUlt();
        if (Input.GetKeyDown(",")) UseCooneyUlt();
        // END TEST RUNS
    }

    private void RoundReadyProcess()
    {
        GetPlayersIfItNeeded();
        SetAbility("AtkNone");
        SetAbility("AtkNone");
    }

    private void RoundStartProcess()
    {
        GetPlayersIfItNeeded();
        SetAbility("AtkNone");
        SetAbility("AtkNone");
        StartCoroutine(UltimateCoodawn());
    }

    // look network info
    private void LookNetworkInfo()
    {
        // Line attack
        int enemyLineAttackNumber = networkCenter.GetLineAttack(false);
        if (enemyLineAttackNumber != -1 && !enemyLineAttack)
        {
            enemyLineAttack = true;
            StartCoroutine(LineAttack(enemyLineAttackNumber, false));
        }

        // Blinking
        if (networkCenter.GetBlinking() && blinkingTik == 0)
        {
            blinkingActive = true;
            blinkingTik = Time.time;
            audioManager.PlayBlinking();
            BlinkingCameraEffect(blinkingActive);
        } else if (networkCenter.GetBlinking() && Time.time - blinkingTik > 0.5f)
        {
            blinkingActive = !blinkingActive;
            blinkingTik = Time.time;
            BlinkingCameraEffect(blinkingActive);
        } else if (!networkCenter.GetBlinking() && blinkingTik != 0)
        {
            blinkingActive = false;
            blinkingTik = 0;
            audioManager.StopBlinking();
            BlinkingCameraEffect(blinkingActive);
        }

        // Charging
        if (!enemyCharging && networkCenter.GetCharging(false))
        {
            enemyCharging = true;
            StartCoroutine(ChargingStrike(false));
        }

        // Sticky bomb
        if (!enemyStickyBomb && networkCenter.GetStickyBomb(false))
        {
            enemyStickyBomb = true;
            StartCoroutine(StickyBomb(false));
        }

        // Heal
        if (!enemyHeal && networkCenter.GetHeal(false))
        {
            enemyHeal = true;
            StartCoroutine(Heal(false));
        }

        // Big jump
        if (myBigJump && !networkCenter.GetBigJump(true))
        {
            myBigJump = false;
        }

        // Shield
        if (myShield && !networkCenter.GetShield(true))
        {
            myShield = false;
        }

        // Rocket
        if (!enemyRocket && networkCenter.GetRocket(false))
        {
            enemyRocket = true;
            StartCoroutine(Rocket(false));
        }

        // Kuzov ultimate
        if (!enemyKuzovUlt && networkCenter.GetKuzovUlt(false))
        {
            enemyKuzovUlt = true;
            enemyUltimateActivation.Invoke();
        } else if (enemyKuzovUlt && !networkCenter.GetKuzovUlt(false))
        {
            enemyKuzovUlt = false;
        }

        if (networkCenter.GetKuzovUlt(true))
        {
            int currentLine = networkCenter.GetLine(true);
            if (kuzovLine != currentLine)
            {
                kuzovPush = currentLine - kuzovLine;
                kuzovLine = currentLine;
            }
        }
        if (networkCenter.GetKuzovUlt(true) && networkCenter.PlayersOnTheOneLine())
        {
            int currentLine = networkCenter.GetLine(true);
            int newEnemyLine;
            if (currentLine == 0 || currentLine == 2)
            {
                newEnemyLine = 1;
            } else if (kuzovPush == 0)
            {
                newEnemyLine = Random.Range(0, 2) == 0 ? 0 : 2;
            } else
            {
                newEnemyLine = currentLine + kuzovPush;
            }

            StartCoroutine(SendPush());
            networkCenter.SendMoveEnemyToLine(newEnemyLine);
        }

        // Venera ultimate
        if (!enemyVeneraUlt && networkCenter.GetVeneraUlt(false))
        {
            enemyVeneraUlt = true;
            enemyUltimateActivation.Invoke();
            veneraUltActivation.Invoke();
        }
        else if (enemyVeneraUlt && !networkCenter.GetVeneraUlt(false))
        {
            enemyVeneraUlt = false;
        }


        // Alan ultimate
        if (!enemyAlanUlt && networkCenter.GetAlanUlt(false))
        {
            enemyAlanUlt = true;
            enemyUltimateActivation.Invoke();
            StartCoroutine(AlanUlt(false));
        }

        // Sushi ultimate
        if (!enemySushiUlt && networkCenter.GetSushiUlt(false))
        {
            enemySushiUlt = true;
            enemyUltimateActivation.Invoke();
            StartCoroutine(SushiUlt(false));
        }

        // Rabid ultimate
        if(!enemyRabidUlt && networkCenter.GetRabidUlt(false))
        {
            enemyUltimateActivation.Invoke();
            enemyRabidUlt = true;
            StartCoroutine(RabidUltCharging(false));
        }

        // Hilda ultimate
        if (!enemyHildaUlt && networkCenter.GetHildaUlt(false))
        {
            enemyUltimateActivation.Invoke();
            enemyHildaUlt = true;
            StartCoroutine(HildaUlt(false));
        }

        // Lizzah ultimate
        if (!enemyLizzahUlt && networkCenter.GetLizzahUlt(false))
        {
            enemyUltimateActivation.Invoke();
            onLizzahUlt.Invoke(enemyAvatar);
            enemyLizzahUlt = true;
            StartCoroutine(LizzahUlt(false));
        }

        // Cooney ultimate
        if (!enemyCooneyUlt && networkCenter.GetCooneyUlt(false))
        {
            enemyUltimateActivation.Invoke();
            onCooneyUlt.Invoke();
            enemyCooneyUlt = true;
            StartCoroutine(CooneyUlt(false));
        }
    }

    //  usage from canvas
    public void UseUltimate(bool tutorial = false)
    {
        float delay = networkCenter.GetHildaUlt(false) ? 0.5f : 0f;

        StartCoroutine(UseUltimateWithDelay(delay, tutorial));
    }

    private IEnumerator UseUltimateWithDelay(float delay, bool tutorial = false)
    {
        yield return new WaitForSeconds(delay);
        ultCounter++;
        VibrationController.WeakVibration();
        StartCoroutine(UltimateCoodawn());
        switch (_choosenHero)
        {
            case (int)HeroesInfo.Names.kuzov:
                UseKuzovUlt(tutorial);
                break;
            case (int)HeroesInfo.Names.venera:
                UseVeneraUlt();
                break;
            case (int)HeroesInfo.Names.alan:
                UseAlanUlt();
                break;
            case (int)HeroesInfo.Names.sushi:
                UseSushiUlt();
                break;
            case (int)HeroesInfo.Names.rabid:
                UseRabidUlt();
                break;
            case (int)HeroesInfo.Names.hilda:
                UseHildaUlt();
                break;
            case (int)HeroesInfo.Names.lizzah:
                UseLizzahUlt();
                break;
            case (int)HeroesInfo.Names.coney:
                UseCooneyUlt();
                break;
            default:
                yield break;
        }
    }

    private IEnumerator UltimateCoodawn()
    {
        yield return new WaitUntil(() => _ultimateLocked == false);
        ultimateAvailable = false;
        ultimateOnCooldown.Invoke();
        yield return new WaitForSeconds(settings.cooldawn);        
        if (!networkCenter.GetGameOver() && !_ultimateLocked)
        {
            EnableUltimate();
        }
    }

    public void UseAttackSkill()
    {
        float delay = networkCenter.GetHildaUlt(false) ? 0.5f : 0f;
        StartCoroutine(UseAttackSkilLWithDelay(delay));
    }

    private IEnumerator UseAttackSkilLWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        VibrationController.WeakVibration();
        switch (attack)
        {
            case AttackSkills.blinking:
                UseBlinking();
                break;
            case AttackSkills.lineAttack:
                UseLineAttack();
                break;
            case AttackSkills.chargingStrike:
                UseChargingStrike();
                break;
            case AttackSkills.stickyBomb:
                UseStickyBomb();
                break;
            case AttackSkills.harpoon:
                UseHarpoon();
                break;
            default:
                yield break;
        }
        SetAbility("AtkNone");
    }

    public void UseDefenceSkill()
    {
        float delay = networkCenter.GetHildaUlt(false) ? 0.5f : 0f;
        StartCoroutine(UseDefenceSkillWithDelay(delay));
    }

    private IEnumerator UseDefenceSkillWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        VibrationController.WeakVibration();
        switch (defence)
        {
            case DefenceSkills.bigJump:
                UseBigJump();
                break;
            case DefenceSkills.heal:
                UseHeal();
                break;
            case DefenceSkills.shield:
                UseShield();
                break;
            case DefenceSkills.rocket:
                UseRocket();
                break;
            case DefenceSkills.x2:
                UseX2();
                break;
            default:
                yield break;
        }
        SetAbility("DefNone");
    }

    // Ultimate abilities
    private void UseKuzovUlt(bool tutorial)
    {
        myUltimateActivation.Invoke();
        kuzovLine = networkCenter.GetLine(true);
        kuzovPush = 0;
        if (!tutorial)
        {
            StartCoroutine(KuzovUlt());
        }
    }

    private void UseVeneraUlt()
    {
        myUltimateActivation.Invoke();
        veneraUltActivation.Invoke();
        StartCoroutine(VeneraUlt());
    }

    private void UseAlanUlt()
    {
        if (myAlanUlt)
        {
            return;
        }
        myUltimateActivation.Invoke();
        myAlanUlt = true;
        networkCenter.SendAlanUlt(true);
        StartCoroutine(AlanUlt(true));
    }

    private void UseSushiUlt()
    {
        if (mySushiUlt)
        {
            return;
        }
        myUltimateActivation.Invoke();
        mySushiUlt = true;
        networkCenter.SendSushiUlt(true);
        StartCoroutine(SushiUlt(true));
    }

    private void UseRabidUlt()
    {
        if (myRabidUlt)
        {
            return;
        }
        networkCenter.SendRabidUlt(true);
        myUltimateActivation.Invoke();
        myRabidUlt = true;
        StartCoroutine(RabidUltCharging(true));
    }

    private void UseHildaUlt()
    {
        if (myHildaUlt)
        {
            return;
        }
        networkCenter.SendHildaUlt(true);
        myUltimateActivation.Invoke();
        myHildaUlt = true;
        StartCoroutine(HildaUlt(true));
    }

    private void UseLizzahUlt()
    {
        if (myLizzahUlt)
        {
            return;
        }
        networkCenter.SendLizzahUlt(true);
        myUltimateActivation.Invoke();
        onLizzahUlt.Invoke(myAvatar);
        myLizzahUlt = true;
        StartCoroutine(LizzahUlt(true));
    }

    private void UseCooneyUlt()
    {
        if (myCooneyUlt)
        {
            return;
        }
        networkCenter.SendCooneyUlt(true);
        myUltimateActivation.Invoke();
        onCooneyUlt.Invoke();
        myCooneyUlt = true;
        StartCoroutine(CooneyUlt(true));
    }

    // Abilities attack
    private void UseBlinking()
    {
        StartCoroutine(Blinking());
    }

    private void UseLineAttack()
    {
        if (myLineAttack)
        {
            return;
        }
        myLineAttack = true;
        int line = networkCenter.GetLine(false);
        networkCenter.SendLineAttack(line);
        StartCoroutine(LineAttack(line, true));
    }

    private void UseChargingStrike()
    {
        if (myCharging)
        {
            return;
        }
        myCharging = true;
        networkCenter.SendCharging(true);
        StartCoroutine(ChargingStrike(true));
    }

    private void UseStickyBomb()
    {
        if (myStickyBomb)
        {
            return;
        }
        myStickyBomb = true;
        networkCenter.SendStickyBomb(true);
        StartCoroutine(StickyBomb(true));
    }

    private void UseHarpoon()
    {
        int currentLine = networkCenter.GetLine(true);
        int enemyCurrentLine = networkCenter.GetLine(false);

        if(networkCenter.PlayersOnTheOneLine() == false)
        {
            StartCoroutine(SendPush());
            StartCoroutine(SendTeleport());
            networkCenter.SendMoveEnemyToLine(currentLine);
            networkCenter.SendLine((byte)enemyCurrentLine);
        }
    }

    private IEnumerator SendTeleport()
    {
        networkCenter.SendTeleport(true);
        yield return new WaitForSeconds(0.1f);
        networkCenter.SendTeleport(false);
    }

    // Abilities defence
    private void UseBigJump()
    {
        if (myBigJump)
        {
            return;
        }
        audioManager.PlayBigJumpActivation();
        myBigJump = true;
        networkCenter.SendBigJump(true);
    }

    private void UseHeal()
    {
        if (myHeal)
        {
            return;
        }
        myHeal = true;
        networkCenter.SendHeal(true);
        StartCoroutine(Heal(true));
    }

    private void UseShield()
    {
        if (myShield)
        {
            return;
        }
        myShield = true;
        networkCenter.SendShield(true);
    }

    private void UseRocket()
    {
        if (myRocket)
        {
            return;
        }
        myRocket = true;
        networkCenter.SendRocket(true);
        StartCoroutine(Rocket(true));
    }

    private void UseX2()
    {
        StartCoroutine(X2());
    }

    public void UseDoubleTapPush()
    {
        int currentLine = networkCenter.GetLine(true);
        int newEnemyLine;
        if (currentLine == 0 || currentLine == 2)
        {
            newEnemyLine = 1;
        }
        else
        {
            int randomLine = Random.Range(0, 100) > 50 ? 1 : -1;
            newEnemyLine = currentLine + randomLine;
        }

        StartCoroutine(SendPush());
        networkCenter.SendMoveEnemyToLine(newEnemyLine);
    }

    private IEnumerator SendPush()
    {
        networkCenter.SendPush(true);
        yield return new WaitForSeconds(0.05f);
        networkCenter.SendPush(false);
    }

    // Ultimates Mechanics
    IEnumerator KuzovUlt()
    {
        networkCenter.SendKuzovUlt(true);
        yield return new WaitForSeconds(settings.kuzovDuration);
        networkCenter.SendKuzovUlt(false);
    }

    IEnumerator VeneraUlt()
    {
        networkCenter.SendVeneraUlt(true);
        yield return new WaitForSeconds(settings.veneraDuration);
        networkCenter.SendVeneraUlt(false);
    }

    IEnumerator AlanUlt(bool myUsage)
    {
        PlayerControl target = myUsage ? enemyAvatar : myAvatar;
        // START EFFECTS
        effectsManager.DroneLaunchEffect();
        if (myUsage == false) onEnemyAlanUlt.Invoke();
        yield return new WaitForSeconds(settings.alanDuration);
        if (target != null)
        {
            effectsManager.ElectricExplosionEffect(target.transform.position.x, target.transform.position.y, target.transform.position.z);
        }

        // GET RESULT
        if (!myUsage)
        {
            SetAbility("AtkNone");
            SetAbility("DefNone");
            if (ultimateAvailable)
                StartCoroutine(UltimateCoodawn());            
        }

        // CLEAN STATUS
        if (myUsage)
        {
            networkCenter.SendAlanUlt(false);
            myAlanUlt = false;
        } else
        {
            enemyAlanUlt = false;
            if (Configs.IsSinglePlay)
            {
                networkCenter.SendAlanUlt(false, true);
            }
        }
    }

    IEnumerator SushiUlt(bool myUsage)
    {
        yield return new WaitForSeconds(settings.sushiDuration);
        if (myUsage)
        {
            mySushiUlt = false;
            networkCenter.SendSushiUlt(false);
        } else
        {
            enemySushiUlt = false;
        }
    }

    private IEnumerator RabidUltCharging(bool myUsage)
    {        
        if (myUsage)
        {
            yield return new WaitForSeconds(settings.rabidCharging + 1.0f);
            onRabidUlt.Invoke(true);
            StartCoroutine(RabidUlt(myUsage));
        }
        else
        {
            yield return new WaitForSeconds(settings.rabidCharging + 1.0f);
            onRabidUlt.Invoke(true);
            StartCoroutine(RabidUlt(myUsage));
        }
    }

    IEnumerator RabidUlt(bool myUsage)
    {
        yield return new WaitForSeconds(settings.rabidDuration);
        if (myUsage)
        {
            myRabidUlt = false;
            onRabidUlt.Invoke(false);
            networkCenter.SendRabidUlt(false);
        }
        else
        {
            enemyRabidUlt = false;
            onRabidUlt.Invoke(false);
        }
    }

    IEnumerator HildaUlt(bool myUsage)
    {
        yield return new WaitForSeconds(settings.hildaDuration);
        if (myUsage)
        {
            myHildaUlt = false;
            networkCenter.SendHildaUlt(false);
        }
        else
        {
            enemyHildaUlt = false;
        }
    }

    IEnumerator LizzahUlt(bool myUsage)
    {
        yield return new WaitForSeconds(settings.lizzahDuration);
        if (myUsage)
        {
            myLizzahUlt = false;
            networkCenter.SendLizzahUlt(false);
        }
        else
        {
            enemyLizzahUlt = false;
        }
    }

    IEnumerator CooneyUlt(bool myUsage)
    {
        yield return new WaitForSeconds(settings.cooneyDuration);
        if (myUsage)
        {
            myCooneyUlt = false;
            networkCenter.SendCooneyUlt(false);
        }
        else
        {
            enemyCooneyUlt = false;
        }
    }

    // Abilities Mechanics
    IEnumerator LineAttack(int line, bool myAttack)
    {
        // START EFFECTS
        effectsManager.TargetLineEffect(networkCenter.firstPlayer, line);
        // yield return new WaitForSeconds(0.1f);
        yield return new WaitForSeconds((float)settings.lineTarget / 1000);
        networkCenter.SendLineAttack(-1);
        if (Configs.IsSinglePlay)
        {
            networkCenter.SendLineAttack(-1, true);
        }

        // GET DAMAGE
        if (myAvatar.line == line)
        {
            myAvatar.GetDamage();
            audioManager.PlayHit();
        }
        if (enemyAvatar != null && enemyAvatar.line == line)
        {
            enemyAvatar.GetDamage();
            audioManager.PlayEnemyHit();
            scoreManager.GetAbilityReward();
        }
        // CLEAN STATUS
        if (myAttack)
        {
            myLineAttack = false;
        } else
        {
            enemyLineAttack = false;
        }
    }

    IEnumerator Blinking()
    {
        if (blinkingTik != 0)
        {
            yield break;
        }
        networkCenter.SendBlinking(true);
        yield return new WaitForSeconds((float)settings.blinking / 1000);
        networkCenter.SendBlinking(false);
    }

    private void BlinkingCameraEffect(bool active)
    {
        onBLinking.Invoke(active);
    }

    IEnumerator ChargingStrike(bool myAttack)
    {
        // START EFFECTS
        if (myAttack)
        {
            myChargingStrikeActivation.Invoke();
        }
        else
        {
            enemyChargingStrikeActivation.Invoke();
        }
        yield return new WaitForSeconds((float)settings.charging / 1000);
        if (myAttack)
        {
            networkCenter.SendCharging(false);
        }
        if (Configs.IsSinglePlay)
        {
            networkCenter.SendCharging(false, true);
        }
        int line = networkCenter.GetLine(myAttack);
        float x = Configs.firstLinePos + (line * Configs.lineDistance);
        // effectsManager.ChargingStrikeEffect(x);
        // GET DAMAGE
        PlayerControl target = myAttack ? enemyAvatar : myAvatar;
        if (target != null && target.line == line)
        {
            target.GetDamage();
            if (myAttack)
            {
                scoreManager.GetAbilityReward();
            }
        }
        // CLEAN STATUS
        if (myAttack)
        {
            myCharging = false;
        }
        else
        {
            enemyCharging = false;
        }
    }

    IEnumerator StickyBomb(bool myAttack)
    {
        if (!myAttack)
        {
            stickyBombTimerActivation.Invoke();
        }
        yield return new WaitForSeconds((float)settings.stickyBomb / 1000);
        if (myAttack)
        {
            networkCenter.SendStickyBomb(false);
        }
        // GET DAMAGE
        PlayerControl target = myAttack ? enemyAvatar : myAvatar;
        PlayerControl sender = myAttack ? myAvatar : enemyAvatar;
        if (target != null)
        {
            audioManager.PlayStickyBombBoom();
            target.GetDamage();
            if (myAttack)
            {
                scoreManager.GetAbilityReward();
            }
            float x = Configs.firstLinePos + (target.line * Configs.lineDistance);
            effectsManager.StickyBombExplotionEffect(x, 0.5f, 0, !myAttack);
            if (sender.line == target.line)
            {
                sender.GetDamage();
                if (!myAttack)
                {
                    scoreManager.GetAffectedEnemyReward(); // should think or discus with GDs
                }
            }
        }
        // CLEAN STATUS
        if (myAttack)
        {
            myStickyBomb = false;
        } else
        {
            enemyStickyBomb = false;
            if (Configs.IsSinglePlay)
            {
                networkCenter.SendStickyBomb(false, true);
            }
        }
    }

    IEnumerator Heal(bool myUsage)
    {
        // START EFFECTS
        PlayerControl target = myUsage ? myAvatar : enemyAvatar;
        // float x = Configs.firstLinePos + (target.line * Configs.lineDistance);
        // effectsManager.HealingEffect(x); // old implementation
        audioManager.PlayHeal();
        target.auras.StartHealAura();

        yield return new WaitForSeconds((float)settings.heal / 1000);
        if (myUsage)
        {
            networkCenter.SendHeal(false);
        }
        // GET EFFECT
        target.GetHeal();
        // CLEAN STATUS
        if(myUsage)
        {
            myHeal = false;
        } else
        {
            enemyHeal = false;
            if (Configs.IsSinglePlay)
            {
                networkCenter.SendHeal(false, true);
            }
        }
    }

    IEnumerator X2()
    {
        networkCenter.SendX2(true);
        yield return new WaitForSeconds((float)settings.x2 / 1000);
        networkCenter.SendX2(false);
    }

    IEnumerator Rocket(bool myUsage)
    {
        // START EFFECTS
        PlayerControl target = myUsage ? myAvatar : enemyAvatar;
        int line = target.line;
        float x = Configs.firstLinePos + (line * Configs.lineDistance);
        effectsManager.RocketStartEffect(x, target.y);
        yield return new WaitForSeconds((float)settings.rocketLaunch / 1000);

        GameObject block = BlockHelper.GetNearestBlock(line);
        if (block != null)
        {
            effectsManager.ExposionEffect(block.transform.position.x, block.transform.position.y, block.transform.position.z);
            Destroy(block);
        }

        yield return new WaitForSeconds((float)settings.rocketLaunch / 200);
        if (myUsage)
        {
            networkCenter.SendRocket(false);
        }
        yield return new WaitForSeconds((float)settings.rocketLaunch / 500);
        // CLEAN STATUS
        if (myUsage)
        {
            myRocket = false;
        } else
        {
            enemyRocket = false;
            if (Configs.IsSinglePlay)
            {
                networkCenter.SendRocket(false, true);
            }
        }
    }

    // Set ability
    public void SetAbility(string buffTag)
    {
        Types type;
        switch (buffTag)
        {
            case "AtkNone":
                attack = AttackSkills.none;
                type = Types.attack;
                break;
            case "DefNone":
                defence = DefenceSkills.none;
                type = Types.support;
                break;
            case "Buff1":
                defence = DefenceSkills.bigJump;
                type = Types.support;
                break;
            case "Buff2":
                attack = AttackSkills.blinking;
                type = Types.attack;
                break;
            case "Buff3":
                attack = AttackSkills.lineAttack;
                type = Types.attack;
                break;
            case "Buff4":
                healGetted.Invoke();
                defence = DefenceSkills.heal;
                type = Types.support;
                break;
            case "Buff5":
                defence = DefenceSkills.shield;
                type = Types.support;
                break;
            case "Buff6":
                attack = AttackSkills.chargingStrike;
                type = Types.attack;
                break;
            case "Buff7":
                attack = AttackSkills.stickyBomb;
                type = Types.attack;
                break;
            case "Buff8":
                defence = DefenceSkills.rocket;
                type = Types.support;
                break;
            case "Buff9":
                defence = DefenceSkills.x2;
                type = Types.support;
                break;
            case "Buff10":
                attack = AttackSkills.harpoon;
                type = Types.attack;
                break;
            default:
                print($"SET ABILITY: DO NOTHING");
                return;
        }
        skillsUpdated.Invoke(type);
        buffPickedUp.Invoke();
    }

    // Check if enemy got damage
    public void EnemyGotDamage()
    {
        if (networkCenter.GetBlinking(true)
            || myCharging
            || myLineAttack
            || myStickyBomb)
        {
            scoreManager.GetAffectedEnemyReward();
        }
    }

    // Service
    private void GetPlayersIfItNeeded()
    {
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");

        foreach (GameObject player in players)
        {
            PlayerControl control = player.GetComponent<PlayerControl>();

            if (control.canControl)
            {
                myAvatar = control;
            } else
            {
                enemyAvatar = control;
            }
        }
    }

    public void LockUltimate(bool value)
    {
        _ultimateLocked = value;
    }

    public void LockAbilities()
    {
        _abilitiesLocked = true;
    }

    public void EnableUltimate()
    {
        ultimateAvailable = true;
        ultLoaded.Invoke();
    }
}
