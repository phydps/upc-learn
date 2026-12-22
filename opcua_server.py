import asyncio
from asyncua import Server

async def main():
    server = Server()
    await server.init()
    server.set_endpoint("opc.tcp://0.0.0.0:4840/day11/server/")
    server.set_server_name("Day11 OPC UA Demo Server")
    idx = await server.register_namespace("http://upc-learn/day11")

    device = await server.nodes.objects.add_object(idx, "Device01")
    temp = await device.add_variable(idx, "Temperature", 60.0)
    await temp.set_writable()
    press = await device.add_variable(idx, "Pressure", 2.5)
    await press.set_writable()

    print("OPC UA Server 已启动: opc.tcp://127.0.0.1:4840/day11/server/", flush=True)
    print("节点: Device01 / Temperature / Pressure", flush=True)
    t = 60.0
    async with server:
        while True:
            await asyncio.sleep(1)
            t = round(t + 0.1, 1)
            await temp.write_value(t)

asyncio.run(main())
