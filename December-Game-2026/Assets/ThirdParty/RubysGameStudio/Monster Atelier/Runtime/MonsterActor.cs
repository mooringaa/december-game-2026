using UnityEngine;

namespace RubysGameStudio.MonsterAtelier
{
    public sealed class MonsterActor : MonoBehaviour
    {
        public CharacterDefinition Definition { get; private set; }
        public ProjectileDefinition Projectile;
        public bool friendly, player, contactEnabled=true, rangedEnabled=true, dead, holdingRange;
        public float health, maxHealth, damage, speed, nextShot, armor, regeneration;
        public float Radius => .34f;
        public Vector2 Position => transform.position;
        SpriteRenderer visual, healthBack, healthFill;
        Rigidbody2D body;
        string animationId="idle";
        float animationTime, hitUntil, immuneUntil, deathUntil,attackUntil,attackStarted,attackRate=1;
        public void Bind(CharacterDefinition definition)
        {
            Definition=definition; Projectile=definition.standardProjectile;
            if(!visual)
            {
                var v=new GameObject("Animated Sprite"); v.transform.SetParent(transform,false); visual=v.AddComponent<SpriteRenderer>();
                body=gameObject.AddComponent<Rigidbody2D>(); body.gravityScale=0; body.freezeRotation=true; body.drag=10;
                var collider=gameObject.AddComponent<CircleCollider2D>(); collider.radius=Radius; collider.offset=new Vector2(0,.25f);
                healthBack=MakeBar("Health Background",new Color(.08f,.12f,.13f),0);
                healthFill=MakeBar("Health",DemoUI.Mint,1);
            }
            dead=holdingRange=false; health=maxHealth; animationId="idle"; animationTime=0; immuneUntil=hitUntil=attackUntil=0;
            visual.sprite=definition.Animation("idle").Sample(0); body.simulated=true;
        }
        SpriteRenderer MakeBar(string name,Color color,int order)
        {
            var go=new GameObject(name); go.transform.SetParent(transform,false);
            var s=go.AddComponent<SpriteRenderer>(); s.sprite=DemoAssets.White; s.color=color; s.sortingOrder=1000+order; return s;
        }
        public void Move(Vector2 direction)
        {
            if(dead) return;
            body.velocity=direction*speed;
            if(direction.sqrMagnitude>.01f) { if(Time.time>=attackUntil) visual.flipX=direction.x<0; Play("walk"); } else Play("idle");
        }
        public void Teleport(Vector2 position) { transform.position=position; if(body) body.position=position; }
        public void Play(string id) { if(animationId==id) return; animationId=id; animationTime=0; }
        public void Attack(Vector2 direction, float interval = 0)
        {
            float duration=Definition.Animation("attack").Duration;
            float window=interval>0?Mathf.Min(duration, interval*.95f):duration;
            attackRate=duration/Mathf.Max(.01f,window);
            attackStarted=Time.time;attackUntil=Time.time+window;
            if(Mathf.Abs(direction.x)>.01f)visual.flipX=direction.x<0;
        }
        public bool TakeDamage(float raw,float invulnerability)
        {
            if(dead || Time.time<immuneUntil) return false;
            health=Mathf.Max(0,health-SurvivorProgress.Mitigate(raw,armor)); immuneUntil=Time.time+invulnerability; hitUntil=Time.time+.24f;
            DemoAudio.Instance?.Play("hit");
            if(health<=0) { dead=true; deathUntil=Time.time+Definition.Animation("death").Duration+.2f; body.velocity=Vector2.zero; body.simulated=false; Play("death"); }
            return true;
        }
        public bool DeathFinished => dead && Time.time>=deathUntil;
        public void ReleaseDefinition() {Definition=null;if(visual)visual.sprite=null;}
        void Update()
        {
            if(!Definition) return;
            if(!dead && regeneration>0) health=Mathf.Min(maxHealth,health+regeneration*Time.deltaTime);
            animationTime+=Time.deltaTime;
            string display=dead?"death":Time.time<hitUntil?"hit":Time.time<attackUntil?"attack":animationId;
            visual.sprite=Definition.Animation(display).Sample(display=="hit"?Time.time-(hitUntil-.24f):display=="attack"?(Time.time-attackStarted)*attackRate:animationTime);
            visual.sortingOrder=Mathf.RoundToInt(-transform.position.y*10);
            float top=Definition.healthBarHeight;
            bool show=!dead&&health<maxHealth-.01f;
            healthBack.enabled=healthFill.enabled=show;
            healthBack.transform.localPosition=new Vector3(0,top+.15f); healthBack.transform.localScale=new Vector3(1,.09f,1);
            float ratio=maxHealth>0?health/maxHealth:0;
            healthFill.transform.localPosition=new Vector3((ratio-1)*.5f,top+.15f,-.01f); healthFill.transform.localScale=new Vector3(ratio,.065f,1);
        }
    }
    public static class DemoAssets
    {
        static Sprite white;
        public static Sprite White { get { if(!white) white=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,2,2),new Vector2(.5f,.5f),2); return white; } }
    }
}
