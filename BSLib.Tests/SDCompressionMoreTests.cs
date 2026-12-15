using System;
using NUnit.Framework;

namespace BSLib.Data
{
    [TestFixture]
    public class SDCompressionMoreTests
    {
        private static DateTime T(int seconds)
        {
            return new DateTime(2020, 1, 1).AddSeconds(seconds);
        }

        [Test]
        public void Test_FirstPointAlwaysStored()
        {
            var sd = new SDCompression(0.5, 3600);
            DateTime ts = T(0);
            double val = 20.0;
            Assert.IsTrue(sd.ReceivePoint(ref ts, ref val));
            Assert.AreEqual(20.0, sd.CorridorStartPoint.Value);
        }

        [Test]
        public void Test_PointsWithinCorridorNotStored()
        {
            var sd = new SDCompression(0.5, 3600);
            double[] values = { 20.0, 20.1, 20.2, 20.15 };
            for (int i = 0; i < values.Length; i++) {
                DateTime ts = T(i);
                double val = values[i];
                bool stored = sd.ReceivePoint(ref ts, ref val);
                Assert.AreEqual(i == 0, stored);
            }
        }

        [Test]
        public void Test_CorridorTimeExpiry()
        {
            var sd = new SDCompression(0.5, 10); // corridor time 10 s
            DateTime ts = T(0);
            double val = 20.0;
            Assert.IsTrue(sd.ReceivePoint(ref ts, ref val));

            ts = T(5); // within corridor
            val = 20.1;
            Assert.IsFalse(sd.ReceivePoint(ref ts, ref val));

            ts = T(60); // beyond corridor time
            val = 20.1;
            Assert.IsTrue(sd.ReceivePoint(ref ts, ref val));
        }

        [Test]
        public void Test_DoorsOpenStoresPreviousPoint()
        {
            // A sharp jump beyond the deviation closes the corridor;
            // the previous point opens the new corridor and must be stored.
            var sd = new SDCompression(0.5, 3600);
            DateTime ts = T(0);
            double val = 20.0;
            Assert.IsTrue(sd.ReceivePoint(ref ts, ref val));

            ts = T(1);
            val = 20.1;
            Assert.IsFalse(sd.ReceivePoint(ref ts, ref val));

            ts = T(2);
            val = 25.0; // far beyond the corridor
            bool stored = sd.ReceivePoint(ref ts, ref val);
            Assert.IsTrue(stored);
            // ReceivePoint rewrites the arguments to the stored (previous) point
            Assert.AreEqual(20.1, val);
            Assert.AreEqual(T(1), ts);
        }

        // D27 fix: only a full point identity (timestamp AND value) counts as
        // "the previous point is the corridor start point"
        [Test]
        public void Test_PrevSharesValueWithStart()
        {
            var sd = new SDCompression(1.0, 3600);
            // start S=(0,0); P1=(1,1); P2=(2,0) shares the value with S;
            // P3=(3,-1.4) opens the doors, so P2 must be stored
            double[] values = { 0, 1, 0, -1.4 };
            int stored = 0;
            for (int i = 0; i < values.Length; i++) {
                DateTime ts = T(i);
                double val = values[i];
                if (sd.ReceivePoint(ref ts, ref val)) stored++;
            }
            Assert.AreEqual(2, stored); // S and P2
        }
    }
}
