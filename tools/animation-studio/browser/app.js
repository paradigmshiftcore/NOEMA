"use strict";
const $=id=>document.getElementById(id);
let art=null,motion=null,urls={},revision=0;
function show(kind,file){const el=$(kind==="art"?"preview":"video");if(urls[kind])URL.revokeObjectURL(urls[kind]);el.hidden=!file;if(file){urls[kind]=URL.createObjectURL(file);el.src=urls[kind];if(kind==="motion"){ $("video-status").textContent="正在读取视频："+file.name;el.load()}}else el.removeAttribute("src")}
function status(s){$("status").textContent=s}
for(const kind of ["art","motion"]){$(kind).onchange=()=>{const f=$(kind).files[0];if(!f)return;const allowed=kind==="art"?["image/png","image/jpeg","image/webp"]:["video/mp4","video/webm","video/quicktime","video/x-m4v"];if((!allowed.includes(f.type)&&!(kind==="motion"&&/\.(mp4|mov|m4v|webm)$/i.test(f.name)))||f.size>100*1024*1024){status("Unsupported file or exceeds 100 MiB");if(kind==="motion")$("video-status").textContent="不支持的格式或超过100 MiB，请选择较短的视频。";return}if(kind==="art")art=f;else motion=f;revision++;show(kind,f);status("Loaded locally");cacheProject()}}
function db(){return new Promise((resolve,reject)=>{const r=indexedDB.open("noema-animation-local",1);r.onupgradeneeded=()=>r.result.createObjectStore("projects");r.onsuccess=()=>resolve(r.result);r.onerror=()=>reject(r.error)})}
async function operation(mode,fn){const d=await db();try{return await new Promise((resolve,reject)=>{const tx=d.transaction("projects",mode);const req=fn(tx.objectStore("projects"));tx.oncomplete=()=>resolve(req.result);tx.onerror=()=>reject(tx.error);tx.onabort=()=>reject(tx.error)})}finally{d.close()}}
function run(id,fn){$(id).onclick=async()=>{try{await fn()}catch(e){status(String(e.message||e))}}}
run("save",async()=>{await operation("readwrite",s=>s.put({art,motion,name:$("name").value},"current"));status("Saved on this device only")});
run("restore",async()=>{const p=await operation("readonly",s=>s.get("current"));if(!p){status("No saved project");return}art=p.art;motion=p.motion;$("name").value=p.name;show("art",art);show("motion",motion);status("Restored local project")});
run("clear",async()=>{if(!confirm("Delete saved local project?"))return;revision++;await operation("readwrite",s=>s.delete("current"));art=motion=null;$("art").value=$("motion").value="";show("art",null);show("motion",null);status("Local project deleted")});

$("video").addEventListener("loadedmetadata",()=>{$("video-status").textContent="视频已就绪："+$("video").duration.toFixed(2)+" 秒"});$("video").addEventListener("error",()=>{$("video-status").textContent="视频无法解码，请尝试 H.264 MP4。"});

async function cacheProject(){const snapshot={art,motion,name:$("name").value};try{await operation("readwrite",s=>s.put(snapshot,"current"));status("素材已自动保存在本机");}catch(e){status("自动缓存失败："+e.message);$("video-status").textContent+=" · 自动缓存失败";}}
$("name").addEventListener("change",()=>{revision++;cacheProject()});
(async()=>{const start=revision;try{const p=await operation("readonly",s=>s.get("current"));if(!p||revision!==start)return;art=p.art;motion=p.motion;$("name").value=p.name||"idle";show("art",art);show("motion",motion);status("已自动恢复上次素材");}catch(e){status("自动恢复失败："+e.message)}})();
