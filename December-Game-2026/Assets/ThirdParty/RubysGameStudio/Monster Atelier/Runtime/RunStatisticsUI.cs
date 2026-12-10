using System;
using UnityEngine;

namespace RubysGameStudio.MonsterAtelier
{
    public static class RunStatisticsUI
    {
        public static void Show(Transform parent,SurvivorRunRecord record)
        {
            if(record==null)return;
            var root=DemoUI.Rect(parent,"Run Statistics Modal",0,0,1920,1080);
            var shade=DemoUI.Panel(root,"Shade",0,0,1920,1080,new Color(0,0,0,.9f));shade.raycastTarget=true;
            var panel=DemoUI.Panel(root,"Run Details",220,60,1480,960,Color.white,"panel");
            DemoUI.Text(panel.transform,"RUN STATISTICS",65,40,1100,65,44,DemoUI.Mint);
            DemoUI.Text(panel.transform,record.characterName+" / "+(record.endReason??"Legacy run"),65,115,1330,45,26);
            bool legacy=string.IsNullOrEmpty(record.runId);
            string Value(int n)=>legacy?"-":n.ToString();
            string[] labels={"Score","Level","Survival time","Enemies defeated","Projectiles fired","Projectile hits","Rerolls collected","Rerolls used","Pickups collected","Health potions","Speed boosts","Damage boosts","Collect All pickups"};
            string[] values={record.score.ToString(),record.level.ToString(),SurvivorUI.FormatTime(record.seconds),Value(record.kills),Value(record.shots),Value(record.projectileHits),Value(record.rerollsCollected),Value(record.rerollsUsed),Value(record.pickups),Value(record.healthPickups),Value(record.speedPickups),Value(record.damagePickups),Value(record.collectAllPickups)};
            string[] icons={"stat-score","stat-level","stat-time","icon-Death","icon-Projectiles","stat-hit","icon-Reroll","stat-reroll-used","stat-pickups","pickup-regeneration","pickup-speed","pickup-damage","pickup-collectall"};
            for(int i=0;i<labels.Length;i++)
            {
                float x=65+i%4*340,y=195+i/4*135;
                SurvivorUI.Icon(panel.transform,icons[i],x,y,52);
                DemoUI.Text(panel.transform,values[i],x+68,y,245,50,33);
                DemoUI.Text(panel.transform,labels[i],x,y+58,315,36,21,DemoUI.Muted);
            }
            string meta=legacy?"Legacy run: detailed counters were not recorded.":$"{record.arena} / {record.aiming}";
            if(!legacy&&DateTime.TryParse(record.endedAt,null,System.Globalization.DateTimeStyles.RoundtripKind,out var ended))meta+=" / "+ended.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
            DemoUI.Text(panel.transform,meta,65,760,1330,45,22,DemoUI.Muted);
            DemoUI.Button(panel.transform,"CLOSE",490,845,500,62,()=>{root.gameObject.SetActive(false);UnityEngine.Object.Destroy(root.gameObject);});
        }
    }
}
