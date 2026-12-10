using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RubysGameStudio.MonsterAtelier
{
    [Serializable]
    public sealed class ActorSelection
    {
        public int character, projectile;
        public bool contact=true, ranged=true, randomCharacter;
        public ProjectileAttackMode rangedMode=ProjectileAttackMode.On;
        public int spawnPercent=25;
        public ActorSelection Copy() => new ActorSelection { character=character,projectile=projectile,contact=contact,ranged=ranged,randomCharacter=randomCharacter,rangedMode=rangedMode,spawnPercent=spawnPercent };
    }
    public sealed class SurvivorGame : MonoBehaviour
    {
        public MonsterCatalog Catalog { get; private set; }
        public SurvivorBalanceConfig Config { get; private set; }
        public SurvivorProgress Progress { get; private set; }
        public MonsterActor Player { get; private set; }
        public readonly ActorSelection PlayerSelection=new ActorSelection();
        public readonly ActorSelection[] EnemySelections={new ActorSelection(),new ActorSelection(),new ActorSelection(),new ActorSelection()};
        public readonly List<MonsterActor> Enemies=new List<MonsterActor>();
        public readonly List<MonsterActor> Minions=new List<MonsterActor>();
        public bool Running { get; private set; }
        public bool GameOver { get; private set; }
        public bool Paused { get; private set; }
        public float Elapsed { get; private set; }
        public int Kills { get; private set; }
        public int Shots { get; private set; }
        public int ProjectileHits { get; private set; }
        public readonly bool[] PickupEnabled={true,true,true,true};
        public bool AutoAim;
        public int PickupsCollected { get; private set; }
        public SurvivorRunRecord SavedRecord { get; private set; }
        public readonly int[] PickupCounts=new int[4];
        bool runSaved; string runId;
        SprinkleEffects effects;
        public float PickupChance=.1f;
        public int ArenaIndex;
        public readonly float[] BuffRemaining=new float[3];
        float potionPerSecond;
        public int Score => Mathf.FloorToInt(Elapsed)+10*Kills;
        public event Action StateChanged;
        public UpgradeDefinition[] Offered { get; private set; }=Array.Empty<UpgradeDefinition>();
        public int LiveMinions => Minions.Count(m=>m&&!m.dead);
        readonly System.Random random=new System.Random();
        readonly Stack<MonsterActor> actorPool=new Stack<MonsterActor>();
        readonly List<MonsterActor> dying=new List<MonsterActor>();
        readonly List<Bullet> bullets=new List<Bullet>();
        readonly Stack<Bullet> bulletPool=new Stack<Bullet>();
        readonly List<Gem> gems=new List<Gem>();
        readonly Stack<Gem> gemPool=new Stack<Gem>();
        readonly List<MonsterActor> targets=new List<MonsterActor>();
        UpgradeDefinition[] upgrades;
        Transform world;
        Camera cameraView;
        float spawnProgress;
        ActorSelection pendingSelection;
        int pendingCharacter, pendingProjectile;
        bool pendingRanged;
        ArenaPresentation arena;
        readonly List<Pickup> pickups=new List<Pickup>();
        readonly Stack<Pickup> pickupPool=new Stack<Pickup>();
        sealed class Pickup { public GameObject go; public SpriteRenderer visual; public PickupKind kind; public float remaining; public bool attracted; }
        InputAction move,aim,pause;
        readonly List<LineRenderer> dashes=new List<LineRenderer>();
        Material lineMaterial;
        sealed class Bullet
        {
            public GameObject go; public SpriteRenderer sprite; public Vector2 velocity; public bool friendly;
            public float damage,remaining; public int hits; public readonly HashSet<MonsterActor> struck=new HashSet<MonsterActor>();
        }
        sealed class Gem { public GameObject go; public float amount; public bool attracted; }

        public void Initialize(MonsterCatalog catalog, Camera camera)
        {
            Catalog=catalog; cameraView=camera; Config=Resources.Load<SurvivorBalanceConfig>("MonsterAtelierDemo/SurvivorBalance");
            upgrades=Resources.LoadAll<UpgradeDefinition>("MonsterAtelierDemo/Upgrades");
            world=new GameObject("Survivor World").transform;
            arena=new GameObject("Layered Arena").AddComponent<ArenaPresentation>(); arena.transform.SetParent(world,false);
            effects=new GameObject("Pooled Sprinkle Effects").AddComponent<SprinkleEffects>(); effects.transform.SetParent(world,false);
            PickupChance=Config.pickupChance;
            move=new InputAction("Move",InputActionType.Value);
            move.AddCompositeBinding("2DVector").With("Up","<Keyboard>/w").With("Down","<Keyboard>/s").With("Left","<Keyboard>/a").With("Right","<Keyboard>/d");
            move.AddCompositeBinding("2DVector").With("Up","<Keyboard>/upArrow").With("Down","<Keyboard>/downArrow").With("Left","<Keyboard>/leftArrow").With("Right","<Keyboard>/rightArrow");
            aim=new InputAction("Aim",InputActionType.Value,"<Mouse>/position"); pause=new InputAction("Pause",InputActionType.Button,"<Keyboard>/escape");
            move.Enable(); aim.Enable(); pause.Enable();
            lineMaterial=new Material(Shader.Find("Sprites/Default"));
            for(int i=0;i<16;i++)
            {
                var line=new GameObject("Aim Dash "+i).AddComponent<LineRenderer>(); line.transform.SetParent(world,false);
                line.sharedMaterial=lineMaterial; line.positionCount=2; line.startWidth=line.endWidth=.035f;
                line.startColor=line.endColor=new Color(1,.94f,.68f,.65f); line.sortingOrder=500; dashes.Add(line);
            }
            for(int i=0;i<4;i++) EnemySelections[i].character=EnemySelections[i].projectile=Mathf.Min(i+1,Catalog.Characters.Length-1);
            world.gameObject.SetActive(false);
        }
        public void StartRun()
        {
            SaveRun("Rerun");
            ResetWorld(); runSaved=false;SavedRecord=null;runId=Guid.NewGuid().ToString("N");PickupsCollected=0;Array.Clear(PickupCounts,0,PickupCounts.Length); Progress=new SurvivorProgress(Config); Running=true; GameOver=false; Paused=false; Elapsed=0; Kills=Shots=ProjectileHits=0; Array.Clear(BuffRemaining,0,3); potionPerSecond=0;
            cameraView.orthographicSize=Config.cameraOrthographicSize;cameraView.transform.position=new Vector3(0,0,-10);arena.Show(ArenaIndex,Config.arenaSize,Config.cameraOrthographicSize); world.gameObject.SetActive(true); Time.timeScale=1; ScheduleEnemy();
            Player=Spawn(Catalog.Characters[PlayerSelection.character],Vector2.zero,true,true);
            Player.Projectile=Catalog.Projectile(Catalog.Characters[PlayerSelection.projectile]); SyncStats(Player,true);
            StateChanged?.Invoke();
        }
        public void ExitRun()
        {
            SaveRun("Quit");
            Running=GameOver=Paused=false; Time.timeScale=1; ResetWorld(); world.gameObject.SetActive(false); cameraView.orthographicSize=9;cameraView.transform.position=new Vector3(0,0,-10); StateChanged?.Invoke();
        }
        void ResetWorld()
        {
            if(Player) Recycle(Player); Player=null;
            foreach(var actor in Enemies) Recycle(actor); Enemies.Clear();
            foreach(var actor in Minions) Recycle(actor); Minions.Clear();
            foreach(var actor in dying) Recycle(actor); dying.Clear();
            foreach(var bullet in bullets) { bullet.go.SetActive(false); bulletPool.Push(bullet); } bullets.Clear();
            foreach(var gem in gems) { gem.go.SetActive(false); gemPool.Push(gem); } gems.Clear();
            foreach(var pickup in pickups) { pickup.go.SetActive(false); pickupPool.Push(pickup); } pickups.Clear();
            effects?.Clear();
            Offered=Array.Empty<UpgradeDefinition>();
        }
        MonsterActor Spawn(CharacterEntry entry,Vector2 position,bool friendly,bool player=false)
        {
            MonsterActor actor;
            if(actorPool.Count>0) { actor=actorPool.Pop(); actor.gameObject.SetActive(true); }
            else { actor=new GameObject("Monster").AddComponent<MonsterActor>(); actor.transform.SetParent(world,false); }
            actor.gameObject.name=entry.displayName; actor.friendly=friendly; actor.player=player; actor.contactEnabled=actor.rangedEnabled=true;
            actor.maxHealth=friendly?Progress.MaxHealth:Config.enemyHealth*(1+Config.healthIncreasePerMinute*Elapsed/60);
            actor.damage=Config.enemyDamage*(1+Config.damageIncreasePerMinute*Elapsed/60); actor.speed=Config.enemySpeed*SurvivorRules.EnemySpeedMultiplier(Elapsed); actor.armor=actor.regeneration=0;
            actor.Bind(Catalog.Load(entry)); actor.Teleport(position); actor.nextShot=Time.time+.35f; return actor;
        }
        void Recycle(MonsterActor actor) { if(!actor) return; actor.gameObject.SetActive(false);actor.ReleaseDefinition(); actorPool.Push(actor); }
        void SyncStats(MonsterActor actor,bool full=false)
        {
            float increase=Progress.MaxHealth-actor.maxHealth;
            actor.maxHealth=Progress.MaxHealth; actor.health=full?actor.maxHealth:Mathf.Min(actor.maxHealth,actor.health+Mathf.Max(0,increase));
            actor.armor=Progress.Armor; actor.regeneration=Progress.Regeneration; actor.damage=Progress.Damage; actor.speed=Progress.Speed;
        }
        public void SetAutoAim(bool value) {AutoAim=value;StateChanged?.Invoke();}
        public void SetPaused(bool value)
        {
            if(!Running||GameOver||Progress.PendingLevels>0) return;
            Paused=value; Time.timeScale=value?0:1; StateChanged?.Invoke();
        }
        public void Reroll() { if(Progress.Reroll()) { Offered=Progress.Draw(upgrades,LiveMinions,random); StateChanged?.Invoke(); } }
        public void Choose(UpgradeDefinition upgrade)
        {
            float oldSpawnMultiplier=Progress.SpawnMultiplier;
            if(!Offered.Contains(upgrade)||!Progress.Select(upgrade.kind,LiveMinions)) return;
            if(upgrade.kind==UpgradeKind.SpawnRate)spawnProgress*=oldSpawnMultiplier/Progress.SpawnMultiplier;
            SyncStats(Player); foreach(var minion in Minions) if(!minion.dead) SyncStats(minion);
            if(upgrade.kind==UpgradeKind.Minion)
            {
                var actor=Spawn(Catalog.Characters[random.Next(Catalog.Characters.Length)],Clamp(Player.Position+UnityEngine.Random.insideUnitCircle*1.5f),true);
                SyncStats(actor,true); Minions.Add(actor);
            }
            if(Progress.PendingLevels>0) OfferCards(); else { Offered=Array.Empty<UpgradeDefinition>(); Time.timeScale=1; StateChanged?.Invoke(); }
        }
        void OfferCards()
        {
            Time.timeScale=0; Offered=Progress.Draw(upgrades,LiveMinions,random); DemoAudio.Instance?.Play("level"); StateChanged?.Invoke();
        }
        void Update()
        {
            if(!Running||GameOver) return;
            if(pause.WasPressedThisFrame()) SetPaused(!Paused);
            if(Paused)return;
            if(Progress.PendingLevels>0){if(Offered.Length==0)OfferCards();return;}
            float dt=Time.deltaTime; Elapsed+=dt;
            spawnProgress-=dt;
            if(spawnProgress<=0) { SpawnEnemy(); ScheduleEnemy(); }
            TickBuffs(dt); TickBullets(dt); TickGems(); TickPickups(dt);
            bool retired=false;
            for(int i=dying.Count-1;i>=0;i--) if(dying[i].DeathFinished) { effects.Emit("despawn",dying[i].Position+Vector2.up*.4f);Recycle(dying[i]); dying.RemoveAt(i);retired=true; }
            if(retired)Catalog.KeepOnly(Enemies.Concat(Minions).Concat(dying).Concat(new[]{Player}).Where(a=>a&&a.Definition).Select(a=>a.Definition.id)
                .Concat(EnemySelections.Where(s=>!s.randomCharacter).Select(s=>Catalog.Characters[s.character].id)).Concat(new[]{Catalog.Characters[PlayerSelection.character].id}));
            if(Player.dead) { EndRun(); return; }
            if(Progress.PendingLevels>0) { OfferCards(); return; }
            var mouse=aim.ReadValue<Vector2>();
            var automatic=AutoAim?Nearest(Player.Position,Enemies,Progress.Range):null;
            Vector2 direction=AutoAim?(automatic?(automatic.Position-Player.Position).normalized:Vector2.right):((Vector2)cameraView.ScreenToWorldPoint(new Vector3(mouse.x,mouse.y,10))-(Player.Position+Vector2.up*.4f)).normalized;
            if(direction.sqrMagnitude<.01f) direction=Vector2.right;
            if(Time.time>=Player.nextShot&&(!AutoAim||automatic)) FriendlySalvo(Player,direction,!AutoAim);
            for(int i=0;i<dashes.Count;i++)
            {
                dashes[i].enabled=!Player.dead&&!AutoAim;
                var from=Player.Position+Vector2.up*.4f+direction*(.55f+i*.32f);
                dashes[i].SetPosition(0,new Vector3(from.x,from.y,-1));
                var to=from+direction*.15f; dashes[i].SetPosition(1,new Vector3(to.x,to.y,-1));
            }
            for(int i=Minions.Count-1;i>=0;i--)
            {
                var m=Minions[i]; if(m.dead) { dying.Add(m); Minions.RemoveAt(i); continue; }
                var target=Nearest(m.Position,Enemies,Progress.Range);
                if(target&&Time.time>=m.nextShot) FriendlySalvo(m,(target.Position+Vector2.up*.25f-m.Position-Vector2.up*.4f).normalized,false);
            }
            foreach(var e in Enemies)
            {
                if(e.dead) continue;
                e.speed=Config.enemySpeed*SurvivorRules.EnemySpeedMultiplier(Elapsed);
                var target=NearestFriendly(e.Position);
                if(!target) continue;
                float distance=Vector2.Distance(target.Position,e.Position);
                if(e.contactEnabled&&distance<e.Radius+target.Radius+.1f) Hit(target,e.damage);
                if(e.rangedEnabled&&distance<=Config.enemyRange&&Time.time>=e.nextShot)
                {
                    e.nextShot=Time.time+Config.enemyShotInterval;
                    Shoot(e,(target.Position+Vector2.up*.25f-e.Position-Vector2.up*.4f).normalized,1,0,e.damage*Config.enemyProjectileDamageMultiplier,Config.enemyRange);
                }
            }
            for(int i=Enemies.Count-1;i>=0;i--) if(Enemies[i].dead) { dying.Add(Enemies[i]); Enemies.RemoveAt(i); }
            if(Player.dead) EndRun();
        }
        void FixedUpdate()
        {
            if(!Running||GameOver||Paused||Progress.PendingLevels>0||!Player||Player.dead) return;
            Player.Move(move.ReadValue<Vector2>().normalized); Player.Teleport(Clamp(Player.Position));
            for(int i=0;i<Minions.Count;i++)
            {
                var m=Minions[i]; if(m.dead) continue;
                float angle=i*Mathf.PI*2/Mathf.Max(1,Minions.Count);
                Vector2 follow=Clamp(Player.Position+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*1.5f);
                Vector2 delta=follow-m.Position; m.Move(delta.magnitude>.45f?delta.normalized:Vector2.zero); m.Teleport(Clamp(m.Position));
            }
            foreach(var e in Enemies)
            {
                if(e.dead) continue; var target=NearestFriendly(e.Position);
                if(!target) { e.Move(Vector2.zero); continue; }
                Vector2 delta=target.Position-e.Position;
                if(!e.contactEnabled) { if(delta.magnitude<=Config.enemyRange-.5f) e.holdingRange=true; else if(delta.magnitude>Config.enemyRange) e.holdingRange=false; }
                e.Move(!e.contactEnabled&&e.holdingRange?Vector2.zero:delta.normalized);
            }
        }
        public float ArenaRadius => Mathf.Min(Config.arenaSize.x,Config.arenaSize.y)*.5f;
        public Rect ArenaBounds => new Rect(-ArenaRadius,-ArenaRadius,ArenaRadius*2,ArenaRadius*2);
        public Rect CameraBounds { get { var half=new Vector2(cameraView.orthographicSize*cameraView.aspect,cameraView.orthographicSize);return new Rect((Vector2)cameraView.transform.position-half,half*2); } }
        public Vector2 ClampDrop(Vector2 p) => Clamp(p);
        Vector2 Clamp(Vector2 p) => Vector2.ClampMagnitude(p,Mathf.Max(0,ArenaRadius-1));
        void LateUpdate()
        {
            if(Running&&Player)cameraView.transform.position=new Vector3(Player.Position.x,Player.Position.y,-10);
        }
        void SpawnEnemy()
        {
            var selection=pendingSelection??EnemySelections[SurvivorRules.PickSlot(EnemySelections,random)];
            var view=CameraBounds;view.xMin-=1;view.xMax+=1;view.yMin-=1;view.yMax+=1;
            float distance=(float)random.NextDouble()*2*(view.width+view.height);Vector2 p;
            if(distance<view.width)p=new Vector2(view.xMin+distance,view.yMax);
            else if(distance<view.width+view.height)p=new Vector2(view.xMax,view.yMax-(distance-view.width));
            else if(distance<2*view.width+view.height)p=new Vector2(view.xMax-(distance-view.width-view.height),view.yMin);
            else p=new Vector2(view.xMin,view.yMin+(distance-2*view.width-view.height));
            var actor=Spawn(Catalog.Characters[pendingCharacter],p,false);
            actor.Projectile=Catalog.Projectile(Catalog.Characters[pendingProjectile]); actor.contactEnabled=selection.contact; actor.rangedEnabled=pendingRanged;
            Enemies.Add(actor);
        }
        void ScheduleEnemy()
        {
            pendingSelection=EnemySelections[SurvivorRules.PickSlot(EnemySelections,random)].Copy();
            pendingCharacter=pendingSelection.randomCharacter?random.Next(Catalog.Characters.Length):pendingSelection.character;
            pendingProjectile=pendingSelection.randomCharacter?pendingCharacter:pendingSelection.projectile;
            pendingRanged=random.NextDouble()<SurvivorRules.RangedProbability(pendingSelection);
            spawnProgress=(pendingRanged?Config.rangedSpawnWait:1)/(SurvivorRules.SpawnRate(Config,EnemySelections,Elapsed/60)*Progress.SpawnMultiplier);
        }
        static MonsterActor Nearest(Vector2 p,List<MonsterActor> actors,float range)
        {
            MonsterActor found=null; float best=range*range;
            foreach(var actor in actors) if(actor&&!actor.dead) { float sq=(actor.Position-p).sqrMagnitude; if(sq<best) { best=sq; found=actor; } }
            return found;
        }
        MonsterActor NearestFriendly(Vector2 p)
        {
            var found=Player&&!Player.dead?Player:null; float best=found?(found.Position-p).sqrMagnitude:float.MaxValue;
            foreach(var m in Minions) if(!m.dead&&(m.Position-p).sqrMagnitude<best) { best=(m.Position-p).sqrMagnitude; found=m; } return found;
        }
        void FriendlySalvo(MonsterActor actor,Vector2 direction,bool mouseAim)
        {
            actor.nextShot=Time.time+1/Progress.SalvosPerSecond;
            Shoot(actor,direction,Progress.ProjectileCount,Progress.Pierce,Progress.Damage*(actor.player&&BuffRemaining[(int)PickupKind.Damage]>0?1+Config.temporaryBoost:1),Progress.Range);
            targets.Clear();
            foreach(var enemy in Enemies) if(!enemy.dead&&(enemy.Position-actor.Position).sqrMagnitude<=Progress.Range*Progress.Range) targets.Add(enemy);
            targets.Sort((a,b)=>(a.Position-actor.Position).sqrMagnitude.CompareTo((b.Position-actor.Position).sqrMagnitude));
            // The manual salvo reserves the closest enemy along its direction; minions reserve their primary target.
            MonsterActor primary=null;
            if(!mouseAim) primary=targets.Count>0?targets[0]:null;
            else { foreach(var target in targets) if(Vector2.Dot((target.Position+Vector2.up*.25f-actor.Position-Vector2.up*.4f).normalized,direction)>.97f) { primary=target; break; } }
            int extra=0; foreach(var target in targets)
            {
                if(extra>=Progress.ExtraTargets) break; if(target==primary) continue;
                Shoot(actor,(target.Position+Vector2.up*.25f-actor.Position-Vector2.up*.4f).normalized,Progress.ProjectileCount,Progress.Pierce,Progress.Damage*(actor.player&&BuffRemaining[(int)PickupKind.Damage]>0?1+Config.temporaryBoost:1),Progress.Range); extra++;
            }
        }
        void Shoot(MonsterActor owner,Vector2 direction,int count,int pierce,float damage,float range)
        {
            if(!owner.Projectile) return;
            owner.Attack(direction,owner.friendly?1/Progress.SalvosPerSecond:Config.enemyShotInterval);
            Vector2 perpendicular=new Vector2(-direction.y,direction.x);
            for(int i=0;i<count;i++)
            {
                Bullet b;
                if(bulletPool.Count>0) b=bulletPool.Pop();
                else { b=new Bullet { go=new GameObject("Pooled Projectile") }; b.go.transform.SetParent(world,false); b.sprite=b.go.AddComponent<SpriteRenderer>(); }
                b.go.SetActive(true); b.sprite.sprite=owner.Projectile.portrait; b.sprite.sortingOrder=600;
                Vector2 start=owner.Position+Vector2.up*.4f+direction*.5f+perpendicular*((i-(count-1)*.5f)*Config.projectileSpacing);
                b.go.transform.position=start; b.go.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg);
                b.go.transform.localScale=Vector3.one*.45f; b.velocity=direction*Config.projectileSpeed;
                b.friendly=owner.friendly; b.damage=damage; b.remaining=range; b.hits=1+pierce; b.struck.Clear(); bullets.Add(b);
                if(owner.friendly) Shots++;
            }
            DemoAudio.Instance?.Play("shot");
        }
        void TickBullets(float dt)
        {
            for(int i=bullets.Count-1;i>=0;i--)
            {
                var b=bullets[i]; Vector2 from=b.go.transform.position,delta=b.velocity*dt;
                if(delta.magnitude>b.remaining) delta=delta.normalized*b.remaining;
                Vector2 to=from+delta;
                if(b.friendly) { foreach(var e in Enemies) if(TryBulletHit(b,e,from,to)) break; }
                else
                {
                    bool exhausted=TryBulletHit(b,Player,from,to);
                    if(!exhausted) foreach(var m in Minions) if(TryBulletHit(b,m,from,to)) break;
                }
                b.go.transform.position=to; b.remaining-=delta.magnitude;
                if(b.hits<=0||b.remaining<=.001f||!new Rect(CameraBounds.xMin-.3f,CameraBounds.yMin-.3f,CameraBounds.width+.6f,CameraBounds.height+.6f).Contains(to))
                { b.go.SetActive(false); bulletPool.Push(b); bullets.RemoveAt(i); }
            }
        }
        bool TryBulletHit(Bullet b,MonsterActor actor,Vector2 from,Vector2 to)
        {
            if(!actor||actor.dead||b.struck.Contains(actor)||b.hits<=0) return b.hits<=0;
            Vector2 center=actor.Position+Vector2.up*.25f,segment=to-from;
            float t=segment.sqrMagnitude>0?Mathf.Clamp01(Vector2.Dot(center-from,segment)/segment.sqrMagnitude):0;
            if((center-(from+segment*t)).sqrMagnitude>(actor.Radius+.13f)*(actor.Radius+.13f)) return false;
            b.struck.Add(actor); b.hits--; if(b.friendly) ProjectileHits++; Hit(actor,b.damage); return b.hits<=0;
        }
        void Hit(MonsterActor actor,float damage)
        {
            if(actor.TakeDamage(damage,(actor.friendly?Config.invulnerability:Config.enemyInvulnerability))&&actor.dead&&!actor.friendly)
            {
                Kills++; DropPickup(actor.Position); Gem gem;
                if(gemPool.Count>0) gem=gemPool.Pop();
                else { gem=new Gem { go=new GameObject("Pooled XP Stone") }; gem.go.transform.SetParent(world,false); var sprite=gem.go.AddComponent<SpriteRenderer>(); sprite.sprite=DemoUI.Art("xp-stone"); sprite.sortingOrder=-100; gem.go.transform.localScale=Vector3.one*.42f; }
                gem.amount=Config.xpPerEnemy; gem.attracted=false;gem.go.transform.position=ClampDrop(actor.Position); gem.go.SetActive(true); gems.Add(gem);
            }
        }
        void TickGems() => TickGemsStep(Time.deltaTime);
        void TickGemsStep(float dt)
        {
            for(int i=gems.Count-1;i>=0;i--)
            {
                var gem=gems[i]; if(Player.dead)continue;
                if(gem.attracted)gem.go.transform.position=Attract(gem.go.transform.position,dt);
                if(Vector2.Distance(gem.go.transform.position,Player.Position)>Progress.PickupRadius)continue;
                Progress.AddXp(gem.amount);gem.go.SetActive(false);gemPool.Push(gem);gems.RemoveAt(i);DemoAudio.Instance?.Play("xp");
            }
        }
        Vector2 Attract(Vector2 position,float dt) => Vector2.MoveTowards(position,Player.Position,(12+Vector2.Distance(position,Player.Position)*1.5f)*dt);
        void CollectAll()
        {
            foreach(var gem in gems)gem.attracted=true;
            foreach(var pickup in pickups)pickup.attracted=true;
        }
        void DropPickup(Vector2 position)
        {
            var enabled=Enumerable.Range(0,PickupEnabled.Length).Where(i=>PickupEnabled[i]).ToArray();
            if(enabled.Length==0||random.NextDouble()>=PickupChance) return;
            Pickup pickup;
            if(pickupPool.Count>0) pickup=pickupPool.Pop();
            else { pickup=new Pickup { go=new GameObject("Pooled Pickup") }; pickup.go.transform.SetParent(world,false); pickup.visual=pickup.go.AddComponent<SpriteRenderer>(); }
            pickup.kind=(PickupKind)enabled[random.Next(enabled.Length)]; pickup.remaining=Config.pickupLifetime;pickup.attracted=false;
            pickup.visual.sprite=DemoUI.Art("pickup-"+pickup.kind.ToString().ToLowerInvariant()); pickup.visual.sortingOrder=-90;
            pickup.go.transform.localScale=Vector3.one*.5f; pickup.go.transform.position=ClampDrop(position); pickup.go.SetActive(true); pickups.Add(pickup);
        }
        void TickPickups(float dt)
        {
            for(int i=pickups.Count-1;i>=0;i--)
            {
                var pickup=pickups[i]; if(!pickup.attracted)pickup.remaining-=dt;
                if(pickup.attracted&&!Player.dead)pickup.go.transform.position=Attract(pickup.go.transform.position,dt);
                bool collected=!Player.dead&&Vector2.Distance(pickup.go.transform.position,Player.Position)<=Progress.PickupRadius;
                if(collected)
                {
                    PickupsCollected++;PickupCounts[(int)pickup.kind]++;
                    if(pickup.kind==PickupKind.CollectAll)CollectAll();
                    else BuffRemaining[(int)pickup.kind]=Config.pickupDuration;
                    if(pickup.kind==PickupKind.Regeneration) potionPerSecond=Player.maxHealth*Config.potionHealing/Config.pickupDuration;
                    string effect=pickup.kind==PickupKind.Regeneration?"health":pickup.kind==PickupKind.CollectAll?"despawn":pickup.kind.ToString().ToLowerInvariant();
                    effects.Emit(effect,Player.Position+Vector2.up*.4f);
                    DemoAudio.Instance?.Play("pickup-"+(pickup.kind==PickupKind.Regeneration?"health":pickup.kind.ToString().ToLowerInvariant()));
                }
                if(collected||!pickup.attracted&&pickup.remaining<=0) { pickup.go.SetActive(false); pickupPool.Push(pickup); pickups.RemoveAt(i); }
            }
        }
        void TickBuffs(float dt)
        {
            if(!Player||Player.dead) return;
            float healTime=Mathf.Min(dt,BuffRemaining[(int)PickupKind.Regeneration]);
            Player.health=Mathf.Min(Player.maxHealth,Player.health+potionPerSecond*healTime);
            for(int i=0;i<3;i++) BuffRemaining[i]=Mathf.Max(0,BuffRemaining[i]-dt);
            Player.speed=Progress.Speed*(BuffRemaining[(int)PickupKind.Speed]>0?1+Config.temporaryBoost:1);
        }
        void EndRun()
        {
            if(GameOver) return;
            SaveRun("Death");
            GameOver=true; Time.timeScale=0; foreach(var line in dashes) line.enabled=false; DemoAudio.Instance?.Play("death"); StateChanged?.Invoke();
        }
        public SurvivorRunRecord CurrentRecord(string reason="In progress") => new SurvivorRunRecord {
            runId=runId,characterId=Catalog.Characters[PlayerSelection.character].id,characterName=Catalog.Characters[PlayerSelection.character].displayName,
            score=Score,level=Progress.Level,seconds=Elapsed,kills=Kills,shots=Shots,projectileHits=ProjectileHits,
            rerollsCollected=Progress.RerollsCollected,rerollsUsed=Progress.RerollsUsed,pickups=PickupsCollected,
            healthPickups=PickupCounts[0],speedPickups=PickupCounts[1],damagePickups=PickupCounts[2],collectAllPickups=PickupCounts[3],
            endedAt=DateTime.UtcNow.ToString("o"),endReason=reason,arena=ArenaPresentation.Names[ArenaIndex],aiming=AutoAim?"Auto Aim":"Mouse Aim" };
        void SaveRun(string reason)
        {
            if(!Running||runSaved||Progress==null)return;
            SavedRecord=CurrentRecord(reason);SurvivorHistory.Add(SavedRecord);runSaved=true;
        }
        void OnApplicationQuit() {SaveRun("Quit");}
        void OnDestroy()
        {
            SaveRun("Quit");
            Time.timeScale=1; move?.Dispose(); aim?.Dispose(); pause?.Dispose();
            if(world) Destroy(world.gameObject); if(lineMaterial) Destroy(lineMaterial);
        }
    }
}
