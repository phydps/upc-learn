// Console.WriteLine("Hello, World!");
using System.IO;
using Opc.Ua;
using Opc.Ua.Client;
using Opc.Ua.Configuration;

// 客户端配置
var config = new ApplicationConfiguration()
{
  ApplicationName = "Day11OpcClient",
  ApplicationType = ApplicationType.Client,
  SecurityConfiguration = new SecurityConfiguration()
  {
    ApplicationCertificate = new CertificateIdentifier(),
    AutoAcceptUntrustedCertificates = true,
    AddAppCertToTrustedStore = true,
    RejectSHA1SignedCertificates = false
  },
  TransportConfigurations = new TransportConfigurationCollection(),
  TransportQuotas = new TransportQuotas { OperationTimeout = 15000 },
  ClientConfiguration = new ClientConfiguration { DefaultSessionTimeout = 60000 },
  TraceConfiguration = new TraceConfiguration()
};

await config.Validate(ApplicationType.Client);

// 连接服务器
string url = "opc.tcp://localhost:4840/day11/server";
var endpoint = CoreClientUtils.SelectEndpoint(url, useSecurity: false);
var configuredEndpoint = new ConfiguredEndpoint(null, endpoint, EndpointConfiguration.Create(config));

using var session = await Session.Create(
    config, configuredEndpoint, false, "Day11", 60000,
    new UserIdentity(new AnonymousIdentityToken()), null);
Console.WriteLine("已连接 OPC UA Server\n");

// 3. 浏览节点树，顺便找到 Temperature 的 NodeId
NodeId? tempId = null;
BrowseTree(Objects.ObjectsFolder, 0);

if (tempId != null)
{
  // 4. 读取节点值，连读 3 次观察动态变化
  for (int i = 0; i < 3; i++)
  {
    var v = session.ReadValue(tempId);
    Console.WriteLine($"读取 Temperature = {v.Value} (类型 {v.Value?.GetType().Name})");
    await Task.Delay(1000);
  }
}

void BrowseTree(NodeId parent, int depth)
{
  session.Browse(null, null, parent, 0,
        BrowseDirection.Forward,
        ReferenceTypeIds.HierarchicalReferences, true,
        (uint)(NodeClass.Object | NodeClass.Variable),
        out _, out var refs);
  foreach (var r in refs)
  {
    var nid = ExpandedNodeId.ToNodeId(r.NodeId, session.NamespaceUris);
    Console.WriteLine(new string(' ', depth * 2) + $"- {r.DisplayName.Text} [{r.NodeClass}] {nid}");
    if (r.DisplayName.Text == "Temperature") tempId = nid;
    if (r.NodeClass == NodeClass.Object) BrowseTree(nid, depth + 1);
  }
}
