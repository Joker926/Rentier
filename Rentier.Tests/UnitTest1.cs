using Rentier.Domain;
using Rentier.Repositories;
using Xunit.Abstractions;

namespace Rentier.Tests
{
    public class UnitTest1  
    {
        //git check
        private readonly ITestOutputHelper _output;
        public UnitTest1(ITestOutputHelper output)
        {
            _output = output;
        }
        [Fact]
        public void Test1()
        {
            IRateRepository rateRepo = new RateMockRepository();
            
            var meters = new List<Meter>();
            var hotWM1 = new ColdWaterMeter(rateRepo) { SerialNumber = "491409893" };
            hotWM1.Values.Add(new MeterValue { Year = 2026, Month = 09, Value = 488.35M });
            hotWM1.Values.Add(new MeterValue { Year = 2026, Month = 08, Value = 481.21M });
            hotWM1.Values.Add(new MeterValue { Year = 2026, Month = 07, Value = 471.90M });
            hotWM1.Values.Add(new MeterValue { Year = 2026, Month = 06, Value = 464.67M });
            hotWM1.Values.Add(new MeterValue { Year = 2026, Month = 05, Value = 457.37M });
            hotWM1.Values.Add(new MeterValue { Year = 2026, Month = 04, Value = 447.89M });
            hotWM1.Values.Add(new MeterValue { Year = 2026, Month = 03, Value = 440.03M });
            hotWM1.Values.Add(new MeterValue { Year = 2026, Month = 02, Value = 431.27M });
            hotWM1.Values.Add(new MeterValue { Year = 2026, Month = 01, Value = 420.88M });
            hotWM1.Values.Add(new MeterValue { Year = 2025, Month = 12, Value = 411.57M });
            hotWM1.Values.Add(new MeterValue { Year = 2025, Month = 11, Value = 402.31M });
            hotWM1.Values.Add(new MeterValue { Year = 2025, Month = 10, Value = 394.45M });
            hotWM1.Values.Add(new MeterValue { Year = 2025, Month = 09, Value = 386.82M });
            hotWM1.Values.Add(new MeterValue { Year = 2025, Month = 08, Value = 378.11M });
            hotWM1.Values.Add(new MeterValue { Year = 2025, Month = 07, Value = 368.18M });
            hotWM1.Values.Add(new MeterValue { Year = 2025, Month = 06, Value = 358.35M });
            hotWM1.Values.Add(new MeterValue { Year = 2025, Month = 05, Value = 350.99M });
            hotWM1.Values.Add(new MeterValue { Year = 2024, Month = 03, Value = 208.69M });
            hotWM1.Values.Add(new MeterValue { Year = 2024, Month = 02, Value = 201.20M });
            hotWM1.Values.Add(new MeterValue { Year = 2024, Month = 01, Value = 194.33M });
            hotWM1.Values.Add(new MeterValue { Year = 2023, Month = 12, Value = 187.77M });
            hotWM1.Values.Add(new MeterValue { Year = 2023, Month = 11, Value = 181.18M });
            hotWM1.Values.Add(new MeterValue { Year = 2023, Month = 10, Value = 174.88M });
            hotWM1.Values.Add(new MeterValue { Year = 2023, Month = 09, Value = 169.88M });
            hotWM1.Values.Add(new MeterValue { Year = 2023, Month = 08, Value = 164.13M });
            hotWM1.Values.Add(new MeterValue { Year = 2023, Month = 07, Value = 157.37M });
            hotWM1.Values.Add(new MeterValue { Year = 2023, Month = 06, Value = 151.15M });
            hotWM1.Values.Add(new MeterValue { Year = 2023, Month = 05, Value = 142.71M });
            hotWM1.Values.Add(new MeterValue { Year = 2023, Month = 04, Value = 135.18M });
            hotWM1.Values.Add(new MeterValue { Year = 2023, Month = 03, Value = 123.94M });
            hotWM1.Values.Add(new MeterValue { Year = 2023, Month = 02, Value = 114.22M });
            var hotWM2 = new ColdWaterMeter(rateRepo) { SerialNumber = "491409908" };
            hotWM2.Values.Add(new MeterValue { Year = 2026, Month = 09, Value = 41.81M });
            hotWM2.Values.Add(new MeterValue { Year = 2026, Month = 08, Value = 41.16M });
            hotWM2.Values.Add(new MeterValue { Year = 2026, Month = 07, Value = 40.46M });
            hotWM2.Values.Add(new MeterValue { Year = 2026, Month = 06, Value = 39.46M });
            hotWM2.Values.Add(new MeterValue { Year = 2026, Month = 05, Value = 38.63M });
            hotWM2.Values.Add(new MeterValue { Year = 2026, Month = 04, Value = 37.73M });
            hotWM2.Values.Add(new MeterValue { Year = 2026, Month = 03, Value = 36.88M });
            hotWM2.Values.Add(new MeterValue { Year = 2026, Month = 02, Value = 36.17M });
            hotWM2.Values.Add(new MeterValue { Year = 2026, Month = 01, Value = 35.39M });
            hotWM2.Values.Add(new MeterValue { Year = 2025, Month = 12, Value = 34.67M });
            hotWM2.Values.Add(new MeterValue { Year = 2025, Month = 11, Value = 34.06M });
            hotWM2.Values.Add(new MeterValue { Year = 2025, Month = 10, Value = 33.55M });
            hotWM2.Values.Add(new MeterValue { Year = 2025, Month = 09, Value = 33.09M });
            hotWM2.Values.Add(new MeterValue { Year = 2025, Month = 08, Value = 32.33M });
            hotWM2.Values.Add(new MeterValue { Year = 2025, Month = 07, Value = 31.47M });
            hotWM2.Values.Add(new MeterValue { Year = 2025, Month = 06, Value = 30.53M });
            hotWM2.Values.Add(new MeterValue { Year = 2025, Month = 05, Value = 29.78M });
            hotWM2.Values.Add(new MeterValue { Year = 2024, Month = 03, Value = 18.31M });
            hotWM2.Values.Add(new MeterValue { Year = 2024, Month = 02, Value = 17.62M });
            hotWM2.Values.Add(new MeterValue { Year = 2024, Month = 01, Value = 16.94M });
            hotWM2.Values.Add(new MeterValue { Year = 2023, Month = 12, Value = 16.32M });
            hotWM2.Values.Add(new MeterValue { Year = 2023, Month = 11, Value = 15.79M });
            hotWM2.Values.Add(new MeterValue { Year = 2023, Month = 10, Value = 15.08M });
            hotWM2.Values.Add(new MeterValue { Year = 2023, Month = 09, Value = 14.15M });
            hotWM2.Values.Add(new MeterValue { Year = 2023, Month = 08, Value = 13.09M });
            hotWM2.Values.Add(new MeterValue { Year = 2023, Month = 07, Value = 11.81M });
            hotWM2.Values.Add(new MeterValue { Year = 2023, Month = 06, Value = 10.47M });
            hotWM2.Values.Add(new MeterValue { Year = 2023, Month = 05, Value = 9.64M });
            hotWM2.Values.Add(new MeterValue { Year = 2023, Month = 04, Value = 8.8M });
            hotWM2.Values.Add(new MeterValue { Year = 2023, Month = 03, Value = 7.91M });
            hotWM2.Values.Add(new MeterValue { Year = 2023, Month = 02, Value = 7.45M });
            //------
            var coldWM1 = new HotWaterMeter(rateRepo) { SerialNumber = "BC730756" };
            coldWM1.Values.Add(new MeterValue { Year = 2026, Month = 08, Value = 79.26M });
            coldWM1.Values.Add(new MeterValue { Year = 2026, Month = 08, Value = 77.76M });
            coldWM1.Values.Add(new MeterValue { Year = 2026, Month = 07, Value = 76.55M });
            coldWM1.Values.Add(new MeterValue { Year = 2026, Month = 06, Value = 75.37M });
            coldWM1.Values.Add(new MeterValue { Year = 2026, Month = 05, Value = 73.79M });
            coldWM1.Values.Add(new MeterValue { Year = 2026, Month = 04, Value = 71.97M });
            coldWM1.Values.Add(new MeterValue { Year = 2026, Month = 03, Value = 70.59M });
            coldWM1.Values.Add(new MeterValue { Year = 2026, Month = 02, Value = 69.11M });
            coldWM1.Values.Add(new MeterValue { Year = 2026, Month = 01, Value = 67.49M });
            coldWM1.Values.Add(new MeterValue { Year = 2025, Month = 12, Value = 65.53M });
            coldWM1.Values.Add(new MeterValue { Year = 2025, Month = 11, Value = 64.01M });
            coldWM1.Values.Add(new MeterValue { Year = 2025, Month = 10, Value = 61.53M });
            coldWM1.Values.Add(new MeterValue { Year = 2025, Month = 09, Value = 59.24M });
            coldWM1.Values.Add(new MeterValue { Year = 2025, Month = 08, Value = 57.06M });
            coldWM1.Values.Add(new MeterValue { Year = 2025, Month = 07, Value = 55.96M });
            coldWM1.Values.Add(new MeterValue { Year = 2025, Month = 06, Value = 54.96M });
            coldWM1.Values.Add(new MeterValue { Year = 2025, Month = 05, Value = 53.69M });
            coldWM1.Values.Add(new MeterValue { Year = 2024, Month = 03, Value = 30.44M });
            coldWM1.Values.Add(new MeterValue { Year = 2024, Month = 02, Value = 28.85M });
            coldWM1.Values.Add(new MeterValue { Year = 2024, Month = 01, Value = 27.71M });
            coldWM1.Values.Add(new MeterValue { Year = 2023, Month = 12, Value = 26.32M });
            coldWM1.Values.Add(new MeterValue { Year = 2023, Month = 11, Value = 24.67M });
            coldWM1.Values.Add(new MeterValue { Year = 2023, Month = 10, Value = 23.06M });
            coldWM1.Values.Add(new MeterValue { Year = 2023, Month = 09, Value = 21.66M });
            coldWM1.Values.Add(new MeterValue { Year = 2023, Month = 08, Value = 20.09M });
            coldWM1.Values.Add(new MeterValue { Year = 2023, Month = 07, Value = 18.37M });
            coldWM1.Values.Add(new MeterValue { Year = 2023, Month = 06, Value = 17.09M });
            coldWM1.Values.Add(new MeterValue { Year = 2023, Month = 05, Value = 15.57M });
            coldWM1.Values.Add(new MeterValue { Year = 2023, Month = 04, Value = 13.69M });
            coldWM1.Values.Add(new MeterValue { Year = 2023, Month = 03, Value = 11.89M });
            coldWM1.Values.Add(new MeterValue { Year = 2023, Month = 02, Value = 11.26M });
            var coldWM2 = new HotWaterMeter(rateRepo) { SerialNumber = "BC730741" };
            coldWM2.Values.Add(new MeterValue { Year = 2026, Month = 08, Value = 45.44M });
            coldWM2.Values.Add(new MeterValue { Year = 2026, Month = 08, Value = 44.57M });
            coldWM2.Values.Add(new MeterValue { Year = 2026, Month = 07, Value = 43.73M });
            coldWM2.Values.Add(new MeterValue { Year = 2026, Month = 06, Value = 43.06M });
            coldWM2.Values.Add(new MeterValue { Year = 2026, Month = 05, Value = 42.37M });
            coldWM2.Values.Add(new MeterValue { Year = 2026, Month = 04, Value = 41.43M });
            coldWM2.Values.Add(new MeterValue { Year = 2026, Month = 03, Value = 40.69M });
            coldWM2.Values.Add(new MeterValue { Year = 2026, Month = 02, Value = 39.88M });
            coldWM2.Values.Add(new MeterValue { Year = 2026, Month = 01, Value = 38.91M });
            coldWM2.Values.Add(new MeterValue { Year = 2025, Month = 12, Value = 37.66M });
            coldWM2.Values.Add(new MeterValue { Year = 2025, Month = 11, Value = 36.57M });
            coldWM2.Values.Add(new MeterValue { Year = 2025, Month = 10, Value = 35.44M });
            coldWM2.Values.Add(new MeterValue { Year = 2025, Month = 09, Value = 34.43M });
            coldWM2.Values.Add(new MeterValue { Year = 2025, Month = 08, Value = 33.17M });
            coldWM2.Values.Add(new MeterValue { Year = 2025, Month = 07, Value = 32.29M });
            coldWM2.Values.Add(new MeterValue { Year = 2025, Month = 06, Value = 31.56M });
            coldWM2.Values.Add(new MeterValue { Year = 2025, Month = 05, Value = 30.72M });
            coldWM2.Values.Add(new MeterValue { Year = 2024, Month = 03, Value = 18.55M });
            coldWM2.Values.Add(new MeterValue { Year = 2024, Month = 02, Value = 17.65M });
            coldWM2.Values.Add(new MeterValue { Year = 2024, Month = 01, Value = 16.69M });
            coldWM2.Values.Add(new MeterValue { Year = 2023, Month = 12, Value = 15.57M });
            coldWM2.Values.Add(new MeterValue { Year = 2023, Month = 11, Value = 14.18M });
            coldWM2.Values.Add(new MeterValue { Year = 2023, Month = 10, Value = 13.06M });
            coldWM2.Values.Add(new MeterValue { Year = 2023, Month = 09, Value = 12.08M });
            coldWM2.Values.Add(new MeterValue { Year = 2023, Month = 08, Value = 11.21M });
            coldWM2.Values.Add(new MeterValue { Year = 2023, Month = 07, Value = 10.49M });
            coldWM2.Values.Add(new MeterValue { Year = 2023, Month = 06, Value = 9.82M });
            coldWM2.Values.Add(new MeterValue { Year = 2023, Month = 05, Value = 9.03M });
            coldWM2.Values.Add(new MeterValue { Year = 2023, Month = 04, Value = 8.31M });
            coldWM2.Values.Add(new MeterValue { Year = 2023, Month = 03, Value = 7.31M });
            coldWM2.Values.Add(new MeterValue { Year = 2023, Month = 02, Value = 6.58M });
            //----
            var electroM = new ElectricityMeter(rateRepo) { SerialNumber = "07789148413628" };
            electroM.Values.Add(new MeterValue { Year = 2023, Month = 02, Value = 3135M });
            electroM.Values.Add(new MeterValue { Year = 2023, Month = 03, Value = 3235.2M });
            electroM.Values.Add(new MeterValue { Year = 2023, Month = 04, Value = 3335.8M });
            electroM.Values.Add(new MeterValue { Year = 2023, Month = 05, Value = 3418.4M });
            electroM.Values.Add(new MeterValue { Year = 2023, Month = 06, Value = 3510.2M });
            electroM.Values.Add(new MeterValue { Year = 2023, Month = 07, Value = 3609.1M });
            electroM.Values.Add(new MeterValue { Year = 2023, Month = 08, Value = 3716.3M });
            electroM.Values.Add(new MeterValue { Year = 2023, Month = 09, Value = 3810.8M });
            electroM.Values.Add(new MeterValue { Year = 2023, Month = 10, Value = 3900.5M });
            electroM.Values.Add(new MeterValue { Year = 2023, Month = 11, Value = 3992.0M });
            electroM.Values.Add(new MeterValue { Year = 2023, Month = 12, Value = 4090.8M });
            electroM.Values.Add(new MeterValue { Year = 2024, Month = 01, Value = 4181.4M });
            electroM.Values.Add(new MeterValue { Year = 2024, Month = 02, Value = 4246.0M });
            electroM.Values.Add(new MeterValue { Year = 2024, Month = 03, Value = 4301.9M });
            electroM.Values.Add(new MeterValue { Year = 2025, Month = 05, Value = 5615.4M });
            electroM.Values.Add(new MeterValue { Year = 2025, Month = 06, Value = 5710.2M });
            electroM.Values.Add(new MeterValue { Year = 2025, Month = 07, Value = 5783.7M });
            electroM.Values.Add(new MeterValue { Year = 2025, Month = 08, Value = 5868.3M });
            electroM.Values.Add(new MeterValue { Year = 2025, Month = 09, Value = 5953.8M });
            electroM.Values.Add(new MeterValue { Year = 2025, Month = 10, Value = 6031.2M });
            electroM.Values.Add(new MeterValue { Year = 2025, Month = 11, Value = 6121.5M });
            electroM.Values.Add(new MeterValue { Year = 2025, Month = 12, Value = 6205.0M });
            electroM.Values.Add(new MeterValue { Year = 2026, Month = 01, Value = 6299.5M });
            electroM.Values.Add(new MeterValue { Year = 2026, Month = 02, Value = 6386.2M });
            electroM.Values.Add(new MeterValue { Year = 2026, Month = 03, Value = 6471.3M });
            electroM.Values.Add(new MeterValue { Year = 2026, Month = 04, Value = 6560.3M });
            electroM.Values.Add(new MeterValue { Year = 2026, Month = 05, Value = 6645.0M });
            electroM.Values.Add(new MeterValue { Year = 2026, Month = 06, Value = 6733.4M });
            electroM.Values.Add(new MeterValue { Year = 2026, Month = 07, Value = 6818.9M });
            electroM.Values.Add(new MeterValue { Year = 2026, Month = 08, Value = 6906.6M });
            electroM.Values.Add(new MeterValue { Year = 2026, Month = 09, Value = 6996.1M });
            meters.Add(hotWM1);
            meters.Add(hotWM2);
            meters.Add(electroM);
            meters.Add(coldWM1 );
            meters.Add(coldWM2);

            var rateTypes = new List<RateType>();
            rateTypes.Add(RateType.ColdWater);
            rateTypes.Add(RateType.HotWater);
            rateTypes.Add(RateType.ElectricityWithGas);
            rateTypes.Add(RateType.Canalization);

            var realEst = new RealEstate(rateRepo) { FixPrice = 19000, MeterList = meters, Rates = rateTypes };
            var result = realEst.Compute(new DateOnly(2026,08,15));
            _output.WriteLine(result.SummaryText);
            _output.WriteLine($"Итого: {result.Result} р.");
        }
    }
}