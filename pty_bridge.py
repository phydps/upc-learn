#!/usr/bin/env python3
import os, pty, select

def make_link(link_path, target):
    try:
        os.unlink(link_path)
    except FileNotFoundError:
        pass
    os.symlink(target, link_path)

def main():
    m0, s0 = pty.openpty()
    m1, s1 = pty.openpty()
    name0 = os.ttyname(s0)
    name1 = os.ttyname(s1)
    make_link('/tmp/ttyV0', name0)
    make_link('/tmp/ttyV1', name1)
    print("虚拟串口对已创建（替代 socat）：")
    print(f"  /tmp/ttyV0 -> {name0}")
    print(f"  /tmp/ttyV1 -> {name1}")
    print("C# 代码里继续用 /tmp/ttyV0 和 /tmp/ttyV1 即可")
    print("按 Ctrl+C 退出\n")
    try:
        while True:
            ready, _, _ = select.select([m0, m1], [], [], 0.1)
            for fd in ready:
                try:
                    data = os.read(fd, 4096)
                    if data:
                        os.write(m1 if fd == m0 else m0, data)
                except OSError:
                    pass
    except KeyboardInterrupt:
        print("\n正在清理...")
    finally:
        for fd in (m0, s0, m1, s1):
            try:
                os.close(fd)
            except OSError:
                pass
        for link in ('/tmp/ttyV0', '/tmp/ttyV1'):
            try:
                os.unlink(link)
            except FileNotFoundError:
                pass

if __name__ == '__&#8203;main__':
    main()
