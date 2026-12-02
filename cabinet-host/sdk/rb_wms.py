#!/usr/bin/env python3
# rb_wms.py - SDK Python cho REST API rb-cabinet-host (WMS/AGV/PLC tích hợp). CLEAN-ROOM Red-Blue.
# Chuẩn thư viện (urllib) - không phụ thuộc gói ngoài.
import json, urllib.request

class RbWms:
    def __init__(self, base="http://localhost:8090", api_key=None, token=None):
        self.base = base.rstrip("/"); self.api_key = api_key; self.token = token

    def _req(self, method, path, body=None):
        url = self.base + path
        data = json.dumps(body).encode() if body is not None else None
        req = urllib.request.Request(url, data=data, method=method)
        req.add_header("Content-Type", "application/json")
        if self.api_key: req.add_header("X-API-Key", self.api_key)
        if self.token:   req.add_header("X-Token", self.token)
        with urllib.request.urlopen(req, timeout=10) as r:
            return r.status, json.loads(r.read().decode() or "{}")

    def login(self, user, password):
        st, j = self._req("POST", "/api/login", {"user": user, "pass": password})
        self.token = j.get("token"); return self.token

    def status(self):                 return self._req("GET", "/api/status")[1]
    def runs(self):                   return self._req("GET", "/api/runs")[1]
    def run(self, run_id):            return self._req("GET", f"/api/run/{run_id}")[1]
    def start(self, model, channel=1, flow="", barcode=""):
        return self._req("POST", "/api/run/start", {"model": model, "channel": channel, "flow": flow, "barCode": barcode})[1]
    def stop(self, channel=1):        return self._req("POST", "/api/run/stop", {"channel": channel})[1]

if __name__ == "__main__":
    c = RbWms(api_key="k123")
    print("status:", c.status())
    print("start :", c.start("VF3 CKD", channel=1, barcode="BAT123"))
    print("runs  :", c.runs())
