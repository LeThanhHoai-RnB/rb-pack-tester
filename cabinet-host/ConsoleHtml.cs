// ConsoleHtml.cs — Trang đơn (SPA) của console RB: điều hướng + 7 trang, song ngữ VI/EN. CLEAN-ROOM Red-Blue.
namespace RbCabinetHost;

public static class ConsoleHtml
{
    public const string Page = """
<!doctype html><html lang=vi><head><meta charset=utf-8><meta name=viewport content="width=device-width,initial-scale=1">
<title>RB Pack Tester</title>
<style>
:root{--bg:#0b0f14;--panel:#121923;--panel2:#18212d;--line:#263243;--txt:#dce3ea;--mut:#8aa0b4;--acc:#2d6cdf;--ok:#3fbf7f;--warn:#e0a84a;--bad:#e0776a}
*{box-sizing:border-box}
body{margin:0;font:14px/1.45 system-ui,"Segoe UI",sans-serif;background:var(--bg);color:var(--txt);display:flex;min-height:100vh}
nav{width:208px;flex:none;background:var(--panel);border-right:1px solid var(--line);padding:14px 10px;display:flex;flex-direction:column;gap:2px}
nav .brand{font-weight:700;font-size:16px;padding:4px 8px 12px}
nav .brand small{display:block;font-weight:400;color:var(--mut);font-size:12px}
nav a{display:block;padding:8px 10px;border-radius:6px;color:var(--txt);text-decoration:none;cursor:pointer}
nav a:hover{background:var(--panel2)} nav a.sel{background:var(--acc);color:#fff}
nav .sp{flex:1} #lang{display:flex;gap:4px;padding:6px 4px}
button,select,input,textarea{font:inherit;color:var(--txt);background:var(--panel2);border:1px solid var(--line);border-radius:6px;padding:5px 9px}
select,input{max-width:100%} .card .row select{width:100%}
button{cursor:pointer} button:hover{border-color:var(--acc)} button.pri{background:var(--acc);border-color:var(--acc);color:#fff}
button.danger{color:var(--bad)} button.sel{background:var(--acc);border-color:var(--acc);color:#fff} button:disabled{opacity:.45;cursor:default}
textarea{width:100%;font-family:ui-monospace,Consolas,monospace;font-size:12.5px}
main{flex:1;min-width:0;padding:18px 22px 40px}
h1{font-size:19px;margin:0 0 4px} .sub{color:var(--mut);margin:0 0 14px}
.banner{background:#2a2110;border:1px solid #6b5420;color:#f0d28a;border-radius:8px;padding:8px 12px;margin:0 0 14px}
.grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(250px,1fr));gap:12px}
.card{background:var(--panel);border:1px solid var(--line);border-radius:10px;padding:12px 14px}
.card h3{margin:0 0 8px;font-size:15px;display:flex;justify-content:space-between;align-items:center}
.kv{display:grid;grid-template-columns:auto 1fr;gap:2px 12px} .kv span:nth-child(odd){color:var(--mut)}
.big{font-size:22px;font-weight:600;font-variant-numeric:tabular-nums}
.tag{display:inline-block;white-space:nowrap;border-radius:999px;padding:1px 9px;font-size:12px;border:1px solid var(--line);color:var(--mut)}
.tag.ok{color:var(--ok);border-color:#1f5c40} .tag.bad{color:var(--bad);border-color:#6a2c26} .tag.warn{color:var(--warn);border-color:#6b5420} .tag.run{color:#7fb0ff;border-color:#27447a}
.bar{height:6px;background:var(--panel2);border-radius:3px;overflow:hidden;margin:6px 0} .bar i{display:block;height:100%;background:var(--acc)}
.tw{overflow-x:auto} table{border-collapse:collapse;width:100%} th,td{border-bottom:1px solid var(--line);padding:6px 10px;text-align:left;vertical-align:top}
th{color:var(--mut);font-weight:500;white-space:nowrap} tr.click{cursor:pointer} tr.click:hover{background:var(--panel)}
.row{display:flex;flex-wrap:wrap;gap:8px;align-items:center;margin:0 0 10px} .mut{color:var(--mut)} .ok{color:var(--ok)} .bad{color:var(--bad)}
pre{background:var(--panel);border:1px solid var(--line);border-radius:8px;padding:10px;white-space:pre-wrap;overflow-wrap:anywhere;margin:6px 0;font-size:12.5px;max-height:340px;overflow:auto}
.two{display:grid;grid-template-columns:1fr 1fr;gap:14px} .step{margin:0 0 10px} .step.done{border-color:#1f5c40}
@media(max-width:820px){body{flex-direction:column}nav{width:auto;flex-direction:row;overflow-x:auto;border-right:0;border-bottom:1px solid var(--line);padding:8px}
 nav .brand{padding:6px 10px;white-space:nowrap} nav .brand small{display:none} nav a{white-space:nowrap} nav .sp{display:none} main{padding:14px 16px 30px} .two{grid-template-columns:1fr}}
</style></head><body>
<nav><div class=brand>RB Pack Tester<small id=brandsub></small></div><div id=menu style="display:contents"></div><div class=sp></div><div id=lang></div></nav>
<main id=main></main>
<script>
const L={vi:{_n:"Tiếng Việt",sub:"trạm test pack A9",
 m_over:"Tổng quan",m_chan:"Kênh",m_flow:"Quy trình",m_his:"Lịch sử",m_dev:"Thiết bị",m_wiz:"Nghiệm thu",m_stat:"Trạng thái phần mềm",
 simBanner:"MÔ PHỎNG trên PC — console này không điều khiển phần cứng. Lệnh năng lượng thật chỉ chạy qua các lệnh --rig-* có E-STOP.",
 over_t:"Tổng quan trạm",over_s:"4 kênh và thiết bị ngoại vi",chan_t:"Kênh — chạy mô phỏng",chan_s:"Chọn quy trình rồi chạy thử trên mô hình pin 52 Ah; kết quả ghi vào Lịch sử.",
 flow_t:"Soạn quy trình test",flow_s:"Bước, setpoint và điều kiện cắt. Mỗi dòng cắt: Loại ≥/≤ giá trị Hành động (Next / Stop / JumpTo n).",
 his_t:"Lịch sử chạy",his_s:"Bấm một dòng để xem đồ thị, bất thường và báo cáo.",dev_t:"Thiết bị",dev_s:"Kiểm kết nối chỉ-đọc (thử TCP, *IDN?). Không mở card DO, không phát CAN.",
 wiz_t:"Nghiệm thu trạm",wiz_s:"Danh mục bring-up trên rig. Self-test ở đây chạy trên thiết bị giả lập.",stat_t:"Trạng thái phần mềm",stat_s:"Mức kiểm chứng của từng phần.",
 ch:"Kênh",status:"Trạng thái",step:"Bước",flow:"Quy trình",model:"Model",barcode:"Mã vạch",run:"Chạy mô phỏng",stop:"Dừng",def:"(mặc định: CC 52 A tới SOC 31 % → nghỉ)",
 s_Idle:"Rảnh",s_Running:"Đang chạy",s_Pass:"Đạt",s_Fail:"Không đạt",s_Stopped:"Đã dừng",
 name:"Tên",mode:"Chế độ",sp:"Setpoint (A / V / W · Loop: từ bước)",volt:"Áp CV (V) · Loop: số lần",cut:"Điều kiện cắt",add:"+ Thêm bước",save:"Lưu",load:"Nạp",val:"Chạy thử (dry-run)",fname:"Tên quy trình",json:"JSON",result:"Kết quả chạy thử",saved:"Đã lưu",del:"xoá",
 time:"Bắt đầu",res:"Kết quả",samples:"Mẫu",none:"Chưa có lần chạy nào. Vào trang Kênh để chạy mô phỏng.",anom:"Bất thường",noanom:"Không phát hiện bất thường.",report:"Báo cáo",back:"← Danh sách",csv:"File mẫu",
 dname:"Thiết bị",addr:"Địa chỉ",role:"Vai trò",state:"Kết quả kiểm",refresh:"Kiểm lại",reach:"Kết nối được",unreach:"Không kết nối",nocheck:"Không kiểm",checked:"Kiểm lúc",
 selftest:"Chạy self-test (giả lập)",done:"xong",note:"ghi chú…",saveprog:"Lưu tiến độ",loadprog:"Nạp tiến độ",
 w1:"Self-test thiết bị",w1d:"Kiểm E-STOP / DO / CAN / guard trước khi chạy.",w2:"E-STOP",w2d:"Nhấn E-STOP → toàn bộ 32 DO về 0. Nhả + ARM → mới cho ghi.",
 w3:"Relay / DO",w3d:"Đóng BMS+ / KL15 đúng kênh, đo 12 V tại đầu nối BMS; nhả → về 0.",w4:"Kết nối BMS",w4d:"Crash → BMS+ → 1,5 s → KL15 → rest-bus; BMS phải gửi khung trạng thái 0x215.",
 w5:"Chuỗi Start",w5d:"Cách điện → xả R1 → nạp C1 → HV On → nạp recipe → khởi động.",w6:"Chốt điểm đối chiếu driver",w6d:"Khung CANET, lệnh khởi động, tham số bước, cắt SOC, bảng thanh ghi DWST5.",
 lv_hw:"Đã chạy trên phần cứng",lv_sim:"Mới mô phỏng / selftest",lv_wait:"Chờ đặc tả hoặc thiết bị",lv_todo:"Chưa làm",area:"Mảng",item:"Hạng mục",level:"Mức",err:"Lỗi"},
en:{_n:"English",sub:"A9 pack test station",
 m_over:"Overview",m_chan:"Channels",m_flow:"Test flows",m_his:"History",m_dev:"Devices",m_wiz:"Commissioning",m_stat:"Software status",
 simBanner:"PC SIMULATION — this console does not drive hardware. Real energy commands only run through the --rig-* commands with E-STOP.",
 over_t:"Station overview",over_s:"4 channels and peripherals",chan_t:"Channels — simulated run",chan_s:"Pick a flow and run it on a 52 Ah battery model; results go to History.",
 flow_t:"Test flow editor",flow_s:"Steps, setpoints and cutoffs. One cutoff per line: Type >=/<= value Action (Next / Stop / JumpTo n).",
 his_t:"Run history",his_s:"Click a row for chart, anomalies and report.",dev_t:"Devices",dev_s:"Read-only connectivity checks (TCP, *IDN?). Never opens the DO card or sends CAN.",
 wiz_t:"Station commissioning",wiz_s:"Rig bring-up checklist. The self-test here runs on mock devices.",stat_t:"Software status",stat_s:"How far each part has been verified.",
 ch:"Channel",status:"Status",step:"Step",flow:"Flow",model:"Model",barcode:"Barcode",run:"Run simulation",stop:"Stop",def:"(default: CC 52 A to SOC 31 % → rest)",
 s_Idle:"Idle",s_Running:"Running",s_Pass:"Pass",s_Fail:"Fail",s_Stopped:"Stopped",
 name:"Name",mode:"Mode",sp:"Setpoint (A / V / W · Loop: from step)",volt:"CV voltage (V) · Loop: count",cut:"Cutoffs",add:"+ Add step",save:"Save",load:"Load",val:"Dry-run",fname:"Flow name",json:"JSON",result:"Dry-run result",saved:"Saved",del:"del",
 time:"Started",res:"Result",samples:"Samples",none:"No runs yet. Go to Channels to run a simulation.",anom:"Anomalies",noanom:"No anomalies detected.",report:"Report",back:"← List",csv:"Sample file",
 dname:"Device",addr:"Address",role:"Role",state:"Check result",refresh:"Check again",reach:"Reachable",unreach:"Not reachable",nocheck:"Not checked",checked:"Checked at",
 selftest:"Run self-test (mock)",done:"done",note:"note…",saveprog:"Save progress",loadprog:"Load progress",
 w1:"Device self-test",w1d:"Check E-STOP / DO / CAN / guard before running.",w2:"E-STOP",w2d:"Press E-STOP → all 32 DO go to 0. Release + ARM → writes allowed.",
 w3:"Relays / DO",w3d:"Close BMS+ / KL15 on the right channel, measure 12 V at the BMS connector; release → 0.",w4:"BMS connection",w4d:"Crash → BMS+ → 1.5 s → KL15 → rest-bus; BMS must send status frame 0x215.",
 w5:"Start sequence",w5d:"Insulation → R1 discharge → C1 precharge → HV On → load recipe → start.",w6:"Confirm driver reference points",w6d:"CANET frame, start command, step parameters, SOC cutoff, DWST5 register map.",
 lv_hw:"Run on real hardware",lv_sim:"Simulation / self-test only",lv_wait:"Waiting for spec or device",lv_todo:"Not done",area:"Area",item:"Item",level:"Level",err:"Error"}};
let lang=new URLSearchParams(location.search).get('lang')||(()=>{try{return localStorage.getItem('lang')}catch(e){return null}})()||'vi'; if(!L[lang])lang='vi';
const t=k=>(L[lang][k]??L.vi[k]??k), $=s=>document.querySelector(s), esc=s=>String(s??'').replace(/[&<>"]/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;'}[c]));
const PAGES=['over','chan','flow','his','dev','wiz','stat']; let page=(location.hash||'#over').slice(1); if(!PAGES.includes(page))page='over';
let timer=null; const api=async(p,o)=>{const r=await fetch(p,o);const x=await r.json().catch(()=>({error:'bad json'}));if(!r.ok)throw new Error(x.error||r.status);return x};
const post=(p,b)=>api(p,{method:'POST',body:typeof b==='string'?b:JSON.stringify(b)});
function nav(){$('#brandsub').textContent=t('sub');$('#menu').innerHTML=PAGES.map(p=>`<a data-p="${p}" class="${p===page?'sel':''}">${t('m_'+p)}</a>`).join('');
 document.querySelectorAll('#menu a').forEach(a=>a.onclick=()=>go(a.dataset.p));
 $('#lang').innerHTML=Object.keys(L).map(c=>`<button data-l="${c}" class="${c===lang?'sel':''}">${L[c]._n}</button>`).join('');
 document.querySelectorAll('#lang button').forEach(b=>b.onclick=()=>{lang=b.dataset.l;try{localStorage.setItem('lang',lang)}catch(e){}document.documentElement.lang=lang;nav();render()});}
function go(p){page=p;location.hash=p;hisSel=null;nav();render()}
function head(k){return `<h1>${t(k+'_t')}</h1><p class=sub>${t(k+'_s')}</p>`}
function render(){clearInterval(timer);timer=null;({over:pOver,chan:pChan,flow:pFlow,his:pHis,dev:pDev,wiz:pWiz,stat:pStat})[page]()}
function spark(a,col,w=220,h=42){if(!a||a.length<2)return'';const mn=Math.min(...a),mx=Math.max(...a),rg=mx-mn||1;
 return `<svg viewBox="0 0 ${w} ${h}" width=100% height=${h} preserveAspectRatio=none><polyline fill=none stroke="${col}" stroke-width=1.6 points="${a.map((v,i)=>`${(i/(a.length-1)*w).toFixed(1)},${(h-2-(v-mn)/rg*(h-4)).toFixed(1)}`).join(' ')}"/></svg>`}
const resTag=r=>{const k={pass:'Pass',fail:'Fail',stopped:'Stopped',running:'Running'}[String(r||'').toLowerCase()];return k?stTag(k):esc(r)};
const stTag=s=>`<span class="tag ${s==='Running'?'run':s==='Pass'?'ok':s==='Fail'?'bad':s==='Stopped'?'warn':''}">${t('s_'+s)}</span>`;

/* ── Tổng quan ── */
async function pOver(){$('#main').innerHTML=head('over')+`<div class=banner>${t('simBanner')}</div><div class=grid id=cards></div><h1 style="margin-top:22px">${t('m_dev')}</h1><div id=devsum class=row></div>`;
 const tick=async()=>{try{const s=await api('/api/channels');$('#cards').innerHTML=s.channels.map(c=>`<div class=card><h3>${t('ch')} ${c.Ch} ${stTag(c.Status)}</h3>
  <div class=big>${c.V.toFixed(1)} V · ${c.I.toFixed(1)} A</div><div class=bar><i style="width:${c.Soc.toFixed(0)}%"></i></div>
  <div class=kv><span>SOC</span><span>${c.Soc.toFixed(1)} %</span><span>T</span><span>${c.T.toFixed(1)} °C</span><span>${t('step')}</span><span>${esc(c.Step)}</span><span>${t('flow')}</span><span>${esc(c.Flow||'—')}</span></div>${spark(c.VHist,'#3fbf7f')}</div>`).join('')}catch(e){}};
 tick();timer=setInterval(tick,1000);
 try{const d=await api('/api/devices');$('#devsum').innerHTML=d.devices.map(x=>`<span class="tag ${x.check==='none'?'':x.ok?'ok':'bad'}">${esc(x.name)}: ${x.check==='none'?t('nocheck'):x.ok?t('reach'):t('unreach')}</span>`).join('')}catch(e){$('#devsum').textContent=t('err')+': '+e.message}}

/* ── Kênh (mô phỏng) ── */
async function pChan(){let flows=[];try{flows=await api('/api/flows')}catch(e){}
 $('#main').innerHTML=head('chan')+`<div class=banner>${t('simBanner')}</div><div class=grid id=cc></div>`;
 const draw=s=>{$('#cc').innerHTML=s.channels.map(c=>{const run=c.Status==='Running';return `<div class=card><h3>${t('ch')} ${c.Ch} ${stTag(c.Status)}</h3>
  <div class=kv style="margin-bottom:8px"><span>V / A</span><span>${c.V.toFixed(1)} V · ${c.I.toFixed(1)} A</span><span>SOC</span><span>${c.Soc.toFixed(1)} %</span><span>${t('step')}</span><span>${esc(c.Step)}</span></div>
  <div class=bar><i style="width:${c.Soc.toFixed(0)}%"></i></div>
  <div class=row><select id=f${c.Ch} ${run?'disabled':''}><option value="">${t('def')}</option>${flows.map(f=>`<option ${f===c.Flow?'selected':''}>${esc(f)}</option>`).join('')}</select></div>
  <div class=row><input id=m${c.Ch} value="${esc(c.Model||'VF3 CKD')}" size=10 placeholder="${t('model')}" ${run?'disabled':''}><input id=b${c.Ch} value="${esc(c.BarCode||'')}" size=14 placeholder="${t('barcode')}" ${run?'disabled':''}></div>
  <div class=row><button class=pri data-run=${c.Ch} ${run?'disabled':''}>${t('run')}</button><button class=danger data-stop=${c.Ch} ${run?'':'disabled'}>${t('stop')}</button></div>
  <div class=mut>${esc(c.Note||'')}</div></div>`}).join('');
  document.querySelectorAll('[data-run]').forEach(b=>b.onclick=async()=>{const n=+b.dataset.run;try{await post('/api/sim/start',{channel:n,flow:$('#f'+n).value,model:$('#m'+n).value,barcode:$('#b'+n).value})}catch(e){alert(e.message)}force=true;tick()});
  document.querySelectorAll('[data-stop]').forEach(b=>b.onclick=async()=>{await post('/api/sim/stop',{channel:+b.dataset.stop});force=true;tick()})};
 let last='',force=true;const tick=async()=>{try{const s=await api('/api/channels');const sig=s.channels.map(c=>c.Status).join();
  const busy=document.activeElement&&['INPUT','SELECT'].includes(document.activeElement.tagName);
  if(force||(!busy&&(sig!==last||sig.includes('Running')))){draw(s);last=sig;force=false}}catch(e){}};
 tick();timer=setInterval(tick,1000)}

/* ── Quy trình ── */
const MODES=['Rest','CC','CV','CP','CR','CCCV','PackCccv','Cpcv','Pulse','Dcir','Loop'], TWO=['CCCV','PackCccv','Cpcv','Loop'];
const lc=o=>Array.isArray(o)?o.map(lc):(o&&typeof o==='object')?Object.fromEntries(Object.entries(o).map(([k,v])=>[k[0].toLowerCase()+k.slice(1),lc(v)])):o;
let fl={name:'my-flow',steps:[{name:'Charge',mode:'CC',sp:52,volt:0,cut:'Soc >= 31 Next'},{name:'Rest',mode:'Rest',sp:0,volt:0,cut:'Time >= 300 Next'},{name:'Discharge',mode:'CC',sp:-52,volt:0,cut:'Soc <= 25 Stop'}]};
function cutsOf(txt){return txt.split('\n').map(x=>x.trim()).filter(Boolean).map(l=>{const m=l.match(/^(\w+)\s*(>=|<=|≥|≤)\s*(-?[\d.]+)\s*(next|stop|jumpto)?\s*(\d+)?$/i);if(!m)throw new Error('"'+l+'"');
 const a=(m[4]||'next').toLowerCase();return {type:m[1][0].toUpperCase()+m[1].slice(1),cmp:(m[2]==='>='||m[2]==='≥')?'Ge':'Le',value:+m[3],action:a==='stop'?'Stop':a==='jumpto'?'JumpTo':'Next',jumpTo:+(m[5]||0)}})}
function flowJson(){return {name:fl.name,steps:fl.steps.map(s=>{const o={name:s.name,mode:s.mode,cutoffs:cutsOf(s.cut)};
 if(['CC','CCCV','PackCccv','Pulse','Dcir'].includes(s.mode))o.current=+s.sp; if(s.mode==='CV')o.voltage=+s.sp; if(['CCCV','PackCccv','Cpcv'].includes(s.mode))o.voltage=+s.volt; if(['CP','CR','Cpcv'].includes(s.mode))o.power=+s.sp;
 if(s.mode==='Loop'){o.loopStart=Math.round(+s.sp)||1;o.loopCount=Math.round(+s.volt)||1} return o})}}
function flowFrom(j){j=lc(j);fl={name:j.name||fl.name,steps:(j.steps||[]).map(s=>({name:s.name||'',mode:s.mode||'Rest',sp:s.mode==='Loop'?s.loopStart:s.mode==='CV'?s.voltage:(['CP','CR','Cpcv'].includes(s.mode)?s.power:(s.current||0)),volt:s.mode==='Loop'?s.loopCount:(s.voltage||0),
 cut:(s.cutoffs||[]).map(c=>`${c.type} ${c.cmp==='Le'?'<=':'>='} ${c.value} ${c.action||'Next'}${c.action==='JumpTo'?' '+c.jumpTo:''}`).join('\n')}))}}
async function pFlow(){let names=[];try{names=await api('/api/flows')}catch(e){}
 $('#main').innerHTML=head('flow')+`<div class=row><label>${t('fname')} <input id=fn value="${esc(fl.name)}"></label><select id=fsel><option value="">—</option>${names.map(n=>`<option>${esc(n)}</option>`).join('')}</select>
  <button id=bl>${t('load')}</button><button id=bs class=pri>${t('save')}</button><button id=bv>${t('val')}</button><span id=msg class=mut></span></div>
  <div class=tw><table id=ft></table></div><div class=row style="margin-top:8px"><button id=ba>${t('add')}</button></div>
  <div class=two><div><div class=mut>${t('json')}</div><pre id=fj></pre></div><div><div class=mut>${t('result')}</div><pre id=fr>—</pre></div></div>`;
 const sync=()=>{fl.name=$('#fn').value;document.querySelectorAll('#ft [data-i]').forEach(e=>{fl.steps[+e.dataset.i][e.dataset.k]=e.value});try{$('#fj').textContent=JSON.stringify(flowJson(),null,1);$('#msg').textContent=''}catch(e){$('#fj').textContent=t('err')+': '+e.message}};
 const draw=()=>{$('#ft').innerHTML=`<tr><th>#<th>${t('name')}<th>${t('mode')}<th>${t('sp')}<th>${t('volt')}<th>${t('cut')}<th></tr>`+fl.steps.map((s,i)=>`<tr><td>${i+1}<td><input data-i=${i} data-k=name value="${esc(s.name)}" size=12>
  <td><select data-i=${i} data-k=mode>${MODES.map(m=>`<option ${m===s.mode?'selected':''}>${m}</option>`).join('')}</select><td><input data-i=${i} data-k=sp type=number step=any value="${s.sp}" style="width:90px">
  <td><input data-i=${i} data-k=volt type=number step=any value="${s.volt}" style="width:90px" ${TWO.includes(s.mode)?'':'disabled'}><td style="min-width:240px"><textarea data-i=${i} data-k=cut rows=2>${esc(s.cut)}</textarea>
  <td style="white-space:nowrap"><button data-up=${i}>↑</button> <button data-dn=${i}>↓</button> <button class=danger data-del=${i}>${t('del')}</button></tr>`).join('');
  document.querySelectorAll('#ft [data-i]').forEach(e=>e.oninput=()=>{sync();if(e.dataset.k==='mode')draw()});
  const mv=(i,d)=>{sync();const j=i+d;if(j<0||j>=fl.steps.length)return;[fl.steps[i],fl.steps[j]]=[fl.steps[j],fl.steps[i]];draw()};
  document.querySelectorAll('[data-up]').forEach(b=>b.onclick=()=>mv(+b.dataset.up,-1));document.querySelectorAll('[data-dn]').forEach(b=>b.onclick=()=>mv(+b.dataset.dn,1));
  document.querySelectorAll('[data-del]').forEach(b=>b.onclick=()=>{sync();fl.steps.splice(+b.dataset.del,1);draw()});sync()};
 $('#fn').oninput=sync;$('#ba').onclick=()=>{sync();fl.steps.push({name:'Step',mode:'Rest',sp:0,volt:0,cut:'Time >= 60 Next'});draw()};
 $('#bs').onclick=async()=>{sync();try{const r=await post('/api/flow?name='+encodeURIComponent(fl.name),flowJson());$('#msg').textContent=t('saved')+': '+r.name;const n=await api('/api/flows');$('#fsel').innerHTML='<option value="">—</option>'+n.map(x=>`<option>${esc(x)}</option>`).join('')}catch(e){$('#msg').textContent=t('err')+': '+e.message}};
 $('#bl').onclick=async()=>{const n=$('#fsel').value;if(!n)return;try{flowFrom(await api('/api/flow?name='+encodeURIComponent(n)));fl.name=n;$('#fn').value=n;draw()}catch(e){$('#msg').textContent=t('err')+': '+e.message}};
 $('#bv').onclick=async()=>{sync();try{const r=await post('/api/validate',flowJson());$('#fr').textContent='state = '+r.state+'\n'+(r.transitions||[]).map(x=>`t=${x.t}s  SOC ${x.soc}%  ${x.note}`).join('\n')}catch(e){$('#fr').textContent=t('err')+': '+e.message}};
 draw()}

/* ── Lịch sử ── */
let hisSel=null;
async function pHis(){if(hisSel)return pRun(hisSel);$('#main').innerHTML=head('his')+`<div class=tw><table id=ht></table></div>`;
 try{const r=await api('/api/runs');$('#ht').innerHTML=r.length?`<tr><th>${t('time')}<th>${t('ch')}<th>${t('model')}<th>${t('flow')}<th>${t('barcode')}<th>${t('res')}<th>${t('samples')}</tr>`+
  r.map(x=>`<tr class=click data-id="${esc(x.Id)}"><td>${esc((x.StartIso||'').replace('T',' ').slice(0,19))}<td>${x.Channel}<td>${esc(x.Model)}<td>${esc(x.Flow)}<td>${esc(x.BarCode||'—')}<td>${resTag(x.Result)}<td>${x.samples}</tr>`).join(''):`<tr><td class=mut>${t('none')}</td></tr>`;
  document.querySelectorAll('#ht tr.click').forEach(tr=>tr.onclick=()=>{hisSel=tr.dataset.id;history.replaceState(null,'','#his:'+hisSel);render()})}catch(e){$('#ht').innerHTML=`<tr><td class=bad>${t('err')}: ${esc(e.message)}</td></tr>`}}
function chart(pts){if(!pts||pts.length<2)return'';const w=760,h=200,pad=6,ser=(k,c)=>{const a=pts.map(p=>p[k]),mn=Math.min(...a),mx=Math.max(...a),rg=mx-mn||1;
  return `<polyline fill=none stroke="${c}" stroke-width=1.6 points="${a.map((v,i)=>`${(pad+i/(a.length-1)*(w-2*pad)).toFixed(1)},${(h-pad-(v-mn)/rg*(h-2*pad)).toFixed(1)}`).join(' ')}"/>`},
  rng=k=>{const a=pts.map(p=>p[k]);return Math.min(...a).toFixed(1)+' … '+Math.max(...a).toFixed(1)};
 return `<svg viewBox="0 0 ${w} ${h}" width=100% style="background:var(--panel);border:1px solid var(--line);border-radius:8px">${ser('v','#3fbf7f')}${ser('soc','#7fb0ff')}${ser('i','#e0a84a')}</svg>
  <div class=row style="margin-top:6px"><span class="tag ok">V: ${rng('v')}</span><span class="tag run">SOC %: ${rng('soc')}</span><span class="tag warn">A: ${rng('i')}</span></div>`}
async function pRun(id){$('#main').innerHTML=`<div class=row><button id=bk>${t('back')}</button></div><div id=rd class=mut>…</div>`;$('#bk').onclick=()=>{hisSel=null;history.replaceState(null,'','#his');render()};
 try{const d=await api('/api/run?id='+encodeURIComponent(id)),r=d.run;$('#rd').className='';$('#rd').innerHTML=`<h1>${esc(r.Model)} · ${t('ch')} ${r.Channel} ${resTag(r.Result)}</h1>
  <p class=sub>${esc(r.Flow)} · ${esc((r.StartIso||'').replace('T',' ').slice(0,19))} → ${esc((r.EndIso||'').replace('T',' ').slice(11,19))} · ${d.count} ${t('samples').toLowerCase()}</p>${chart(d.points)}
  <h3>${t('anom')}</h3>${d.anomalies.length?'<ul>'+d.anomalies.map(a=>`<li class=bad>${esc(a)}</li>`).join('')+'</ul>':`<p class=mut>${t('noanom')}</p>`}
  <h3>${t('report')}</h3><pre>${esc(d.report)}</pre><p class=mut>${t('csv')}: ${esc(d.csv)}</p>`}catch(e){$('#rd').textContent=t('err')+': '+e.message}}

/* ── Thiết bị ── */
async function pDev(){$('#main').innerHTML=head('dev')+`<div class=row><button id=rf>${t('refresh')}</button><span id=at class=mut></span></div><div class=tw><table id=dt></table></div>`;
 const load=async()=>{$('#dt').innerHTML='<tr><td class=mut>…</td></tr>';try{const d=await api('/api/devices');$('#at').textContent=t('checked')+' '+d.at;
  $('#dt').innerHTML=`<tr><th>${t('dname')}<th>${t('addr')}<th>${t('role')}<th>${t('state')}<th></tr>`+d.devices.map(x=>`<tr><td>${esc(x.name)}<td>${esc(x.addr)}<td class=mut>${esc(x.role)}
   <td><span class="tag ${x.check==='none'?'':x.ok?'ok':'bad'}">${x.check==='none'?t('nocheck'):x.ok?t('reach'):t('unreach')}</span><td class=mut>${esc(x.note)}</tr>`).join('')}catch(e){$('#dt').innerHTML=`<tr><td class=bad>${t('err')}: ${esc(e.message)}</td></tr>`}};
 $('#rf').onclick=load;load()}

/* ── Nghiệm thu ── */
let wz={};
async function pWiz(){$('#main').innerHTML=head('wiz')+`<div id=ws></div><div class=row><button id=wsv class=pri>${t('saveprog')}</button><button id=wld>${t('loadprog')}</button><span id=wm class=mut></span></div>`;
 const draw=()=>{$('#ws').innerHTML=[1,2,3,4,5,6].map(i=>{const s=wz[i]||{};return `<div class="card step ${s.done?'done':''}"><h3>${i}. ${t('w'+i)}</h3><p class=mut style="margin:0 0 8px">${t('w'+i+'d')}</p>
  <div class=row><label><input type=checkbox data-w=${i} ${s.done?'checked':''}> ${t('done')}</label><input data-n=${i} value="${esc(s.note||'')}" placeholder="${t('note')}" style="flex:1;min-width:160px">${i===1?`<button id=st>${t('selftest')}</button>`:''}</div>${i===1?'<pre id=sto hidden></pre>':''}</div>`}).join('');
  document.querySelectorAll('[data-w]').forEach(c=>c.onchange=()=>{(wz[c.dataset.w]??={}).done=c.checked;draw()});document.querySelectorAll('[data-n]').forEach(c=>c.oninput=()=>{(wz[c.dataset.n]??={}).note=c.value});
  $('#st').onclick=async()=>{const o=$('#sto');o.hidden=false;o.textContent='…';try{const r=await post('/api/selftest','{}');o.textContent=(r.allOk?'✔ OK':'✘ FAIL')+'\n'+r.checks.map(c=>`${c.ok?'✔':'✘'} ${c.device}: ${c.note}`).join('\n');(wz[1]??={}).lastSelfTest=r.allOk}catch(e){o.textContent=t('err')+': '+e.message}}};
 $('#wsv').onclick=async()=>{try{await post('/api/wizard-save?name=default',wz);$('#wm').textContent=t('saved')}catch(e){$('#wm').textContent=t('err')+': '+e.message}};
 $('#wld').onclick=async()=>{try{wz=await api('/api/wizard-load?name=default')||{};draw()}catch(e){$('#wm').textContent=t('err')+': '+e.message}};
 try{wz=await api('/api/wizard-load?name=default')||{}}catch(e){}draw()}

/* ── Trạng thái phần mềm ── */
async function pStat(){$('#main').innerHTML=head('stat')+`<div class=row id=lg></div><div class=tw><table id=stt></table></div>`;const cls={hw:'ok',sim:'run',wait:'warn',todo:'bad'};
 try{const s=await api('/api/status');$('#lg').innerHTML=Object.keys(cls).map(k=>`<span class="tag ${cls[k]}">${t('lv_'+k)}: ${s.filter(x=>x.Level===k).length}</span>`).join('');
  $('#stt').innerHTML=`<tr><th>${t('area')}<th>${t('item')}<th>${t('level')}<th></tr>`+s.map(x=>`<tr><td class=mut>${esc(x.Area)}<td>${esc(x.Name)}<td><span class="tag ${cls[x.Level]}">${t('lv_'+x.Level)}</span><td class=mut>${esc(x.Note)}</tr>`).join('')}catch(e){$('#stt').innerHTML=`<tr><td class=bad>${t('err')}: ${esc(e.message)}</td></tr>`}}
addEventListener('hashchange',()=>{const p=location.hash.slice(1);if(PAGES.includes(p)&&p!==page){page=p;hisSel=null;nav();render()}});
{const h=location.hash.slice(1).split(':');if(h[0]==='his'&&h[1]){page='his';hisSel=h[1]}}
document.documentElement.lang=lang;nav();render();
</script></body></html>
""";
}
