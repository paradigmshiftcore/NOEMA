using System;
using UnityEngine;

namespace NOEMA.Dive
{
    // Owns a detached home profile. Never changes an expedition journal.
    internal sealed class PlayerProfileManager
    {
        PlayerProfile current;
        internal string Error {get;private set;}
        internal bool Ready=>current!=null;
        internal bool Load()
        {
            if(current!=null)return true;
            if(!ProfileSave.TryLoad(out var loaded,out var reason))
            {Error=reason;return false;}
            current=loaded;Error="";return true;
        }
        internal PlayerProfile Snapshot()
        {
            return Load()?JsonUtility.FromJson<PlayerProfile>(JsonUtility.ToJson(current)):null;
        }
        internal bool Bind(string frameId,string aiId,bool expeditionLocked)
        {
            return Edit(p=>p.TryBind(frameId,aiId,out var reason)?null:reason,expeditionLocked);
        }
        internal bool Unbind(string frameId,bool expeditionLocked)
        {
            return Edit(p=>p.TryUnbind(frameId)?null:"No binding to remove",expeditionLocked);
        }
        internal bool CreatePreset(string aiId,string frameId,string name,bool expeditionLocked)
        {
            return Edit(p=>p.TryCreatePreset(aiId,frameId,name,out var reason)?null:reason,expeditionLocked);
        }
        internal bool MountPreset(string presetId,string modId,int cardId,bool expeditionLocked)
        {
            return Edit(p=>{var error=PresetCompiler.TryMount(p,presetId,modId,cardId);return error==""?null:error;},expeditionLocked);
        }
        internal bool Transfer(string aiId,string frameId,string presetId,bool expeditionLocked)
        {
            return Edit(p=>p.TryTransfer(aiId,frameId,presetId,out var reason)?null:reason,expeditionLocked);
        }
        internal bool CaptureDeployment(out ProfileDeployment deployment)
        {
            bool ok=ProfileDeployment.TryCapture(Snapshot(),out deployment,out var reason);
            Error=reason;return ok;
        }
        bool Edit(Func<PlayerProfile,string> change,bool expeditionLocked)
        {
            if(expeditionLocked){Error="An unfinished expedition locks profile editing";return false;}
            var candidate=Snapshot();
            if(candidate==null)return false;
            var failure=change(candidate);
            if(failure!=null){Error=failure;return false;}
            if(!ProfileSave.TrySave(candidate,out var reason)){Error=reason;return false;}
            current=candidate;Error="";return true;
        }
    }
}
