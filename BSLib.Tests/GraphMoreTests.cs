using System;
using System.Collections.Generic;
using System.Linq;
using BSLib.DataViz.SmartGraph;
using NUnit.Framework;

namespace BSLib.DataViz.SmartGraph
{
    [TestFixture]
    public class GraphMoreTests
    {
        [Test]
        public void Test_VertexDeduplication()
        {
            using (Graph graph = new Graph()) {
                Vertex v1 = graph.AddVertex("A");
                Vertex v2 = graph.AddVertex("A");
                Assert.AreSame(v1, v2);
                Assert.AreEqual(1, graph.Vertices.Count);
                Assert.IsTrue(graph.FindVertex("A") == v1);
                Assert.IsNull(graph.FindVertex("missing"));
            }
        }

        [Test]
        public void Test_Edges()
        {
            using (Graph graph = new Graph()) {
                Vertex a = graph.AddVertex("A");
                Vertex b = graph.AddVertex("B");

                Assert.IsNull(graph.AddDirectedEdge(a, a, 1, null)); // self-loop rejected
                Assert.IsNull(graph.AddDirectedEdge(null, b, 1, null));

                Edge edge = graph.AddDirectedEdge(a, b, 7, null);
                Assert.IsNotNull(edge);
                Assert.AreEqual(7, edge.Cost);
                Assert.AreEqual(1, graph.Edges.Count);
                CollectionAssert.AreEqual(new[] { edge }, a.EdgesOut);

                graph.DeleteEdge(edge);
                Assert.AreEqual(0, graph.Edges.Count);
                Assert.AreEqual(0, a.EdgesOut.Count);
            }
        }

        [Test]
        public void Test_UndirectedEdge()
        {
            using (Graph graph = new Graph()) {
                Vertex a = graph.AddVertex("A");
                Vertex b = graph.AddVertex("B");
                Assert.IsTrue(graph.AddUndirectedEdge(a, b, 1, null, null));
                Assert.AreEqual(2, graph.Edges.Count);
            }
        }

        [Test]
        public void Test_FindPathTree()
        {
            using (Graph graph = new Graph()) {
                Vertex a = graph.AddVertex("A");
                Vertex b = graph.AddVertex("B");
                Vertex c = graph.AddVertex("C");
                graph.AddDirectedEdge(a, b, 10, null);
                graph.AddDirectedEdge(a, c, 1, null);
                graph.AddDirectedEdge(c, b, 2, null);

                graph.FindPathTree(a);

                // A->C->B (3) is shorter than A->B (10)
                IEnumerable<Edge> pathToB = graph.GetPath(b);
                Assert.AreEqual(2, pathToB.Count());

                IEnumerable<Edge> pathToRoot = graph.GetPath(a);
                Assert.AreEqual(0, pathToRoot.Count());
            }
        }

        [Test]
        public void Test_DeleteVertex_Dictionary()
        {
            using (Graph graph = new Graph()) {
                Vertex v = graph.AddVertex("A");
                graph.DeleteVertex(v);
                Assert.IsNull(graph.FindVertex("A"));
            }
        }

        [Test]
        public void Test_RenameVertex()
        {
            using (Graph graph = new Graph()) {
                Vertex v = graph.AddVertex("A");
                v.Sign = "B";
                Assert.AreSame(v, graph.FindVertex("B"));
            }
        }
    }
}
