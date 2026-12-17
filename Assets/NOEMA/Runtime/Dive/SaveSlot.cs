using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using UnityEngine;

namespace NOEMA.Dive
{
    // 每个有效命令落盘。按版本重放可还原手牌顺序、随机源、已领取奖励和节点权限。
    internal sealed class SaveSlot
    {
        readonly string path;
        internal SaveSlot(string file) => path=file;

        static string Digest(string json)
        {
            using(var hash=SHA256.Create())
                return Convert.ToBase64String(hash.ComputeHash(Encoding.UTF8.GetBytes(json)));
        }

        internal void Write(Expedition session)
        {
            session.Record.regionPolicy=session.CaptureRegionPolicy();
            var json=JsonUtility.ToJson(session.Record);
            File.WriteAllText(path+".tmp",Digest(json)+"\n"+json);
            if(File.Exists(path)) File.Replace(path+".tmp",path,path+".bak");
            else File.Move(path+".tmp",path);
        }

        internal Expedition Load(out string notice)
        {
            notice="";
            foreach(var file in new[]{path,path+".bak"})
            {
                if(!File.Exists(file)) continue;
                try
                {
                    var data=File.ReadAllLines(file);
                    if(data.Length!=2 || Digest(data[1])!=data[0]) throw new InvalidDataException();
                    var record=JsonUtility.FromJson<Journal>(data[1]);
                    if((record.version!=1 && record.version!=2 && record.version!=3) || record.lead<0 || record.lead>1 ||
                        (record.version==2 && record.regionPolicy==null) ||
                        (record.version==3 && record.deployment==null) ||
                        // JsonUtility may materialize an empty inline object for a null v1 field.
                        (record.version==1 && record.regionPolicy!=null &&
                         (!string.IsNullOrEmpty(record.regionPolicy.regionId) || (record.regionPolicy.rules?.Length??0)!=0))) throw new InvalidDataException();
                    var e=new Expedition(record.seed,record.branches,record.lead,Guid.Parse(record.id),record.version==3?record.deployment:null);
                    if(record.version==2 || (record.version==3 && !string.IsNullOrEmpty(record.regionPolicy?.regionId))) e.ConfigureTestRegion(record.regionPolicy);
                    e.Record.bestDepth=record.bestDepth;
                    e.Record.personal=record.personal;
                    e.Record.profiles=record.profiles;
                    foreach(var step in record.steps) if(!e.Act(step)) throw new InvalidDataException();
                    if(file!=path) notice="已恢复上一份备份";
                    return e;
                }
                catch(Exception) { notice="存档校验失败"; }
            }
            return null;
        }
    }
}



