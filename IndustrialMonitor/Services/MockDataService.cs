using IndustrialMonitor.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IndustrialMonitor.Services
{
    public class MockDataService : IMockDataService
    {
        private readonly ConcurrentQueue<DeviceData> _dataQueue = new();
        private readonly Random _random = new();    //随机的
        private volatile bool _isRunning;
        public ConcurrentQueue<DeviceData> DataQueue => _dataQueue;

        public void Start()
        {
          if (_isRunning) return;
            _isRunning = true;
            Task.Run( () =>
            {
                while (_isRunning)
                {
                    bool isAnomaly = _random.Next(0, 100) < 10; //是否异常
                    double temp=isAnomaly ? 86.0+_random.NextDouble()* 9 : 65.0 + _random.NextDouble() * 17.0;
                    double press = isAnomaly ? 2.45 + _random.NextDouble() * 0.2: 1.8 + _random.NextDouble() * 0.5;
                    _dataQueue.Enqueue(new DeviceData
                    {
                        DeviceId = "Dev-001",
                        Temperature = temp,
                        Pressure = press,
                        Timestamp = DateTime.Now
                    });
                    Thread.Sleep(500);
                }
            });
        }

        public void Stop()
        {
            _isRunning = false;
        }
    }
}
