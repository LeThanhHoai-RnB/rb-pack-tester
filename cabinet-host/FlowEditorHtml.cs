// FlowEditorHtml.cs — Trang soạn quy trình (client-side). CLEAN-ROOM Red-Blue. Tách khỏi FlowEditor.cs cho gọn.
namespace RbCabinetHost;

internal static class FlowEditorHtml
{
    public const string Page = """
<!doctype html><html><head><meta charset=utf-8><title>rb flow editor</title>
<style>body{font:14px system-ui;margin:16px;background:#0b0f14;color:#dce3ea}
h1{font-size:18px}table{border-collapse:collapse;width:100%;margin:8px 0}td,th{border:1px solid #2a3340;padding:4px 6px;vertical-align:top}
input,select,textarea{background:#121923;color:#dce3ea;border:1px solid #2a3340;border-radius:4px;padding:3px}
input[type=number]{width:70px}textarea{width:98%;min-height:42px;font:12px monospace}
button{background:#1a2430;color:#dce3ea;border:1px solid #2a3340;border-radius:4px;cursor:pointer;padding:4px 10px;margin:2px}
button.p{background:#2d6cdf;border-color:#2d6cdf}#lang{float:right}.sel{background:#2d6cdf!important;border-color:#2d6cdf!important}
pre{background:#121923;padding:8px;border-radius:6px;white-space:pre-wrap;max-height:220px;overflow:auto}
.k{color:#8aa0b4}.ok{color:#5fd38a}.no{color:#e0776a}</style></head><body>
<div id=lang></div>
<h1 data-i18n=title></h1>
<div><span data-i18n=flowname></span>: <input id=fname value=my-flow>
 <select id=loadsel></select> <button onclick=loadFlow() data-i18n=load></button>
 <button class=p onclick=saveFlow() data-i18n=save></button>
 <button onclick=validate() data-i18n=validate></button>
 <span id=msg class=k></span></div>
<table id=tbl></table>
<button onclick="addStep()" data-i18n=addstep></button>
<div style=display:flex;gap:12px>
<div style=flex:1><div class=k data-i18n=jsonlbl></div><pre id=json></pre></div>
<div style=flex:1><div class=k data-i18n=resultlbl></div><pre id=result></pre></div>
</div>
<script>
const I18N={vi:{_n:"Tiếng Việt",title:"rb — Soạn quy trình test",flowname:"Tên quy trình",load:"Nạp",save:"Lưu",validate:"Kiểm (dry-run)",addstep:"+ Thêm bước",
 jsonlbl:"JSON (dùng với --flow):",resultlbl:"Kết quả mô phỏng:",h_name:"Tên",h_mode:"Chế độ",h_sp:"Setpoint",h_cut:"Điều kiện cắt (mỗi dòng: type ≥/≤ value action[Next/Stop/JumpTo n])",h_act:"",up:"↑",dn:"↓",del:"xoá",saved:"đã lưu",err:"lỗi"},
 en:{_n:"English",title:"rb — Test Flow Editor",flowname:"Flow name",load:"Load",save:"Save",validate:"Validate (dry-run)",addstep:"+ Add step",
 jsonlbl:"JSON (use with --flow):",resultlbl:"Dry-run result:",h_name:"Name",h_mode:"Mode",h_sp:"Setpoint",h_cut:"Cutoffs (one per line: type >=/<= value action[Next/Stop/JumpTo n])",h_act:"",up:"↑",dn:"↓",del:"del",saved:"saved",err:"error"}};
let lang=localStorage.getItem('fl_lang')||'vi';if(!I18N[lang])lang='vi';
const t=k=>(I18N[lang]&&I18N[lang][k])||I18N.en[k]||k;
const MODES=["Rest","CC","CV","CP","CR","CCCV","Loop"];
let steps=[{name:"Charge",mode:"CC",val:52,cut:"Soc >= 31 Next"},{name:"Rest",mode:"Rest",val:0,cut:"Time >= 300 Next"},{name:"Discharge",mode:"CC",val:-52,cut:"Soc <= 25 Stop"}];
function buildLang(){let h='';for(const c in I18N)h+=`<button class="${c===lang?'sel':''}" onclick="setLang('${c}')">${I18N[c]._n}</button>`;lang_div().innerHTML=h;}
function lang_div(){return document.getElementById('lang');}
function setLang(c){lang=c;try{localStorage.setItem('fl_lang',c)}catch(e){}buildLang();applyStatic();render();}
function applyStatic(){document.querySelectorAll('[data-i18n]').forEach(e=>e.textContent=t(e.dataset.i18n));}
function render(){
 let h=`<tr><th>#<th>${t('h_name')}<th>${t('h_mode')}<th>${t('h_sp')}<th>${t('h_cut')}<th></tr>`;
 steps.forEach((s,i)=>{
  let spCell = s.mode==='Loop'
   ? `→<input type=number value="${s.loopStart||1}" onchange="upd(${i},'loopStart',this.value)" title=start> ×<input type=number value="${s.loopCount||1}" onchange="upd(${i},'loopCount',this.value)">`
   : `<input type=number value="${s.val||0}" onchange="upd(${i},'val',this.value)">`;
  h+=`<tr><td>${i+1}<td><input value="${s.name||''}" onchange="upd(${i},'name',this.value)">
   <td><select onchange="upd(${i},'mode',this.value)">${MODES.map(m=>`<option ${m===s.mode?'selected':''}>${m}</option>`).join('')}</select>
   <td>${spCell}
   <td><textarea onchange="upd(${i},'cut',this.value)">${s.mode==='Loop'?'':(s.cut||'')}</textarea>
   <td><button onclick="mv(${i},-1)">${t('up')}</button><button onclick="mv(${i},1)">${t('dn')}</button><button class=no onclick="del(${i})">${t('del')}</button></tr>`;
 });
 document.getElementById('tbl').innerHTML=h;
 document.getElementById('json').textContent=JSON.stringify(buildFlow(),null,1);
}
function upd(i,k,v){steps[i][k]=(k==='val'||k==='loopStart'||k==='loopCount')?parseFloat(v):v;render();}
function mv(i,d){let j=i+d;if(j<0||j>=steps.length)return;[steps[i],steps[j]]=[steps[j],steps[i]];render();}
function del(i){steps.splice(i,1);render();}
function addStep(){steps.push({name:"Step",mode:"Rest",val:0,cut:"Time >= 60 Next"});render();}
function parseCut(txt){return (txt||'').split('\n').map(l=>l.trim()).filter(Boolean).map(l=>{
 let p=l.split(/\s+/);let cmp=p[1]==='<='||p[1]==='Le'?'Le':'Ge';let o={type:p[0],cmp,value:parseFloat(p[2])||0,action:p[3]||'Next'};
 if(o.action==='JumpTo')o.jumpTo=parseInt(p[4])||1;return o;});}
function buildFlow(){return {name:document.getElementById('fname').value,steps:steps.map(s=>{
 let o={name:s.name,mode:s.mode};
 if(s.mode==='Loop'){o.loopStart=s.loopStart||1;o.loopCount=s.loopCount||1;}
 else{if(s.mode==='CV')o.voltage=s.val;else if(s.mode==='CP'||s.mode==='CR')o.power=s.val;else o.current=s.val;o.cutoffs=parseCut(s.cut);}
 return o;})};}
async function saveFlow(){let n=document.getElementById('fname').value;
 let r=await fetch('/api/flow?name='+encodeURIComponent(n),{method:'POST',body:JSON.stringify(buildFlow())});
 let j=await r.json();msg(r.ok?`${t('saved')}: ${n} (${j.steps} steps)`:`${t('err')}: ${j.error}`,r.ok);loadList();}
async function validate(){let r=await fetch('/api/validate',{method:'POST',body:JSON.stringify(buildFlow())});let j=await r.json();
 document.getElementById('result').textContent=JSON.stringify(j,null,1);msg('state='+(j.state||j.error),j.state==='Complete');}
async function loadList(){let r=await fetch('/api/flows');let names=await r.json();
 document.getElementById('loadsel').innerHTML='<option value="">—</option>'+names.map(n=>`<option>${n}</option>`).join('');}
async function loadFlow(){let n=document.getElementById('loadsel').value;if(!n)return;let r=await fetch('/api/flow?name='+encodeURIComponent(n));let f=await r.json();
 document.getElementById('fname').value=f.name||n;
 steps=(f.steps||[]).map(s=>({name:s.name,mode:s.mode,val:s.current??s.voltage??s.power??0,loopStart:s.loopStart,loopCount:s.loopCount,
  cut:(s.cutoffs||[]).map(c=>`${c.type} ${c.cmp==='Le'?'<=':'>='} ${c.value} ${c.action}${c.action==='JumpTo'?' '+(c.jumpTo||1):''}`).join('\n')}));render();}
function msg(s,ok){let e=document.getElementById('msg');e.textContent=s;e.className=ok?'ok':'no';}
buildLang();applyStatic();render();loadList();
</script></body></html>
""";
}
