"""
dashboard.py — Dashboard web NHẸ (chỉ stdlib, không cần Flask). CLEAN-ROOM (Red-Blue).
Đọc SQLite rb_tester.db, hiện bảng run + đường cong V/I/SOC.

  python -m rb_host.dashboard --db rb_tester.db --port 8080
  rồi mở http://localhost:8080
"""
import argparse, json, sqlite3
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from urllib.parse import urlparse, parse_qs

DB_PATH = "rb_tester.db"

PAGE = """<!doctype html><html><head><meta charset="utf-8">
<title>RB Pack Tester</title>
<style>
 body{font-family:system-ui,Arial;margin:16px;background:#0f1115;color:#e6e6e6}
 h1{font-size:18px} table{border-collapse:collapse;width:100%;font-size:13px}
 th,td{border:1px solid #333;padding:4px 8px;text-align:left}
 tr:hover{background:#1b1f27;cursor:pointer} .ok{color:#4caf50} .err{color:#ef5350}
 canvas{background:#161a22;border:1px solid #333;margin-top:12px}
</style></head><body>
<h1>RB Pack Tester — dashboard</h1>
<table id="runs"><thead><tr><th>ID</th><th>CH</th><th>Barcode</th><th>Profile</th>
<th>Kết quả</th><th>Err</th></tr></thead><tbody></tbody></table>
<canvas id="c" width="900" height="320"></canvas>
<script>
async function load(){
 const r = await (await fetch('/api/runs')).json();
 const tb = document.querySelector('#runs tbody'); tb.innerHTML='';
 for(const x of r){ const tr=document.createElement('tr');
   tr.innerHTML=`<td>${x.id}</td><td>${x.ch}</td><td>${x.barcode||''}</td><td>${x.profile||''}</td>
   <td class="${x.result==='DONE'?'ok':'err'}">${x.result||'...'}</td><td>${x.err||''}</td>`;
   tr.onclick=()=>curve(x.id); tb.appendChild(tr); }
}
async function curve(id){
 const d = await (await fetch('/api/curve?run='+id)).json();
 const cv=document.getElementById('c'), g=cv.getContext('2d');
 g.clearRect(0,0,cv.width,cv.height); if(!d.length) return;
 const T=d.map(p=>p[0]), V=d.map(p=>p[1]), I=d.map(p=>p[2]);
 const xmax=Math.max(...T)||1, draw=(arr,col,mn,mx)=>{g.strokeStyle=col;g.beginPath();
   arr.forEach((y,i)=>{const X=T[i]/xmax*880+10,Y=310-(y-mn)/((mx-mn)||1)*300;
   i?g.lineTo(X,Y):g.moveTo(X,Y)});g.stroke();};
 draw(V,'#4fc3f7',Math.min(...V),Math.max(...V));
 draw(I,'#ffb74d',Math.min(...I),Math.max(...I));
 g.fillStyle='#4fc3f7';g.fillText('V',14,16);g.fillStyle='#ffb74d';g.fillText('I',34,16);
}
load(); setInterval(load,2000);
</script></body></html>"""

class H(BaseHTTPRequestHandler):
    def _send(self, code, body, ctype="application/json"):
        b = body.encode() if isinstance(body, str) else body
        self.send_response(code); self.send_header("Content-Type", ctype)
        self.send_header("Content-Length", str(len(b))); self.end_headers(); self.wfile.write(b)
    def log_message(self, *a): pass
    def do_GET(self):
        u = urlparse(self.path)
        if u.path == "/":
            return self._send(200, PAGE, "text/html; charset=utf-8")
        con = sqlite3.connect(DB_PATH)
        try:
            if u.path == "/api/runs":
                rows = con.execute("SELECT id,ch,barcode,profile,started_at,ended_at,result,err"
                                   " FROM runs ORDER BY id DESC LIMIT 50").fetchall()
                keys = ("id","ch","barcode","profile","started_at","ended_at","result","err")
                return self._send(200, json.dumps([dict(zip(keys,r)) for r in rows]))
            if u.path == "/api/curve":
                rid = int(parse_qs(u.query).get("run", ["0"])[0])
                rows = con.execute("SELECT t_ms,meas_v,meas_i,soc FROM samples"
                                   " WHERE run_id=? ORDER BY t_ms", (rid,)).fetchall()
                return self._send(200, json.dumps(rows))
            self._send(404, "{}")
        finally:
            con.close()

def main():
    global DB_PATH
    ap = argparse.ArgumentParser()
    ap.add_argument("--db", default="rb_tester.db")
    ap.add_argument("--port", type=int, default=8080)
    args = ap.parse_args(); DB_PATH = args.db
    print(f"Dashboard: http://localhost:{args.port}  (DB={DB_PATH})")
    ThreadingHTTPServer(("0.0.0.0", args.port), H).serve_forever()

if __name__ == "__main__":
    main()
