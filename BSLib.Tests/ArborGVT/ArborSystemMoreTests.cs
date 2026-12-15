using BSLib.DataViz.SmartGraph;
using NUnit.Framework;

namespace BSLib.DataViz.ArborGVT
{
    [TestFixture]
    public class ArborSystemMoreTests
    {
        [Test]
        public void Test_AddNodeBeforeSetViewSize()
        {
            // D39 fix: default model bounds let nodes be added before SetViewSize
            using (var system = new ArborSystemTest(1000.0f, 600.0f, 0.5f, null)) {
                ArborNode node = system.AddNode("x");
                Assert.IsNotNull(node);
                Assert.AreEqual(1, system.Nodes.Count);
            }
        }

        [Test]
        public void Test_SyncGraphReusesExtensions()
        {
            // D26 fix: repeated graph updates reuse the existing extensions,
            // keep the node positions and keep the edges bound to live nodes
            using (Graph graph = new Graph())
            using (var system = new ArborSystemTest(1000.0f, 600.0f, 0.5f, null)) {
                system.SetViewSize(400, 300);
                system.Graph = graph;

                graph.BeginUpdate();
                Vertex a = graph.AddVertex("a");
                graph.AddVertex("b");
                graph.AddDirectedEdge("a", "b", 1, null);
                graph.EndUpdate();

                Assert.AreEqual(2, system.Nodes.Count);
                Assert.AreEqual(1, system.Edges.Count);

                ArborNode nodeA = a.Extensions.Find<ArborNode>();
                Assert.AreEqual(1, a.Extensions.Count); // no duplicates
                system.Nodes[0].Pt = new ArborPoint(0.5, 0.5);

                graph.BeginUpdate();
                graph.AddVertex("c"); // graph mutation triggers SyncGraph
                graph.EndUpdate();

                Assert.AreEqual(3, system.Nodes.Count);
                Assert.AreEqual(1, system.Edges.Count);
                Assert.AreEqual(1, a.Extensions.Count);
                // the edge is bound to the LIVE node objects
                Assert.IsTrue(ReferenceEquals(system.Edges[0].Source, system.Nodes[0]));
                // the moved node kept its position (not recreated)
                Assert.AreEqual(0.5, system.Nodes[0].Pt.X, 0.0001);
            }
        }

        [Test]
        public void Test_DisposeUnsubscribesFromGraph()
        {
            // D41 fix: a disposed system stops reacting to graph changes
            Graph graph = new Graph();
            var system = new ArborSystemTest(1000.0f, 600.0f, 0.5f, null);
            system.SetViewSize(400, 300);
            system.Graph = graph;

            Assert.AreEqual(0, system.Nodes.Count);
            system.Dispose();

            graph.BeginUpdate();
            graph.AddVertex("q");
            graph.EndUpdate();

            Assert.AreEqual(0, system.Nodes.Count); // SyncGraph did not run again
            graph.Dispose();
        }
    }
}
