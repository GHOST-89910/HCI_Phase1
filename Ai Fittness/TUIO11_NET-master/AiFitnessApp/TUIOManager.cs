using System;
using TUIO;

namespace AiFitnessApp
{
    public sealed class TUIOManager : TuioListener, IDisposable
    {
        private readonly TuioClient _client;
        public event Action<int> MarkerDetected;
        public event Action<int> MarkerRemoved;
        public event Action<int, float> MarkerRotated;

        public TUIOManager(int port)
        {
            _client = new TuioClient(port);
            _client.addTuioListener(this);
            _client.connect();
        }

        public void addTuioObject(TuioObject o)
        {
            // Marker appears in the camera view.
            MarkerDetected?.Invoke(o.SymbolID);
            MarkerRotated?.Invoke(o.SymbolID, o.Angle);
        }

        public void updateTuioObject(TuioObject o)
        {
            // Marker rotation update (angle in radians).
            MarkerRotated?.Invoke(o.SymbolID, o.Angle);
        }

        public void removeTuioObject(TuioObject o)
        {
            MarkerRemoved?.Invoke(o.SymbolID);
        }

        public void addTuioCursor(TuioCursor c) { }
        public void updateTuioCursor(TuioCursor c) { }
        public void removeTuioCursor(TuioCursor c) { }

        public void addTuioBlob(TuioBlob b) { }
        public void updateTuioBlob(TuioBlob b) { }
        public void removeTuioBlob(TuioBlob b) { }

        public void refresh(TuioTime frameTime) { }

        public void Dispose()
        {
            _client.removeTuioListener(this);
            _client.disconnect();
        }
    }
}
