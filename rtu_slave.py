#!/usr/bin/env python3
"""Modbus RTU 从站模拟器：校验 CRC，收到读寄存器请求就回模拟数据"""
import os, pty, select, termios

def crc16(data):
    crc = 0xFFFF
    for b in data:
        crc ^= b
        for _ in range(8):
            crc = (crc >> 1) ^ 0xA001 if crc & 1 else crc >> 1
    return crc

def make_link(path, target):
    try: os.unlink(path)
    except FileNotFoundError: pass
    os.symlink(target, path)

def set_raw(fd):
    a = termios.tcgetattr(fd)
    a[0] &= ~(termios.IXON | termios.ICRNL | termios.INLCR | termios.IGNCR)
    a[1] &= ~termios.OPOST
    a[3] &= ~(termios.ECHO | termios.ICANON | termios.ISIG | termios.IEXTEN)
    termios.tcsetattr(fd, termios.TCSANOW, a)

def handle(m, frame):
    print(f"收到帧: {frame.hex(' ').upper()}", flush=True)
    crc_recv = frame[-2] | (frame[-1] << 8)
    crc_calc = crc16(frame[:-2])
    if crc_recv != crc_calc:
        print(f"  CRC 失败 收到={crc_recv:04X} 计算={crc_calc:04X}", flush=True)
        return
    addr, fc = frame[0], frame[1]
    start = (frame[2] << 8) | frame[3]
    qty = (frame[4] << 8) | frame[5]
    print(f"  地址={addr} 功能码={fc:02X} 起始={start} 数量={qty} CRC=通过", flush=True)
    if (addr, fc, start, qty) == (1, 3, 0, 2):
        payload = bytes([1, 3, 4, 0x02, 0x58, 0x00, 0x32])  # 600, 50
        c = crc16(payload)
        resp = payload + bytes([c & 0xFF, c >> 8])
        os.write(m, resp)
        print(f"  回应: {resp.hex(' ').upper()}", flush=True)

def main():
    m, s = pty.openpty()
    set_raw(s)
    make_link('/tmp/ttyV0', os.ttyname(s))
    print(f"RTU 从站就绪: /tmp/ttyV0 -> {os.ttyname(s)}", flush=True)
    print("模拟寄存器: 40001=600(60.0℃), 40002=50", flush=True)
    buf = bytearray()
    try:
        while True:
            r, _, _ = select.select([m], [], [], 0.1)
            if r:
                buf.extend(os.read(m, 256))
                while len(buf) >= 8:
                    handle(m, bytes(buf[:8]))
                    del buf[:8]
    except KeyboardInterrupt:
        pass
    finally:
        os.close(m); os.close(s)
        try: os.unlink('/tmp/ttyV0')
        except FileNotFoundError: pass

if __name__ == '__&#8203;main__':
    main()
