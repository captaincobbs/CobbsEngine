namespace Engine.Core.Types
{
    public class ProgressTracker<T> where T : notnull
    {
        private readonly Lock _lock = new();
        private readonly Dictionary<T, (int Weight, float Progress)> _tracking = [];

        private int _totalWeight;
        private float _weightedProgress;

        public float TotalProgress
        {
            get
            {
                lock (_lock)
                {
                    return _totalWeight == 0 ? 1f : _weightedProgress / _totalWeight;
                }
            }
        }

        public void Register(T trackedObject, int weight)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(weight, 0, nameof(weight));

            lock (_lock)
            {
                _tracking.Add(trackedObject, (weight, 0f));
                _totalWeight += weight;
            }
        }

        public void Report(T obj, float progress)
        {
            progress = Math.Clamp(progress, 0f, 1f);
            lock (_lock)
            {
                (int Weight, float Progress) entry = _tracking[obj];
                _weightedProgress += entry.Weight * (progress - entry.Progress);
                _tracking[obj] = (entry.Weight, progress);
            }
        }
    }

    public class TrackedProgress<T> : IProgress<float> where T : notnull
    {
        private readonly T _trackedObject;
        private readonly ProgressTracker<T> _tracker;

        public TrackedProgress(ProgressTracker<T> tracker, T trackedObject)
        {
            _trackedObject = trackedObject;
            _tracker = tracker;
        }

        private float _progress;
        public float Progress {
            get => Volatile.Read(ref _progress);
            private set => Volatile.Write(ref _progress, value); 
        }

        public void Report(float value)
        {
            Progress = Math.Clamp(value, 0f, 1f);
            _tracker.Report(_trackedObject, Progress);
        }
    }
}
