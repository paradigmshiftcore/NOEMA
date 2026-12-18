// Local skeletal prototype. Coordinates are pixels, y down.
export function solve(frames, edges, minConfidence=.6){
 if(!Array.isArray(frames)||!frames.length)throw Error("No frames");
 let last=-1; const rest={}, previous={};
 const bones=edges.map(([name,parent,a,b])=>({name,parent,a,b}));
 const names=new Set();
 for(const bone of bones){if(names.has(bone.name)||bone.parent&&!names.has(bone.parent))throw Error("Invalid hierarchy");names.add(bone.name)}
 const result=frames.map(f=>{
 if(!Number.isFinite(f.time)||f.time<=last)throw Error("Invalid timestamps");last=f.time;
 const world={}, local={}, missing=[];
 for(const {name,parent,a,b} of bones){
 const p=f.points[a],q=f.points[b];
 const valid=p&&q&&[...p.slice(0,3),...q.slice(0,3)].every(Number.isFinite)&&Math.min(p[2],q[2])>=minConfidence&&Math.hypot(q[0]-p[0],q[1]-p[1])>1e-6;
 const base=parent?world[parent]:0;
 if(!valid){missing.push(name);if(!(name in previous))throw Error("First frame must contain confident joints: "+name)}
 const raw=valid?Math.atan2(p[1]-q[1],q[0]-p[0])*180/Math.PI-base:previous[name];
 const angle=name in previous?previous[name]+((raw-previous[name]+180)%360+360)%360-180:raw;
 previous[name]=angle;world[name]=base+angle;if(!(name in rest))rest[name]=angle;local[name]=angle-rest[name];
 }
 return {time:f.time-frames[0].time,local,missing};
 });
 return {rest,frames:result};
}
export function rotationTracks(solved){return Object.fromEntries(Object.keys(solved.rest).map(name=>[name,{rotate:solved.frames.map(f=>({time:f.time,value:f.local[name]}))}]))}
