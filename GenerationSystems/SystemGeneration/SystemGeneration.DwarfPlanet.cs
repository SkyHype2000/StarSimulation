using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static Star_Simulation.Calculation;
using static Star_Simulation.Libary;
using static Star_Simulation.Program;
using static Star_Simulation.Random;
using static Star_Simulation.Resource;
using static Star_Simulation.Systems;
using static Star_Simulation.LoggingOptions;

namespace Star_Simulation
{
    internal partial class SystemGeneration
    {
        /// <summary>
        /// Generates a Dwarf Planet.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static MyDwarfPlanet GenerateDwarfPlanet(MyStarGeneration StarParent, uint ObjectNumber, MinMax<double>[] AsteroidBeltsOrbitalRadius)
        {
            if (StarParent.Mass == null) throw new MyObjectGenerationValueException("(MyDwarfPlanetGeneration).GenerateDwarfPlanet.StarParent.Mass");
            if (StarParent.Watt == null) throw new MyObjectGenerationValueException("(MyDwarfPlanetGeneration).GenerateDwarfPlanet.StarParent.Watt");
            if (AsteroidBeltsOrbitalRadius.Length == 0) throw new MyObjectGenerationValueException("(MyProtoPlanet).GenerateProtoPlanet.AsteroidBeltsOrbitalRadius.Length");

            MyDwarfPlanetGeneration dwarfPlanet = new MyDwarfPlanetGeneration();

            SeedRandom seed = new SeedRandom(($"{StarParent.ID}-{ObjectNumber:X2}").ToString());

            string name = GenerateNameMarkov(seed, PlanetNames, GenerateName2_MinMaxPlanetDefault);
            dwarfPlanet.Name = name;
            string id = $"{StarParent.ID}-{ObjectNumber:X2}";
            dwarfPlanet.ID = id;

            if ((Logging_ObjectGeneration.Logging && Logging_ObjectGeneration.DwarfPlanet) || Logging_ObjectGeneration.Force) ConsoleLog($"Generating the Dwarf Planet {id} \"{name}\" of {StarParent.ID} \"{StarParent.Name}\" with the seed {seed.seed}.");
            if ((Logging_ObjectGeneration.File && Logging_ObjectGeneration.DwarfPlanetFile) || Logging_ObjectGeneration.ForceFile) LogWrite($"Generating the Dwarf Planet {id} \"{name}\" of {StarParent.ID} \"{StarParent.Name}\" with the seed {seed.seed}.");

            int beltNum = seed.Next(AsteroidBeltsOrbitalRadius.Length);
            MinMax<double> beltRange = AsteroidBeltsOrbitalRadius[beltNum];

            double PeriapsisRadius = 0;
            double PeriapsisSpeed = 0;
            double ApoapsisRadius = beltRange.Max + 1d;
            double ApoapsisSpeed = 0;

            int trys = 0;

            while (ApoapsisRadius >= beltRange.Max)
            {
                trys++;
                PeriapsisRadius = seed.Next(beltRange.Max, beltRange.Min);
                PeriapsisSpeed = OrbitalCalculation.CalculateOrbitalVelocity(PeriapsisRadius, (double)StarParent.Mass) * seed.Next(1.005, 1);
                ApoapsisRadius = OrbitalCalculation.OrbitalRadius_ApWithPe(PeriapsisSpeed, PeriapsisRadius, (double)StarParent.Mass);
                ApoapsisSpeed = OrbitalCalculation.OrbitalVelocity_ApWithPe(PeriapsisSpeed, PeriapsisRadius, (double)StarParent.Mass);
            }
            MinMax<double> orbitalRange = new MinMax<double>(PeriapsisRadius, ApoapsisRadius);

            if ((Logging_ObjectGeneration.Logging && Logging_ObjectGeneration.DwarfPlanet) || Logging_ObjectGeneration.Force) ConsoleLog($"Dwarf Planet {name} from {StarParent.Name} Attemps:{trys} - AstBelt:{beltRange.Floor()} m DwarfPlanetOrbit:{orbitalRange.Floor()} m");
            if ((Logging_ObjectGeneration.File && Logging_ObjectGeneration.DwarfPlanetFile) || Logging_ObjectGeneration.ForceFile) LogWrite($"Dwarf Planet {name} from {StarParent.Name} Attemps:{trys} - AstBelt:{beltRange.Floor()} m DwarfPlanetOrbit:{orbitalRange.Floor()} m");

            double radius = seed.Next(GC_SpaceRock.RangeProtoPlanetRadius);
            dwarfPlanet.Radius = radius;

            MyPlanetResources composition = GeneratePlanetResources(seed);
            dwarfPlanet.Composition = composition;

            //double mass = CalculateBasicSphereMass(radius, EarthDensity);
            double mass = CalculatePlanetMass(composition, radius);
            dwarfPlanet.Mass = mass;
            if ((Logging_ObjectGeneration.Logging && Logging_ObjectGeneration.DwarfPlanet) || Logging_ObjectGeneration.Force) ConsoleLog($"Mass:                   {mass} kg");
            if ((Logging_ObjectGeneration.File && Logging_ObjectGeneration.DwarfPlanetFile) || Logging_ObjectGeneration.ForceFile) LogWrite($"Mass:                   {mass} kg");

            double orbitalPeriod = OrbitalCalculation.OrbitalPeriod_WithApPe(PeriapsisSpeed, PeriapsisRadius, (double)StarParent.Mass);
            float albedo = seed.Next(0.4f, 0.1f);

            MinMax<float> surfaceTemperature = new MinMax<float>()
            {
                Min = CalculateObjectSurfaceTemperature(albedo, ApoapsisRadius, (double)StarParent.Watt),
                Max = CalculateObjectSurfaceTemperature(albedo, PeriapsisRadius, (double)StarParent.Watt)
            };
            dwarfPlanet.SurfaceTemperature = surfaceTemperature;

            MyOrbit myOrbit = new MyOrbit()
            {
                ID = id + "-O",
                AxialRotationUD = seed.Next(5, -5),
                AxialRotationLR = seed.Next(360, 0),
                OrbitalRadiusPerigee = PeriapsisRadius,
                OrbitalSpeedPerigee = PeriapsisSpeed,
                OrbitalRadiusApogee = ApoapsisRadius,
                OrbitalSpeedApogee = ApoapsisSpeed,
                OrbitalPeriod = orbitalPeriod,
                OrbitalOffset = seed.Next(orbitalPeriod, 0)
            };
            dwarfPlanet.Orbit = myOrbit;

            dwarfPlanet.Type = CelestialType.Dwarf;
            dwarfPlanet.SurfaceType = CelestialSurfaceType.Rocky;
            dwarfPlanet.AtmosphereType = CelestialAtmosphereType.None;
            dwarfPlanet.Habitability = CelestialHabitability.Uninhabitable;
            dwarfPlanet.LifeType = [];
            dwarfPlanet.SpecialProperties = [];
            dwarfPlanet.ResourceList = new([]);
            dwarfPlanet.Moons = [];
            dwarfPlanet.Seed = seed.seed;

            if ((Logging_ObjectGeneration.Logging && Logging_ObjectGeneration.DwarfPlanet) || Logging_ObjectGeneration.Force) ConsoleLog($"Generated Dwarf Planet {name} from \"{StarParent.Name}\"({StarParent.ID})");
            if ((Logging_ObjectGeneration.File && Logging_ObjectGeneration.DwarfPlanetFile) || Logging_ObjectGeneration.ForceFile) LogWrite($"Generated Dwarf Planet {name} from \"{StarParent.Name}\"({StarParent.ID})");

            return ReturnDwarfPlanetInformation(dwarfPlanet);
            throw new NotImplementedException();
        }
    }
}
