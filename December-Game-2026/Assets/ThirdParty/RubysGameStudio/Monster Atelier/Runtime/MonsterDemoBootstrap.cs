using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RubysGameStudio.MonsterAtelier
{
    public enum MonsterDemoMode { Menu, Atelier, Survivor }
    public sealed class MonsterDemoBootstrap : MonoBehaviour
    {
        public MonsterDemoMode initialMode;
        MonsterCatalog catalog; RectTransform root; GameObject screen;
        Camera cameraView;
        void Start()
        {
            Time.timeScale=1;Application.runInBackground=true; catalog=new MonsterCatalog();
            cameraView=Camera.main;
            if(!cameraView) { var go=new GameObject("Orthographic Camera",typeof(Camera),typeof(AudioListener)); go.tag="MainCamera"; cameraView=go.GetComponent<Camera>(); }
            cameraView.orthographic=true;cameraView.orthographicSize=9;cameraView.transform.position=new Vector3(0,0,-10);cameraView.backgroundColor=DemoUI.Ink;cameraView.clearFlags=CameraClearFlags.SolidColor;
            if(!Object.FindAnyObjectByType<AudioListener>()) cameraView.gameObject.AddComponent<AudioListener>();
            if(!DemoAudio.Instance)gameObject.AddComponent<DemoAudio>();
            root=DemoUI.Canvas("Ruby's Monster Demos");
            if(catalog.Characters.Length==0) { DemoUI.Panel(root,"Background",0,0,1920,1080,DemoUI.Ink);DemoUI.Text(root,"No character packs installed. Import at least one Little Monsters pack.",100,300,1720,300,40);return; }
            Show(initialMode);
        }
        void Update()
        {
            if(!cameraView)return; float aspect=Screen.width/(float)Mathf.Max(1,Screen.height),target=16f/9;
            cameraView.rect=aspect>target?new Rect((1-target/aspect)*.5f,0,target/aspect,1):new Rect(0,(1-aspect/target)*.5f,1,aspect/target);
        }
        public void Show(MonsterDemoMode mode)
        {
            Time.timeScale=1;cameraView.orthographicSize=9;cameraView.transform.position=new Vector3(0,0,-10);
            if(screen) { screen.SetActive(false); Destroy(screen); }
            DemoUI.Clear(root); screen=new GameObject("Demo Controller");screen.transform.SetParent(transform,false);
            if(mode==MonsterDemoMode.Atelier) screen.AddComponent<AtelierUI>().Initialize(catalog,root,()=>Show(MonsterDemoMode.Menu));
            else if(mode==MonsterDemoMode.Survivor)
            {
                var game=screen.AddComponent<SurvivorGame>();game.Initialize(catalog,cameraView);
                screen.AddComponent<SurvivorUI>().Initialize(game,root,()=>Show(MonsterDemoMode.Menu));
            }
            else Menu();
        }
        void Menu()
        {
            DemoUI.Panel(root,"Background",0,0,1920,1080,DemoUI.Ink);
            DemoUI.Panel(root,"Artwork",0,0,1920,1080,Color.white).sprite=DemoUI.Art("arena");
            DemoUI.Panel(root,"Title Panel",60,100,980,850,Color.white,"panel");
            DemoUI.Text(root,"RUBY'S GAME STUDIO",125,160,850,60,27,DemoUI.Mint);
            DemoUI.Text(root,"Little\nMonsters",120,235,850,240,100);
            DemoUI.Text(root,$"{catalog.Packs.Length} packs · {catalog.Characters.Length} characters · 8 animations each",125,490,850,55,25,DemoUI.Muted);
            DemoUI.Button(root,"MONSTER ATELIER",125,585,850,82,()=>Show(MonsterDemoMode.Atelier));
            DemoUI.Button(root,"MINI SURVIVOR",125,690,850,82,()=>Show(MonsterDemoMode.Survivor));
            SurvivorUI.AudioSliders(root,125,825);
#if !UNITY_WEBGL || UNITY_EDITOR
            DemoUI.Button(root,"Exit",790,880,185,46,DemoLinks.Exit);
#endif
            var history=DemoUI.Panel(root,"Recent Survivor Runs",1100,100,760,850,Color.white,"panel");
            SurvivorUI.Icon(history.transform,"stat-best",45,34,38);
            DemoUI.Text(history.transform,"PERSONAL BEST",95,30,620,50,29,DemoUI.Mint);
            var best=SurvivorHistory.Best();
            if(best!=null)HistoryRow(history.transform,best,92,true);
            else DemoUI.Text(history.transform,"Your first adventure awaits.",45,100,670,60,24,DemoUI.Muted);
            DemoUI.Text(history.transform,"LAST FIVE RUNS",45,205,670,45,28,DemoUI.Mint);
            DemoUI.Text(history.transform,"HERO",45,260,250,30,17,DemoUI.Muted);
            DemoUI.Text(history.transform,"SCORE",315,260,110,30,17,DemoUI.Muted);
            DemoUI.Text(history.transform,"LEVEL",435,260,65,30,17,DemoUI.Muted);
            DemoUI.Text(history.transform,"TIME",510,260,110,30,17,DemoUI.Muted);
            var runs=SurvivorHistory.Read();
            if(runs.Count==0)DemoUI.Text(history.transform,"Play a Survivor run to save your result.",45,320,660,90,23);
            for(int i=0;i<runs.Count;i++)HistoryRow(history.transform,runs[i],310+i*96,false);
            DemoLinks.Buttons(root,1190,990,670);

        }
        void HistoryRow(Transform parent,SurvivorRunRecord record,float y,bool best)
        {
            var entry=catalog.Characters.FirstOrDefault(c=>c.id==record.characterId);
            DemoUI.Panel(parent,"Saved Run",30,y-4,700,87,best?new Color(.16f,.3f,.22f,.9f):new Color(.04f,.1f,.1f,.5f));
            if(entry!=null)DemoUI.Portrait(parent,entry.portrait,43,y+5,66);
            else DemoUI.Text(parent,"?",50,y+5,60,65,40,DemoUI.Mint);
            var name=DemoUI.Text(parent,record.characterName,120,y,185,76,20);name.enableAutoSizing=true;name.fontSizeMin=14;
            DemoUI.Text(parent,record.score.ToString(),315,y,110,76,25);
            DemoUI.Text(parent,record.level.ToString(),435,y,65,76,25);
            DemoUI.Text(parent,SurvivorUI.FormatTime(record.seconds),510,y,110,76,24);
            DemoUI.Button(parent,"Details",630,y+20,95,38,()=>RunStatisticsUI.Show(root,record)).GetComponentInChildren<TMPro.TextMeshProUGUI>().fontSize=17;
        }
        void OnDestroy()
        {
            Time.timeScale=1; if(root)Destroy(root.GetComponentInParent<Canvas>().gameObject);catalog?.Release();
        }
    }
}
