namespace Masasamjant.ComponentModel
{
    [TestClass]
    public class TimerWorkerUnitTest : UnitTest
    {
        [TestMethod]
        public async Task TimerWorker_InvokesRunUntilStopped()
        {
            using var worker = new TestTimerWorker(TimeSpan.FromMilliseconds(10));

            worker.Start();

            CancellationToken token = await worker.WaitForRunAsync();

            Assert.IsTrue(worker.Started);
            Assert.IsFalse(token.IsCancellationRequested);

            worker.Stop();

            await worker.WaitForStopAsync();

            Assert.IsFalse(worker.Started);
            Assert.IsTrue(worker.RunCount > 0);
        }

        [TestMethod]
        public void TimerWorker_RejectsNonPositiveInterval()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
                new TestTimerWorker(TimeSpan.Zero));
        }

        [TestMethod]
        public void TimerWorker_DisposePreventsRestart()
        {
            var worker = new TestTimerWorker(TimeSpan.FromMilliseconds(10));

            worker.Start();
            worker.Dispose();

            Assert.IsFalse(worker.Started);
            Assert.ThrowsException<ObjectDisposedException>(() => worker.Start());
        }

        private sealed class TestTimerWorker(TimeSpan interval) : TimerWorker(interval)
        {
            private readonly TaskCompletionSource<CancellationToken> runSource =
                new(TaskCreationOptions.RunContinuationsAsynchronously);

            private readonly TaskCompletionSource stoppedSource =
                new(TaskCreationOptions.RunContinuationsAsynchronously);

            private long runCount;

            public long RunCount => Interlocked.Read(ref runCount);

            public Task<CancellationToken> WaitForRunAsync() =>
                runSource.Task;

            public Task WaitForStopAsync() =>
                stoppedSource.Task.WaitAsync(TimeSpan.FromSeconds(2));

            protected override void Run(CancellationToken cancellationToken)
            {
                Interlocked.Increment(ref runCount);
                runSource.TrySetResult(cancellationToken);

                while (!cancellationToken.IsCancellationRequested)
                    Thread.Yield();

                stoppedSource.TrySetResult();
            }
        }
    }
}
