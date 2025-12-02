namespace MinimalAPI.Services
{
    public interface IThermometerService
    {
        void AddTemperature(double temperature);
        List<double> GetAllTemperatures();
        double? GetLastTemperature();
    }

    public class ThermometerService : IThermometerService
    {
        protected List<double> _temperatureReadings = new();

        public void AddTemperature(double temperature)
        {
            _temperatureReadings.Add(temperature);
        }

        public double? GetLastTemperature()
        {
            if (_temperatureReadings.Count == 0)
                return null;

            return _temperatureReadings.Last();
        }

        public List<double> GetAllTemperatures()
        {
            return _temperatureReadings;
        }
    }
}
