using System;
using System.IO;
using UnityEngine;

namespace NOEMA.Dive
{
    // Separate file: never overwrite the expedition journal.
    internal static class ProfileSave
    {
        internal static string PathName=>Path.Combine(Application.persistentDataPath,"noema-player-profile-v1.json");

        internal static bool TryLoad(out PlayerProfile profile,out string reason)
        {
            profile=null;reason="";
            try
            {
                if(!File.Exists(PathName))
                {profile=PlayerProfile.CreateDefault();return profile.Validate(out reason);}
                var candidate=JsonUtility.FromJson<PlayerProfile>(File.ReadAllText(PathName));
                if(candidate==null){reason="Empty profile";return false;}
                if(!candidate.Validate(out reason))return false;
                profile=candidate;return true;
            }
            catch(Exception ex){reason=ex.Message;return false;}
        }

        internal static bool TrySave(PlayerProfile profile,out string reason)
        {
            reason="";
            if(profile==null){reason="Missing profile";return false;}
            if(!profile.Validate(out reason))return false;
            string path=PathName,temp=path+".tmp";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(temp,JsonUtility.ToJson(profile,true));
                if(File.Exists(path))File.Replace(temp,path,path+".bak");
                else File.Move(temp,path);
                return true;
            }
            catch(Exception ex){reason=ex.Message;return false;}
        }
    }
}
