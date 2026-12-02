// WizardHtml.cs — Trang commissioning wizard (client-side). CLEAN-ROOM Red-Blue.
namespace RbCabinetHost;

internal static class WizardHtml
{
    public const string Page = """
<!doctype html><html><head><meta charset=utf-8><title>rb commissioning wizard</title>
<style>body{font:14px system-ui;margin:16px;background:#0b0f14;color:#dce3ea;max-width:900px}
h1{font-size:18px}.step{border:1px solid #2a3340;border-radius:6px;padding:10px;margin:8px 0;background:#121923}
.step.done{border-color:#5fd38a}.t{font-weight:bold}.d{color:#8aa0b4;margin:4px 0}
input[type=text]{background:#0b0f14;color:#dce3ea;border:1px solid #2a3340;border-radius:4px;padding:3px;width:60%}
button{background:#1a2430;color:#dce3ea;border:1px solid #2a3340;border-radius:4px;cursor:pointer;padding:4px 10px;margin:2px}
button.p{background:#2d6cdf;border-color:#2d6cdf}#lang{float:right}.sel{background:#2d6cdf!important}
pre{background:#0b0f14;padding:6px;border-radius:4px;white-space:pre-wrap}.ok{color:#5fd38a}.no{color:#e0776a}</style></head><body>
<div id=lang></div><h1 data-i18n=title></h1>
<div class=d data-i18n=warn></div>
<div id=steps></div>
<button class=p onclick=save() data-i18n=save></button> <button onclick=load() data-i18n=load></button>
<span id=msg class=k></span>
<script>
const I18N={vi:{_n:"Tiếng Việt",title:"rb — Commissioning Wizard (nghiệm thu trạm)",warn:"⚠ CHỈ trên RIG có E-STOP. Self-test là MOCK; chạy thật qua SafetyGuard.",save:"Lưu tiến độ",load:"Nạp",done:"xong",note:"ghi chú…",run:"Chạy self-test",saved:"đã lưu"},
 en:{_n:"English",title:"rb — Commissioning Wizard (station acceptance)",warn:"⚠ RIG with E-STOP only. Self-test is MOCK; real runs go through SafetyGuard.",save:"Save progress",load:"Load",done:"done",note:"note…",run:"Run self-test",saved:"saved"}};
const STEPS=[
 {vi:"1. Self-test thiết bị",en:"1. Device self-test",dvi:"Kiểm E-STOP/DO/CANET/guard trước khi chạy.",den:"Check E-STOP/DO/CANET/guard first.",selftest:true},
 {vi:"2. E-STOP guard",en:"2. E-STOP guard",dvi:"Nhả E-STOP → phải TRIP (32 DO về 0). Đóng + ARM → mới cho ghi.",den:"Release E-STOP → must TRIP (32 DO=0). Close + ARM → writes allowed."},
 {vi:"3. Relay / DO",en:"3. Relay / DO",dvi:"WakeBms(ch) → đo BMS+/KL15 đúng kênh; DropChannel → về 0.",den:"WakeBms(ch) → measure BMS+/KL15; DropChannel → 0."},
 {vi:"4. Bơm BMS (vượt E52)",en:"4. Pump BMS (beat E52)",dvi:"Nạp hồ sơ VF3 CKD, bơm 15 ID → 0x1004 thoát −1, không bit 51.",den:"Load VF3 CKD profile, pump 15 IDs → 0x1004 leaves −1, no bit 51."},
 {vi:"5. Chuỗi Start + vào bước",en:"5. Start sequence + step",dvi:"Orchestrator → FileStart → vào bước, sạc CC 52A cắt SOC 31%.",den:"Orchestrator → FileStart → enter step, CC 52A cut at SOC 31%."},
 {vi:"6. Chốt 5 điểm ĐỐI CHIẾU driver",en:"6. Confirm 5 driver points",dvi:"COM5 query, DWST5 reg, CANET frame, Victor SCPI, PCI-1734 + Instructions.ins.",den:"COM5 query, DWST5 reg, CANET frame, Victor SCPI, PCI-1734 + Instructions.ins."}];
let lang=localStorage.getItem('wz_lang')||'vi';if(!I18N[lang])lang='vi';let state={};
const t=k=>(I18N[lang]&&I18N[lang][k])||I18N.en[k]||k;
function buildLang(){let h='';for(const c in I18N)h+=`<button class="${c===lang?'sel':''}" onclick="setLang('${c}')">${I18N[c]._n}</button>`;document.getElementById('lang').innerHTML=h;}
function setLang(c){lang=c;try{localStorage.setItem('wz_lang',c)}catch(e){}buildLang();applyStatic();render();}
function applyStatic(){document.querySelectorAll('[data-i18n]').forEach(e=>e.textContent=t(e.dataset.i18n));}
function render(){let h='';STEPS.forEach((s,i)=>{let st=state[i]||{};
 h+=`<div class="step${st.done?' done':''}"><div class=t>${lang==='vi'?s.vi:s.en}</div><div class=d>${lang==='vi'?s.dvi:s.den}</div>
  <label><input type=checkbox ${st.done?'checked':''} onchange="chk(${i},this.checked)"> ${t('done')}</label>
  <input type=text placeholder="${t('note')}" value="${(st.note||'').replace(/"/g,'&quot;')}" onchange="note(${i},this.value)">
  ${s.selftest?`<button onclick="runST(${i})">${t('run')}</button><pre id=st${i}></pre>`:''}</div>`;});
 document.getElementById('steps').innerHTML=h;}
function chk(i,v){state[i]=state[i]||{};state[i].done=v;render();}
function note(i,v){state[i]=state[i]||{};state[i].note=v;}
async function runST(i){let r=await fetch('/api/selftest',{method:'POST'});let j=await r.json();
 document.getElementById('st'+i).innerHTML=j.checks.map(c=>`<span class="${c.ok?'ok':'no'}">[${c.ok?'OK':'FAIL'}] ${c.device}: ${c.note}</span>`).join('\n');
 if(j.allOk){state[i]=state[i]||{};state[i].done=true;render();}}
async function save(){await fetch('/api/wizard-save?name=rig1',{method:'POST',body:JSON.stringify(state)});msg(t('saved'),true);}
async function load(){let r=await fetch('/api/wizard-load?name=rig1');state=await r.json()||{};render();msg('ok',true);}
function msg(s,ok){let e=document.getElementById('msg');e.textContent=s;e.className=ok?'ok':'no';}
buildLang();applyStatic();render();
</script></body></html>
""";
}
