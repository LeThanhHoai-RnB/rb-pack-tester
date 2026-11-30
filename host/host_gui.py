#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
host_gui.py — GUI host (tkinter): trạng thái + đồ thị BMS realtime + setpoint.
Nói giao thức R&B (khớp host_client.py / controller protocol.c).

Dùng:  python host_gui.py <controller-ip> [--port 5000]
"""
import argparse
import socket
import sys
import tkinter as tk

import host_client as hc

HISTORY_MAX = 200
VOLT_SCALE = 100.0    # trục Y điện áp 0..100 V
CURR_SCALE = 30.0     # trục Y dòng -30..+30 A


class HostGUI:
    def __init__(self, root, host, port):
        self.root = root
        self.host = host
        self.port = port
        self.sock = None
        self.seq = 0
        self.history = []      # list of (voltage, current)
        self._build_ui()
        self._connect()
        self._poll()

    # ---- network ----
    def _connect(self):
        try:
            self.sock = socket.create_connection((self.host, self.port), timeout=2)
            self.sock.settimeout(0.3)
            self.conn_label.config(text="connected %s:%d" % (self.host, self.port),
                                   fg="green")
        except OSError as e:
            self.sock = None
            self.conn_label.config(text="disconnected: %s" % e, fg="red")

    def _send(self, cmd, payload=b""):
        if not self.sock:
            return
        try:
            self.sock.sendall(hc.build(cmd, self.seq, payload))
            self.seq = (self.seq + 1) & 0xFF
        except OSError:
            self.sock = None
            self.conn_label.config(text="disconnected", fg="red")

    def _poll(self):
        if self.sock:
            try:
                self._send(hc.CMD_STATUS_REQ)
                data = self.sock.recv(256)
                r = hc.parse(data)
                if r and r[0] == hc.CMD_STATUS_RSP:
                    st = hc.pack_status(r[2])
                    if st:
                        self._update_ui(st)
            except (OSError, socket.timeout):
                pass
        self.root.after(200, self._poll)   # 200 ms

    # ---- UI ----
    def _update_ui(self, st):
        self.state_label.config(text=hc.STATE_NAMES.get(st["state"], "?"))
        self.epo_label.config(text="OK" if st["epo"] else "TRIP",
                              fg="green" if st["epo"] else "red")
        self.bms_label.config(text="ONLINE" if st["bms"] else "OFFLINE")
        self.fault_label.config(text=str(st["fault"]))
        self.volt_label.config(text="%.1f V" % st["voltage"])
        self.curr_label.config(text="%.1f A" % st["current"])
        self.soc_label.config(text="%d%%" % st["soc"])

        self.history.append((st["voltage"], st["current"]))
        if len(self.history) > HISTORY_MAX:
            self.history.pop(0)
        self._redraw()

    def _redraw(self):
        c = self.canvas
        c.delete("all")
        w = c.winfo_width() or 500
        h = c.winfo_height() or 200
        n = len(self.history)
        if n < 2:
            return

        def xy(value, scale, offset):
            return h - (value - offset) / scale * h

        for i in range(n - 1):
            x0 = i * w / (n - 1)
            x1 = (i + 1) * w / (n - 1)
            v0 = xy(self.history[i][0], VOLT_SCALE, 0)
            v1 = xy(self.history[i + 1][0], VOLT_SCALE, 0)
            c.create_line(x0, v0, x1, v1, fill="red", width=2)
            c0 = xy(self.history[i][1], CURR_SCALE, -CURR_SCALE)
            c1 = xy(self.history[i + 1][1], CURR_SCALE, -CURR_SCALE)
            c.create_line(x0, c0, x1, c1, fill="blue", width=2)
        c.create_text(40, 10, anchor="w", text="red=V  blue=A", fill="black")

    def _cmd(self, cmd):
        self._send(cmd)

    def _send_setpoint(self):
        try:
            v = float(self.volt_entry.get())
            a = float(self.curr_entry.get())
        except ValueError:
            return
        self._send(hc.CMD_SETPOINT, hc.pack_setpoint(v, a))

    def _build_ui(self):
        self.root.title("R&B Pack Tester - Host")

        top = tk.Frame(self.root)
        top.pack(fill="x", padx=8, pady=4)
        self.conn_label = tk.Label(top, text="...", font=("Arial", 10, "bold"))
        self.conn_label.pack(anchor="w")

        left = tk.Frame(self.root)
        left.pack(side="left", fill="y", padx=8, pady=4)
        rows = [
            ("State", "state_label"),
            ("E-STOP", "epo_label"),
            ("BMS", "bms_label"),
            ("Fault", "fault_label"),
            ("Voltage", "volt_label"),
            ("Current", "curr_label"),
            ("SOC", "soc_label"),
        ]
        for name, attr in rows:
            tk.Label(left, text=name + ":", font=("Arial", 10)).grid(
                row=len(left.grid_slaves()) // 1, column=0, sticky="w")
            lbl = tk.Label(left, text="-", font=("Arial", 11, "bold"))
            setattr(self, attr, lbl)
            lbl.grid(row=len(left.grid_slaves()) // 2, column=1, sticky="w", padx=4)

        self.canvas = tk.Canvas(self.root, width=520, height=200, bg="white")
        self.canvas.pack(side="left", fill="both", expand=True, padx=4, pady=4)

        bottom = tk.Frame(self.root)
        bottom.pack(side="bottom", fill="x", padx=8, pady=4)
        for text, cmd in [("Start", hc.CMD_START), ("Stop", hc.CMD_STOP),
                          ("Clear", hc.CMD_CLEAR)]:
            tk.Button(bottom, text=text, width=8,
                      command=lambda c=cmd: self._cmd(c)).pack(side="left", padx=2)
        tk.Label(bottom, text="V:").pack(side="left", padx=(12, 0))
        self.volt_entry = tk.Entry(bottom, width=7)
        self.volt_entry.insert(0, "52.0")
        self.volt_entry.pack(side="left")
        tk.Label(bottom, text="A:").pack(side="left", padx=(8, 0))
        self.curr_entry = tk.Entry(bottom, width=7)
        self.curr_entry.insert(0, "10.0")
        self.curr_entry.pack(side="left")
        tk.Button(bottom, text="Set", width=6,
                  command=self._send_setpoint).pack(side="left", padx=4)


def main():
    ap = argparse.ArgumentParser(description="R&B pack tester host GUI")
    ap.add_argument("host")
    ap.add_argument("--port", type=int, default=5000)
    args = ap.parse_args()

    root = tk.Tk()
    HostGUI(root, args.host, args.port)
    root.mainloop()


if __name__ == "__main__":
    main()
